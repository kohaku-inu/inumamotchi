using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.Core;
using UnityEngine;

// moves GameProgress to and from Unity Cloud Save for the signed-in player
// it keeps no data of its own (only a constant): GameProgress holds the values
public static class ProgressSaver
{
    private const string Key = "progress";

    // false when the house scene is played directly (no login), so nothing can be saved
    public static bool CanSave =>
        UnityServices.State == ServicesInitializationState.Initialized &&
        AuthenticationService.Instance.IsSignedIn;

    public static async Task<bool> SaveAsync(GameProgress progress)
    {
        try
        {
            var data = new Dictionary<string, object> { { Key, progress.ToData() } };
            await CloudSaveService.Instance.Data.Player.SaveAsync(data);
            Debug.Log("Progress saved");
            return true;
        }
        catch (Exception e)
        {
            // a failed save never blocks the game; the next day end tries again
            Debug.LogWarning($"Save failed: {e.Message}");
            return false;
        }
    }

    // false when this player has no save yet; throws if the cloud can't be reached
    public static async Task<bool> LoadAsync(GameProgress progress)
    {
        var result = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string> { Key });
        if (!result.TryGetValue(Key, out var item)) return false;

        progress.LoadFrom(item.Value.GetAs<ProgressData>());
        return true;
    }
}