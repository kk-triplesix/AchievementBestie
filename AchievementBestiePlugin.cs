using Dalamud.Game.Gui.Dtr;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using ECommons;
using ECommons.DalamudServices;
using AchievementBestie.Services;
using AchievementBestie.UI;

namespace AchievementBestie;

public sealed class AchievementBestiePlugin : IDalamudPlugin, IDisposable
{
    private readonly WindowSystem _windowSystem;
    private readonly MainWindow _mainWindow;
    private readonly DetailWindow _detailWindow;
    private readonly SettingsWindow _settingsWindow;
    private readonly AchievementService _achievementService;
    private readonly TrackingService _trackingService;
    private readonly IDtrBarEntry _dtrEntry;

    public AchievementBestiePlugin(IDalamudPluginInterface pluginInterface)
    {
        ECommonsMain.Init(pluginInterface, this);

        _achievementService = new AchievementService();
        _trackingService = new TrackingService();
        _detailWindow = new DetailWindow(_achievementService, _trackingService);
        _settingsWindow = new SettingsWindow(_trackingService);
        _mainWindow = new MainWindow(_achievementService, _detailWindow, _trackingService, _settingsWindow);

        _windowSystem = new WindowSystem("AchievementBestie");
        _windowSystem.AddWindow(_mainWindow);
        _windowSystem.AddWindow(_detailWindow);
        _windowSystem.AddWindow(_settingsWindow);

        _detailWindow.IsOpen = false;
        _settingsWindow.IsOpen = false;

        _dtrEntry = Svc.DtrBar.Get("AchievementBestie");
        _dtrEntry.OnClick += _ => _mainWindow.Toggle();
        UpdateDtrText();

        Svc.PluginInterface.UiBuilder.OpenMainUi += () => _mainWindow.Toggle();
        Svc.PluginInterface.UiBuilder.OpenConfigUi += () => _settingsWindow.Toggle();
        Svc.PluginInterface.UiBuilder.Draw += OnDraw;

        Svc.Commands.AddHandler("/achieve", new Dalamud.Game.Command.CommandInfo(OnCommand)
        {
            HelpMessage = "/achieve — Toggle main window | /achieve search <name> — Search achievement | /achieve stats — Show statistics"
        });
    }

    private void OnCommand(string command, string args)
    {
        var trimmed = args.Trim();
        var lower = trimmed.ToLowerInvariant();

        switch (lower)
        {
            case "stats":
                _mainWindow.IsOpen = true;
                break;
            default:
                if (lower.StartsWith("search "))
                {
                    var searchTerm = trimmed[7..].Trim();
                    _mainWindow.SearchAndOpen(searchTerm);
                }
                else
                {
                    _mainWindow.Toggle();
                }
                break;
        }
    }

    private void OnDraw()
    {
        if (Svc.GameGui.GameUiHidden) return;
        _windowSystem.Draw();
        UpdateDtrText();
    }

    private void UpdateDtrText()
    {
        _achievementService.RefreshCompletionStatus();
        _dtrEntry.Text = $"AB {_achievementService.CompletionPercent:F0}%";
        _dtrEntry.Tooltip = "AchievementBestie — Click to toggle";
    }

    public void Dispose()
    {
        Svc.Commands.RemoveHandler("/achieve");
        Svc.PluginInterface.UiBuilder.Draw -= OnDraw;
        _dtrEntry.Remove();
        ECommonsMain.Dispose();
    }
}
