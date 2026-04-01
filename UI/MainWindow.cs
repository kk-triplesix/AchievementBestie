using System.Numerics;
using Dalamud.Interface.Windowing;
using AchievementBestie.Models;
using AchievementBestie.Services;

namespace AchievementBestie.UI;

internal sealed class MainWindow : Window
{
    private readonly AchievementService _achievementService;
    private readonly DetailWindow _detailWindow;
    private readonly TrackingService _trackingService;
    private readonly SettingsWindow _settingsWindow;

    private string _searchText = string.Empty;
    private int _categoryFilter;
    private string[] _categoryOptions = [];
    private List<AchievementData> _filtered = [];
    private bool _dirty = true;

    public MainWindow(AchievementService achievementService, DetailWindow detailWindow, TrackingService trackingService, SettingsWindow settingsWindow)
        : base("AchievementBestie###AchievementBestieMain", ImGuiWindowFlags.None)
    {
        _achievementService = achievementService;
        _detailWindow = detailWindow;
        _trackingService = trackingService;
        _settingsWindow = settingsWindow;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(700, 450), MaximumSize = new Vector2(9999, 9999) };

        _categoryOptions = ["All Categories", .. achievementService.Achievements
            .Select(a => a.Category).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().OrderBy(c => c)];
    }

    public override void PreDraw() => Styles.PushMainStyle();
    public override void PostDraw() => Styles.PopMainStyle();

    public void SearchAndOpen(string term)
    {
        var match = _achievementService.Achievements.FirstOrDefault(a =>
            a.Name.Contains(term, StringComparison.OrdinalIgnoreCase));
        if (match != null)
            _detailWindow.ShowAchievement(match);
        else
        {
            _searchText = term;
            _dirty = true;
            IsOpen = true;
        }
    }

    public override void Draw()
    {
        _achievementService.RefreshCompletionStatus();

        // Header
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan); ImGui.Text("AchievementBestie"); ImGui.PopStyleColor();
        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary); ImGui.Text("— Achievement Tracker"); ImGui.PopStyleColor();
        ImGui.SameLine();
        var rightX = ImGui.GetWindowWidth() - ImGui.CalcTextSize("Settings").X - 24;
        ImGui.SetCursorPosX(rightX);
        if (ImGui.Button("Settings")) _settingsWindow.Toggle();
        ImGui.Separator();

        if (ImGui.BeginTabBar("##mainTabs"))
        {
            if (ImGui.BeginTabItem("Achievements"))
            { ImGui.Spacing(); DrawFilters(); DrawTable(); ImGui.EndTabItem(); }
            if (ImGui.BeginTabItem("Statistics"))
            { ImGui.Spacing(); DrawStatistics(); ImGui.EndTabItem(); }
            ImGui.EndTabBar();
        }
    }

    private void DrawFilters()
    {
        ImGui.PushItemWidth(200);
        if (ImGui.InputTextWithHint("##search", "Search achievements...", ref _searchText, 256)) _dirty = true;
        ImGui.PopItemWidth();
        ImGui.SameLine();
        ImGui.PushItemWidth(180);
        if (ImGui.Combo("##category", ref _categoryFilter, _categoryOptions, _categoryOptions.Length)) _dirty = true;
        ImGui.PopItemWidth();
        ImGui.Spacing();

        ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
        ImGui.Text($"{_achievementService.CompletedCount}/{_achievementService.TotalCount} complete ({_achievementService.CompletionPercent:F1}%)");
        ImGui.PopStyleColor();
    }

    private void DrawTable()
    {
        if (_dirty) { ApplyFilters(); _dirty = false; }

        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable
                    | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingStretchProp;
        var tableHeight = ImGui.GetContentRegionAvail().Y;

        if (!ImGui.BeginTable("##achievements", 4, flags, new Vector2(0, tableHeight)))
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn("Achievement", ImGuiTableColumnFlags.WidthStretch, 0);
        ImGui.TableSetupColumn("Category", ImGuiTableColumnFlags.WidthFixed, 140);
        ImGui.TableSetupColumn("Pts", ImGuiTableColumnFlags.WidthFixed, 35);
        ImGui.TableSetupColumn("Status", ImGuiTableColumnFlags.WidthFixed, 50);
        ImGui.TableHeadersRow();

        foreach (var a in _filtered)
        {
            ImGui.TableNextRow();

            ImGui.TableNextColumn();
            var nameColor = a.IsCompleted ? Styles.TextDimmed : Styles.TextPrimary;
            ImGui.PushStyleColor(ImGuiCol.Text, nameColor);
            if (ImGui.Selectable($"{a.Name}###{a.RowId}", false, ImGuiSelectableFlags.SpanAllColumns))
                _detailWindow.ShowAchievement(a);
            ImGui.PopStyleColor();

            ImGui.TableNextColumn();
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary); ImGui.Text(a.Category); ImGui.PopStyleColor();

            ImGui.TableNextColumn();
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentGold); ImGui.Text($"{a.Points}"); ImGui.PopStyleColor();

            ImGui.TableNextColumn();
            ImGui.PushStyleColor(ImGuiCol.Text, a.IsCompleted ? Styles.TextGreen : Styles.TextDimmed);
            ImGui.Text(a.IsCompleted ? "Done" : "-");
            ImGui.PopStyleColor();
        }

        ImGui.EndTable();
    }

    private void DrawStatistics()
    {
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan); ImGui.Text("Progress by Category"); ImGui.PopStyleColor();
        ImGui.Spacing();

        foreach (var (category, total, completed) in _achievementService.GetCategoryStats())
        {
            var fraction = total > 0 ? (float)completed / total : 0f;
            ImGui.Text(category);
            ImGui.SameLine(); ImGui.SetCursorPosX(200);
            ImGui.PushStyleColor(ImGuiCol.PlotHistogram, Styles.AccentGreen);
            ImGui.PushStyleColor(ImGuiCol.FrameBg, Styles.BgLight);
            ImGui.ProgressBar(fraction, new Vector2(200, 16), "");
            ImGui.PopStyleColor(2);
            ImGui.SameLine();
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
            ImGui.Text($"{completed}/{total}");
            ImGui.PopStyleColor();
        }
    }

    private void ApplyFilters()
    {
        var search = _searchText.Trim();
        _filtered = _achievementService.Achievements.Where(a =>
        {
            if (_categoryFilter > 0 && !a.Category.Equals(_categoryOptions[_categoryFilter], StringComparison.OrdinalIgnoreCase))
                return false;
            if (search.Length > 0
                && !a.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                && !a.Description.Contains(search, StringComparison.OrdinalIgnoreCase))
                return false;
            return true;
        }).ToList();
    }
}
