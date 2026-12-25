using System.Diagnostics;
using System.Text.Json;
using System.Windows;

namespace Brisa.Services;

public enum AppTheme { System, Light, Dark }
public sealed record UserSettings(AppTheme Theme = AppTheme.System, bool StartWithWindows = false, bool ShowDetails = true, string Language = "system", bool AutoConnect = false, string? PreferredRouteCountry = null);

public sealed class SettingsStore
{
    public string DataDirectory { get; }
    private readonly IStartupRegistrar? _registrar;
    private string SettingsPath => Path.Combine(DataDirectory, "settings.json");
    public UserSettings Current { get; private set; }
    /// <summary>
    /// With allowStartupRegistration false (every isolated run) no registrar exists at all, so nothing can
    /// touch the Run key or the Task Scheduler. The setStartup delegate is the older, simpler seam and is
    /// kept for tests that only care whether startup is on; the registrar is the full one.
    /// </summary>
    public SettingsStore(string? dataDirectory = null, bool allowStartupRegistration = true, Action<bool>? setStartup = null, IStartupRegistrar? registrar = null)
    {
        DataDirectory = dataDirectory ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Brisa");
        _registrar = !allowStartupRegistration ? null
            : registrar ?? (setStartup is not null ? new DelegateRegistrar(setStartup) : new ProductionStartupRegistrar(StartupCommand));
        try { Current = JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(SettingsPath)) ?? new(); }
        catch { Current = new(); }
    }
    public void Save(UserSettings value)
    {
        Directory.CreateDirectory(DataDirectory);
        var temporaryPath = Path.Combine(DataDirectory, ".settings-" + Guid.NewGuid().ToString("N") + ".tmp");
        var previousMode = ModeOf(Current);
        var applied = false;
        try
        {
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(value));
            // Only a real change of mode touches Windows, and only a change can ask for administrator rights.
            if (_registrar is not null && ModeOf(value) != previousMode)
            {
                _registrar.Apply(ModeOf(value));
                applied = true;
            }
            if (File.Exists(SettingsPath)) File.Replace(temporaryPath, SettingsPath, null);
            else File.Move(temporaryPath, SettingsPath);
        }
        catch
        {
            // Persistence failed after registration; restore the previous choice. A refused or failed
            // registration never reaches this line with applied set, so Current stays as it was.
            if (applied) { try { _registrar!.Apply(previousMode); } catch { } }
            throw;
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
        Current = value;
        ApplyTheme();
    }
    /// <summary>Plain startup is the Run value. Connecting at launch needs administrator rights, so that mode is a logon task.</summary>
    public static StartupMode ModeOf(UserSettings settings) =>
        settings.StartWithWindows ? (settings.AutoConnect ? StartupMode.ElevatedTask : StartupMode.RunKey) : StartupMode.Off;

    public void ApplyTheme()
    {
        var app = System.Windows.Application.Current;
        if (app is null) return;
        app.ThemeMode = Current.Theme switch
        {
            AppTheme.Light => ThemeMode.Light,
            AppTheme.Dark => ThemeMode.Dark,
            _ => ThemeMode.System
        };
        var systemLight = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1);
        var dark = Current.Theme == AppTheme.Dark || Current.Theme == AppTheme.System && systemLight is int value && value == 0;
        System.Windows.Media.SolidColorBrush Brush(string hex) => new((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(hex));
        // O preenchimento do gráfico é a cor do teal com opacidade, não uma cor misturada à mão:
        // assim ele acompanha o tema sem manter uma segunda paleta.
        System.Windows.Media.SolidColorBrush FadedBrush(string hex, double opacity)
        {
            var brush = Brush(hex);
            brush.Opacity = opacity;
            brush.Freeze();
            return brush;
        }
        app.Resources["NativeBackground"] = SystemParameters.HighContrast ? System.Windows.SystemColors.WindowBrush : Brush(dark ? "#17141F" : "#F4F2FA");
        app.Resources["NativeForeground"] = SystemParameters.HighContrast ? System.Windows.SystemColors.WindowTextBrush : Brush(dark ? "#F4F4F4" : "#1A1A1A");
        app.Resources["NativeSurface"] = SystemParameters.HighContrast ? System.Windows.SystemColors.ControlBrush : Brush(dark ? "#221D30" : "#FFFFFF");
        app.Resources["NativeSecondary"] = SystemParameters.HighContrast ? System.Windows.SystemColors.WindowTextBrush : Brush(dark ? "#C5C5C5" : "#5D5D5D");
        app.Resources["NativeStroke"] = SystemParameters.HighContrast ? System.Windows.SystemColors.WindowTextBrush : Brush(dark ? "#342C4A" : "#E6E1F4");
        // Missing prerequisite. Windows' own error red: 5.2:1 on the light page, 6.4:1 on dark.
        app.Resources["NativeDanger"] = SystemParameters.HighContrast ? System.Windows.SystemColors.WindowTextBrush : Brush(dark ? "#FF99A4" : "#C42B1C");
        app.Resources["NativeIconSurface"] = SystemParameters.HighContrast ? System.Windows.SystemColors.ControlBrush : Brush(dark ? "#342C4A" : "#ECE8F8");
        // Hover e pressionado precisam ser distinguíveis, e no tema claro o fundo da página já é
        // #F3F3F3: um hover nessa cor seria invisível, então os dois passos descem.
        app.Resources["NativeIconSurfaceHover"] = SystemParameters.HighContrast ? System.Windows.SystemColors.HighlightBrush : Brush(dark ? "#3D3457" : "#E2DCF4");
        app.Resources["NativeIconSurfacePressed"] = SystemParameters.HighContrast ? System.Windows.SystemColors.HighlightBrush : Brush(dark ? "#4A3F69" : "#D6CDF0");

        // Um acento só para "conectado/protegido": um tom claro do roxo da marca.
        // O fundo é um roxo discreto, resolvido por tema.
        app.Resources["NativeStatusConnectedSurface"] = SystemParameters.HighContrast
            ? System.Windows.SystemColors.HighlightBrush : Brush(dark ? "#2F2650" : "#ECE8FB");
        app.Resources["NativeStatusConnected"] = SystemParameters.HighContrast
            ? System.Windows.SystemColors.HighlightTextBrush : Brush(dark ? "#B7A5F7" : "#5B3DC2");
        // O gráfico usa a cor do estado conectado: o preenchimento é a mesma cor a 15%, e a linha
        // de upload é neutra e tracejada, porque só o download é o dado que importa ler.
        var chartTint = dark ? "#B7A5F7" : "#5B3DC2";
        app.Resources["NativeChartFill"] = SystemParameters.HighContrast
            ? System.Windows.SystemColors.HighlightBrush : FadedBrush(chartTint, 0.15);
        app.Resources["NativeChartLine"] = SystemParameters.HighContrast
            ? System.Windows.SystemColors.GrayTextBrush : Brush(dark ? "#B4B4B4" : "#5A5A5A");
        // A cor de destaque é da marca, não a do Windows. O Fluent deriva o botão primário do accent
        // do sistema, e nesta máquina ele saía vermelho de erro no tema claro. O rótulo branco passa de 4.5:1 sobre o roxo.
        if (!SystemParameters.HighContrast)
        {
            // Idle, hover e pressionado existem porque o Fluent claro usava a mesma cor nos três: sem
            // degrau, o botão não responde ao ponteiro. Todos mantêm o rótulo acima de 4.5:1.
            // O mesmo roxo do ícone e do botão de fechar.
            var accentFill = "#6C4BD8";
            var accentHover = dark ? "#7A5BE0" : "#5F40C9";
            var accentPressed = "#5737B8";
            var accentLabel = "#FFFFFF";
            app.Resources["AccentButtonBackground"] = Brush(accentFill);
            app.Resources["AccentButtonBackgroundPointerOver"] = Brush(accentHover);
            app.Resources["AccentButtonBackgroundPressed"] = Brush(accentPressed);
            app.Resources["AccentButtonForeground"] = Brush(accentLabel);
            app.Resources["AccentButtonForegroundPointerOver"] = Brush(accentLabel);
            // Hyperlink herda a cor de destaque do sistema no Fluent: no tema claro saía vinho,
            // não o roxo fixado.
            // 12a: no botão de acento desabilitado o Fluent pintava texto branco sobre cinza claro
            // (1.4:1). O rótulo desabilitado precisa ser lido: 5.63:1 no claro, 5.49:1 no escuro.
            app.Resources["AccentButtonBackgroundDisabled"] = SystemParameters.HighContrast
                ? System.Windows.SystemColors.ControlBrush : Brush(dark ? "#342C4A" : "#E6E1F4");
            app.Resources["AccentButtonForegroundDisabled"] = SystemParameters.HighContrast
                ? System.Windows.SystemColors.GrayTextBrush : Brush(dark ? "#B4B4B4" : "#5A5A5A");
            app.Resources["AccentButtonBorderBrushDisabled"] = SystemParameters.HighContrast
                ? System.Windows.SystemColors.ControlBrush : Brush(dark ? "#342C4A" : "#E6E1F4");
            // Links sit on both the #F3F3F3 page and white cards. Each theme uses its own shade of the brand purple for text.
            app.Resources["NativeLinkForeground"] = SystemParameters.HighContrast ? System.Windows.SystemColors.HotTrackBrush : Brush(dark ? "#B7A5F7" : "#5B3DC2");
            app.Resources["NativeLinkForegroundPointerOver"] = SystemParameters.HighContrast ? System.Windows.SystemColors.HotTrackBrush : Brush(dark ? "#CDBFFA" : "#4A2FA8");
            app.Resources["AccentFillColorDefaultBrush"] = Brush(accentFill);
            app.Resources["AccentFillColorSecondaryBrush"] = Brush(accentFill);
            app.Resources["AccentFillColorTertiaryBrush"] = Brush(accentFill);
            app.Resources["AccentTextFillColorPrimaryBrush"] = Brush(dark ? "#B7A5F7" : "#5B3DC2");
            app.Resources["AccentTextFillColorSecondaryBrush"] = Brush(dark ? "#B7A5F7" : "#5B3DC2");
            // O CheckBox e o RadioButton do Fluent não usam AccentFillColor*: a marca sai do
            // SystemAccentColor, uma cor, não um brush. Sem fixar a cor, o tema claro desenhava
            // #C21C14 (o destaque do Windows) em vez do roxo fixado.
            var accentColor = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(accentFill);
            app.Resources["SystemAccentColor"] = accentColor;
            app.Resources["SystemAccentColorLight1"] = accentColor;
            app.Resources["SystemAccentColorLight2"] = accentColor;
            app.Resources["SystemAccentColorLight3"] = accentColor;
            app.Resources["SystemAccentColorDark1"] = accentColor;
            app.Resources["SystemAccentColorDark2"] = accentColor;
            app.Resources["SystemAccentColorDark3"] = accentColor;
            app.Resources["CheckBoxCheckBackgroundFillChecked"] = Brush(accentFill);
            app.Resources["CheckBoxCheckBackgroundFillCheckedPointerOver"] = Brush(accentHover);
            app.Resources["CheckBoxCheckBackgroundFillCheckedPressed"] = Brush(accentPressed);
            app.Resources["RadioButtonOuterEllipseCheckedFill"] = Brush(accentFill);
            app.Resources["RadioButtonOuterEllipseCheckedFillPointerOver"] = Brush(accentHover);
            app.Resources["RadioButtonOuterEllipseCheckedFillPressed"] = Brush(accentPressed);
        }
    }
    // The Run value. The contract tests pin this exact text, so it stays here.
    internal static string StartupCommand() => $"\"{Environment.ProcessPath}\" --startup";

    private sealed class DelegateRegistrar(Action<bool> setStartup) : IStartupRegistrar
    {
        private StartupMode _mode;
        public StartupMode Current() => _mode;
        public void Apply(StartupMode mode) { setStartup(mode != StartupMode.Off); _mode = mode; }
    }
}
