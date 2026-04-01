using System.Numerics;
using Dalamud.Interface.Windowing;
using AchievementBestie.Models;
using AchievementBestie.Services;

namespace AchievementBestie.UI;

internal sealed class DetailWindow : Window
{
    private readonly AchievementService _achievementService;
    private readonly TrackingService _trackingService;
    private AchievementData? _achievement;
    private string _noteText = string.Empty;

    public DetailWindow(AchievementService achievementService, TrackingService trackingService)
        : base("Achievement Details###AchievementBestieDetail", ImGuiWindowFlags.None)
    {
        _achievementService = achievementService;
        _trackingService = trackingService;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(380, 300), MaximumSize = new Vector2(600, 800) };
        IsOpen = false;
    }

    public override void PreDraw() => Styles.PushMainStyle();
    public override void PostDraw() => Styles.PopMainStyle();

    public void ShowAchievement(AchievementData achievement)
    {
        _achievement = achievement;
        _noteText = _trackingService.GetNote(achievement.RowId);
        IsOpen = true;
    }

    public override void Draw()
    {
        if (_achievement == null) { IsOpen = false; return; }
        var a = _achievement;

        // Name + Status
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan); ImGui.Text(a.Name); ImGui.PopStyleColor();
        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Text, a.IsCompleted ? Styles.TextGreen : Styles.TextDimmed);
        ImGui.Text(a.IsCompleted ? "Complete" : "Incomplete");
        ImGui.PopStyleColor();

        ImGui.Spacing(); ImGui.Separator(); ImGui.Spacing();

        // Info
        DrawLine("Category", a.Category);
        if (!string.IsNullOrEmpty(a.SubCategory))
            DrawLine("Kind", a.SubCategory);
        DrawLine("Points", $"{a.Points}", Styles.AccentGold);
        if (!string.IsNullOrEmpty(a.TitleReward))
            DrawLine("Title Reward", a.TitleReward, Styles.AccentCyan);

        ImGui.Spacing(); ImGui.Separator(); ImGui.Spacing();

        // Description
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan); ImGui.Text("Description"); ImGui.PopStyleColor();
        ImGui.Spacing();
        ImGui.TextWrapped(a.Description);

        ImGui.Spacing(); ImGui.Separator(); ImGui.Spacing();

        // Notes
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan); ImGui.Text("Notes"); ImGui.PopStyleColor();
        ImGui.Spacing();
        ImGui.PushItemWidth(-1);
        if (ImGui.InputTextMultiline("##note", ref _noteText, 512, new Vector2(0, 60)))
            _trackingService.SetNote(a.RowId, _noteText);
        ImGui.PopItemWidth();

        // Favorite + Track
        ImGui.Spacing();
        var isFav = _trackingService.IsFavorite(a.RowId);
        if (ImGui.Button(isFav ? "Unfavorite" : "Favorite"))
            _trackingService.ToggleFavorite(a.RowId);
        ImGui.SameLine();
        var isTracked = _trackingService.IsTracked(a.RowId);
        if (ImGui.Button(isTracked ? "Untrack" : "Track"))
            _trackingService.ToggleTracked(a.RowId);
    }

    private static void DrawLine(string label, string value, Vector4? valueColor = null)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary); ImGui.Text($"{label}:"); ImGui.PopStyleColor();
        ImGui.SameLine(); ImGui.SetCursorPosX(120);
        if (valueColor.HasValue) ImGui.PushStyleColor(ImGuiCol.Text, valueColor.Value);
        ImGui.Text(value);
        if (valueColor.HasValue) ImGui.PopStyleColor();
    }
}
