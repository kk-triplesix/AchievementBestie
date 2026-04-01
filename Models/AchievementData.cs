namespace AchievementBestie.Models;

public sealed class AchievementData
{
    public uint RowId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string SubCategory { get; init; } = string.Empty;
    public ushort IconId { get; init; }
    public byte Points { get; init; }
    public bool IsCompleted { get; set; }
    public string TitleReward { get; init; } = string.Empty;
    public uint ItemReward { get; init; }
}
