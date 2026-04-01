using Dalamud.Utility;
using ECommons.DalamudServices;
using Lumina.Excel.Sheets;
using AchievementBestie.Models;

namespace AchievementBestie.Services;

public sealed class AchievementService
{
    public List<AchievementData> Achievements { get; } = [];
    public Dictionary<uint, AchievementData> Lookup { get; } = [];

    private DateTime _lastRefresh = DateTime.MinValue;
    private int _cachedCompletedCount;
    private int _cachedTotalCount;
    private float _cachedCompletionPercent;

    public int CompletedCount => _cachedCompletedCount;
    public int TotalCount => _cachedTotalCount;
    public float CompletionPercent => _cachedCompletionPercent;

    public AchievementService()
    {
        LoadAchievements();
        _cachedTotalCount = Achievements.Count;
    }

    private void LoadAchievements()
    {
        var sheet = Svc.Data.GetExcelSheet<Achievement>();
        if (sheet == null)
            return;

        foreach (var row in sheet)
        {
            var name = row.Name.ExtractText();
            if (string.IsNullOrWhiteSpace(name))
                continue;

            var description = row.Description.ExtractText();
            var category = row.AchievementCategory.ValueNullable?.Name.ExtractText() ?? "";
            var subCategory = row.AchievementCategory.ValueNullable?.AchievementKind.ValueNullable?.Name.ExtractText() ?? "";
            var titleReward = row.Title.ValueNullable?.Masculine.ExtractText() ?? "";

            var data = new AchievementData
            {
                RowId = row.RowId,
                Name = name,
                Description = description,
                Category = category,
                SubCategory = subCategory,
                IconId = (ushort)row.Icon,
                Points = (byte)row.Points,
                TitleReward = titleReward,
                ItemReward = row.Item.RowId,
            };

            Achievements.Add(data);
            Lookup[row.RowId] = data;
        }

        Achievements.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.Ordinal));
    }

    public void RefreshCompletionStatus()
    {
        if ((DateTime.Now - _lastRefresh).TotalSeconds < 2.0)
            return;

        _lastRefresh = DateTime.Now;

        // Achievement completion requires FFXIVClientStructs achievement state
        // TODO: Implement via Achievement.IsComplete() when available
        _cachedCompletedCount = Achievements.Count(a => a.IsCompleted);
        _cachedTotalCount = Achievements.Count;
        _cachedCompletionPercent = _cachedTotalCount > 0 ? (float)_cachedCompletedCount / _cachedTotalCount * 100f : 0f;
    }

    public List<AchievementData> Search(string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            return Achievements;

        return Achievements.Where(a =>
            a.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
            || a.Description.Contains(term, StringComparison.OrdinalIgnoreCase)
            || a.Category.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<(string Category, int Total, int Completed)> GetCategoryStats()
    {
        return Achievements
            .GroupBy(a => a.Category)
            .OrderBy(g => g.Key)
            .Select(g => (g.Key, g.Count(), g.Count(a => a.IsCompleted)))
            .ToList();
    }
}
