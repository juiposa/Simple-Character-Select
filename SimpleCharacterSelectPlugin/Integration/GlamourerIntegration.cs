using System;
using System.Linq;

namespace SimpleCharacterSelectPlugin.Integration;

public class GlamourerIntegration
{
    public static void ApplyGlamourerDesign(string designName)
    {
        var local = Plugin.ObjectTable.LocalPlayer;
        if (local == null) return;
        
        ApplyGlamourerDesignToActor((int)local.ObjectIndex, designName);
    }

    public static void ApplyGlamourerDesignToActor(int objectIndex, string designName)
    {
        try
        {
            // Get design list and find matching design
            var designs = GlamourerIpc.GetDesigns?.InvokeFunc();
            if (designs == null)
            {
                Plugin.Log.Warning("Glamourer Could not get Glamourer design list");
                return;
            }

            var matchingDesign = designs.FirstOrDefault(d =>
                d.Value.Equals(designName, StringComparison.OrdinalIgnoreCase));

            if (matchingDesign.Key == Guid.Empty)
            {
                Plugin.Log.Warning($"Glamourer Design '{designName}' not found in Glamourer");
                return;
            }
            
            // Apply design via IPC
            // Lock design flag set
            // Prevents Glamourer from trying to apply gearset glamour plates and locks the design state to prevent automations
            const ulong lockDesignFlags = 0x0EuL;
            var result = GlamourerIpc.ApplyDesign?.InvokeFunc(matchingDesign.Key, objectIndex, 0u, lockDesignFlags);
            Plugin.Log.Debug($"Glamourer Applied '{designName}', result: {result}");
        }
        catch (Exception ex)
        {
            Plugin.Log.Warning($"Glamourer Apply Failed: {ex.Message}");
        }
    }

    public static void RevertGlamourerState(ushort localObjectIndex)
    {
        try
        {
            const ulong designDefaultFlags = 0x07uL;
            var result = GlamourerIpc.RevertState?.InvokeFunc(localObjectIndex, 0u, designDefaultFlags);
            Plugin.Log.Debug($"Glamourer Reverted result: {result}");
        }
        catch (Exception ex)
        {
            Plugin.Log.Warning($"Glamourer Revert Failed: {ex.Message}");
        }
    }
}