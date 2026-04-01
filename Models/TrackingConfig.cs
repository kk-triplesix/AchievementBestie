using Dalamud.Configuration;

namespace AchievementBestie.Models;

[Serializable]
public sealed class TrackingConfig : IPluginConfiguration
{
    public int Version { get; set; } = 1;
    public HashSet<uint> Favorites { get; set; } = [];
    public HashSet<uint> TrackedIds { get; set; } = [];
    public Dictionary<uint, string> Notes { get; set; } = [];
}
