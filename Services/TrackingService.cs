using ECommons.DalamudServices;
using AchievementBestie.Models;

namespace AchievementBestie.Services;

public sealed class TrackingService
{
    private readonly TrackingConfig _config;

    public TrackingService()
    {
        _config = Svc.PluginInterface.GetPluginConfig() as TrackingConfig ?? new TrackingConfig();
    }

    public HashSet<uint> Favorites => _config.Favorites;
    public HashSet<uint> TrackedIds => _config.TrackedIds;

    public bool IsFavorite(uint rowId) => _config.Favorites.Contains(rowId);

    public void ToggleFavorite(uint rowId)
    {
        if (!_config.Favorites.Remove(rowId))
            _config.Favorites.Add(rowId);
        Save();
    }

    public bool IsTracked(uint rowId) => _config.TrackedIds.Contains(rowId);

    public void ToggleTracked(uint rowId)
    {
        if (!_config.TrackedIds.Remove(rowId))
            _config.TrackedIds.Add(rowId);
        Save();
    }

    public void SetNote(uint rowId, string note)
    {
        if (string.IsNullOrWhiteSpace(note))
            _config.Notes.Remove(rowId);
        else
            _config.Notes[rowId] = note.Trim();
        Save();
    }

    public string GetNote(uint rowId) => _config.Notes.GetValueOrDefault(rowId, string.Empty);

    public void Save()
    {
        Svc.PluginInterface.SavePluginConfig(_config);
    }
}
