using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.Infinity.Configuration;

/// <summary>
/// Configuração do Infinity, salva pelo Jellyfin em plugins/configurations/Jellyfin.Plugin.Infinity.xml.
/// Os padrões são os mesmos do tema (js/modules/07-config-persistence.js do repositório infinity).
/// </summary>
public class PluginConfiguration : BasePluginConfiguration
{
    // ── Geral ────────────────────────────────────────────────────────────

    /// <summary>Gets or sets a value indicating whether o tema é injetado na interface.</summary>
    public bool EnableTheme { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether o tema do painel admin é aplicado.</summary>
    public bool EnableDashboardTheme { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether o slideshow da home é ativado.</summary>
    public bool EnableSlideshow { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether títulos de episódios são clicáveis.</summary>
    public bool EnableClickableTitles { get; set; } = true;

    // ── Cores ────────────────────────────────────────────────────────────

    /// <summary>Gets or sets a cor de fundo.</summary>
    public string BackgroundColor { get; set; } = "#0F0D14";

    /// <summary>Gets or sets a cor do texto.</summary>
    public string TextColor { get; set; } = "#eee";

    /// <summary>Gets or sets a cor de destaque.</summary>
    public string AccentColor { get; set; } = "#9400D3";

    /// <summary>Gets or sets o fundo dos cards.</summary>
    public string CardBg { get; set; } = "#15121A";

    /// <summary>Gets or sets o fundo do cabeçalho.</summary>
    public string HeaderBg { get; set; } = "rgba(10, 8, 18, 0.7)";

    /// <summary>Gets or sets o fundo da barra lateral.</summary>
    public string SidebarBg { get; set; } = "#0D0A14";

    /// <summary>Gets or sets o fundo dos botões.</summary>
    public string ButtonBg { get; set; } = "#27242E";

    /// <summary>Gets or sets a cor de aviso.</summary>
    public string WarningColor { get; set; } = "#bb4a4a";

    /// <summary>Gets or sets a borda de seleção.</summary>
    public string SelectionBorder { get; set; } = "#9400D3";

    /// <summary>Gets or sets o fundo dos campos de texto.</summary>
    public string InputBg { get; set; } = "#27242E";

    // ── Fonte ────────────────────────────────────────────────────────────

    /// <summary>Gets or sets a URL de uma folha de fonte web (vazio = fonte padrão do tema).</summary>
    public string FontUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets a família da fonte.</summary>
    public string FontFamily { get; set; } = "Kodchasan";

    // ── Slideshow ────────────────────────────────────────────────────────

    /// <summary>Gets or sets a quantidade de itens.</summary>
    public int SlideshowItems { get; set; } = 16;

    /// <summary>Gets or sets o intervalo entre slides, em segundos.</summary>
    public int SlideshowInterval { get; set; } = 10;

    /// <summary>Gets or sets a duração do fade, em milissegundos.</summary>
    public int SlideshowFadeDuration { get; set; } = 500;

    /// <summary>Gets or sets a duração do efeito Ken Burns, em segundos.</summary>
    public int SlideshowKenBurnsDuration { get; set; } = 10;

    /// <summary>Gets or sets a value indicating whether o logo do título é escondido.</summary>
    public bool SlideshowHideLogo { get; set; }

    /// <summary>Gets or sets a value indicating whether o título em texto aparece.</summary>
    public bool SlideshowShowTitle { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a animação Ken Burns fica ligada.</summary>
    public bool SlideshowAnimation { get; set; } = true;

    /// <summary>Gets or sets a origem dos itens: recently_added, random ou prebuilt (lista manual de IDs).</summary>
    public string SlideshowSource { get; set; } = "recently_added";

    /// <summary>Gets or sets os IDs da lista manual, separados por vírgula ou linha.</summary>
    public string SlideshowManualIds { get; set; } = string.Empty;
}
