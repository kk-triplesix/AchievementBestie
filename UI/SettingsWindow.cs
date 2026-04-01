using System.Numerics;
using Dalamud.Interface.Windowing;
using AchievementBestie.Services;

namespace AchievementBestie.UI;

internal sealed class SettingsWindow : Window
{
    private readonly TrackingService _trackingService;

    public SettingsWindow(TrackingService trackingService)
        : base("AchievementBestie Settings###AchievementBestieSettings", ImGuiWindowFlags.None)
    {
        _trackingService = trackingService;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(400, 300), MaximumSize = new Vector2(500, 600) };
        IsOpen = false;
    }

    public override void PreDraw() => Styles.PushMainStyle();
    public override void PostDraw() => Styles.PopMainStyle();

    public override void Draw()
    {
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan);
        ImGui.Text("AchievementBestie Settings");
        ImGui.PopStyleColor();
        ImGui.Separator(); ImGui.Spacing();

        ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
        ImGui.Text("Settings will be added as features grow.");
        ImGui.PopStyleColor();
    }
}
