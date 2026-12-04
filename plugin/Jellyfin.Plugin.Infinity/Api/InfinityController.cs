using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Jellyfin.Plugin.Infinity.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.Infinity.Api;

/// <summary>
/// Endpoints públicos do Infinity: assets embutidos, configuração do cliente e CSS do tema.
/// Tudo é anônimo de propósito: o tema também aparece na tela de login, e nada aqui é sensível.
/// </summary>
[ApiController]
[Route("Infinity")]
[AllowAnonymous]
public class InfinityController : ControllerBase
{
    private const string WebPrefix = "Jellyfin.Plugin.Infinity.Web.";

    private static readonly Regex ColorRegex = new(
        @"^(#[0-9a-fA-F]{3}|#[0-9a-fA-F]{6}|#[0-9a-fA-F]{8}|rgba?\(\s*\d{1,3}\s*,\s*\d{1,3}\s*,\s*\d{1,3}\s*(,\s*(0|1|0?\.\d+)\s*)?\))$",
        RegexOptions.Compiled);

    private static readonly Regex FontFamilyRegex = new(@"[^a-zA-Z0-9\s\-_]", RegexOptions.Compiled);

    private static readonly Dictionary<string, string> ContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".css"] = "text/css; charset=utf-8",
        [".js"] = "application/javascript; charset=utf-8",
        [".png"] = "image/png",
        [".svg"] = "image/svg+xml",
        [".woff2"] = "font/woff2",
    };

    private static readonly Assembly Asm = typeof(InfinityController).Assembly;

    /// <summary>Lista de recursos embutidos em Web/, indexada pelo caminho público (css/x.css).</summary>
    private static readonly Dictionary<string, string> WebResources = BuildWebIndex();

    private static PluginConfiguration Config => Plugin.Instance?.Configuration ?? new PluginConfiguration();

    /// <summary>Serve um arquivo embutido de Web/ (CSS, JS, imagens do tema).</summary>
    /// <param name="path">Caminho relativo, por exemplo css/finity-complete.css.</param>
    /// <returns>O arquivo, ou 404.</returns>
    [HttpGet("Web/{*path}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult GetWebFile([FromRoute] string path)
    {
        if (string.IsNullOrEmpty(path) || !WebResources.TryGetValue(path.Replace('\\', '/'), out var resource))
        {
            return NotFound();
        }

        var stream = Asm.GetManifestResourceStream(resource);
        if (stream is null)
        {
            return NotFound();
        }

        // O loader pede os arquivos com ?v=<versão do plugin>, então o cache longo é seguro.
        Response.Headers.CacheControl = "public, max-age=604800";
        var type = ContentTypes.GetValueOrDefault(Path.GetExtension(path), "application/octet-stream");
        return File(stream, type);
    }

    /// <summary>Configuração que o tema precisa no navegador.</summary>
    /// <returns>JSON com as opções do tema e do slideshow.</returns>
    [HttpGet("Config")]
    [Produces("application/json")]
    public ActionResult<object> GetClientConfig()
    {
        var c = Config;
        Response.Headers.CacheControl = "no-cache";
        return new
        {
            version = Asm.GetName().Version?.ToString(3),
            enableTheme = c.EnableTheme,
            enableDashboardTheme = c.EnableDashboardTheme,
            enableSlideshow = c.EnableSlideshow,
            enableClickableTitles = c.EnableClickableTitles,
            theme = new
            {
                backgroundColor = c.BackgroundColor,
                textColor = c.TextColor,
                accentColor = c.AccentColor,
                cardBg = c.CardBg,
                headerBg = c.HeaderBg,
                sidebarBg = c.SidebarBg,
                buttonBg = c.ButtonBg,
                warningColor = c.WarningColor,
                selectionBorder = c.SelectionBorder,
                inputBg = c.InputBg,
            },
            font = new { url = SafeFontUrl(c.FontUrl), family = SafeFontFamily(c.FontFamily) },
            slideshow = new
            {
                // Mesmos limites da validação do tema (07-config-persistence.js)
                items = Math.Clamp(c.SlideshowItems, 1, 100),
                interval = Math.Clamp(c.SlideshowInterval, 1, 300),
                fadeDuration = Math.Clamp(c.SlideshowFadeDuration, 0, 10000),
                kenBurnsDuration = Math.Clamp(c.SlideshowKenBurnsDuration, 1, 60),
                hideLogo = c.SlideshowHideLogo,
                showTitle = c.SlideshowShowTitle,
                animation = c.SlideshowAnimation,
                source = c.SlideshowSource is "random" or "prebuilt" ? c.SlideshowSource : "recently_added",
                prebuiltIds = ParseIds(c.SlideshowManualIds),
            },
        };
    }

    /// <summary>CSS com as variáveis de cor e a fonte escolhidas no painel.</summary>
    /// <returns>Folha de estilo.</returns>
    [HttpGet("Theme.css")]
    public ContentResult GetThemeCss()
    {
        var c = Config;
        var vars = new (string Var, string Value)[]
        {
            ("--theme-background-color", c.BackgroundColor),
            ("--theme-text-color", c.TextColor),
            ("--theme-accent-color", c.AccentColor),
            ("--card-bg", c.CardBg),
            ("--header-bg", c.HeaderBg),
            ("--sidebar-bg", c.SidebarBg),
            ("--button-bg", c.ButtonBg),
            ("--theme-warning-color", c.WarningColor),
            ("--selection-border-color", c.SelectionBorder),
            ("--input-bg", c.InputBg),
        };

        var sb = new StringBuilder();
        sb.Append("/* Infinity: gerado pelo plugin a partir da configuração do painel */\n");
        var fontUrl = SafeFontUrl(c.FontUrl);
        if (fontUrl.Length > 0)
        {
            sb.Append("@import url(\"").Append(fontUrl).Append("\");\n");
        }

        sb.Append(":root {\n");
        foreach (var (name, value) in vars)
        {
            var v = (value ?? string.Empty).Trim();
            if (ColorRegex.IsMatch(v))
            {
                sb.Append("  ").Append(name).Append(": ").Append(v).Append(";\n");
            }
        }

        // Variantes do destaque (hover, fundos translúcidos, tons mais claros), calculadas aqui
        // para funcionar em qualquer navegador/TV, sem depender de color-mix().
        if (TryParseRgb(c.AccentColor, out var r, out var g, out var b))
        {
            foreach (var (suffix, alpha) in new[] { ("low", "0.18"), ("hover", "0.35"), ("25", "0.25"), ("30", "0.3"), ("50", "0.5") })
            {
                sb.Append(CultureInfo.InvariantCulture, $"  --theme-accent-color-alpha-{suffix}: rgba({r}, {g}, {b}, {alpha});\n");
            }

            sb.Append("  --theme-accent-color-alpha-med: ").Append(MixWithWhite(r, g, b, 0.2)).Append(";\n");
            sb.Append("  --theme-accent-color-alpha-high: ").Append(MixWithWhite(r, g, b, 0.4)).Append(";\n");
        }

        var family = SafeFontFamily(c.FontFamily);
        // O CSS do tema usa var(--font-family-base, 'Kodchasan', sans-serif) em todo lugar
        sb.Append("  --font-family-base: '").Append(family).Append("', sans-serif;\n");
        sb.Append(CultureInfo.InvariantCulture, $"  --infinity-slideshow-items: {Math.Clamp(c.SlideshowItems, 1, 100)};\n");
        sb.Append("}\n");

        Response.Headers.CacheControl = "no-cache";
        return Content(sb.ToString(), "text/css; charset=utf-8");
    }

    private static Dictionary<string, string> BuildWebIndex()
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in Asm.GetManifestResourceNames().Where(n => n.StartsWith(WebPrefix, StringComparison.Ordinal)))
        {
            // Jellyfin.Plugin.Infinity.Web.css.finity-complete.css -> css/finity-complete.css
            var rest = name.Substring(WebPrefix.Length);
            var dot = rest.IndexOf('.', StringComparison.Ordinal);
            var key = dot > 0 && rest.IndexOf('.', dot + 1) > 0 ? rest.Substring(0, dot) + "/" + rest.Substring(dot + 1) : rest;
            map[key] = name;
        }

        return map;
    }

    /// <summary>Extrai R, G e B de #RGB, #RRGGBB, #RRGGBBAA, rgb() ou rgba().</summary>
    internal static bool TryParseRgb(string? color, out int r, out int g, out int b)
    {
        r = g = b = 0;
        var v = (color ?? string.Empty).Trim();
        if (!ColorRegex.IsMatch(v))
        {
            return false;
        }

        if (v.StartsWith('#'))
        {
            var hex = v.Substring(1);
            if (hex.Length == 3)
            {
                hex = string.Concat(hex[0], hex[0], hex[1], hex[1], hex[2], hex[2]);
            }

            r = Convert.ToInt32(hex.Substring(0, 2), 16);
            g = Convert.ToInt32(hex.Substring(2, 2), 16);
            b = Convert.ToInt32(hex.Substring(4, 2), 16);
            return true;
        }

        var m = Regex.Matches(v, @"\d{1,3}");
        r = Math.Min(255, int.Parse(m[0].Value, CultureInfo.InvariantCulture));
        g = Math.Min(255, int.Parse(m[1].Value, CultureInfo.InvariantCulture));
        b = Math.Min(255, int.Parse(m[2].Value, CultureInfo.InvariantCulture));
        return true;
    }

    private static string MixWithWhite(int r, int g, int b, double amount)
    {
        static int Mix(int c, double a) => (int)Math.Round(c + ((255 - c) * a));
        return string.Create(CultureInfo.InvariantCulture, $"#{Mix(r, amount):X2}{Mix(g, amount):X2}{Mix(b, amount):X2}");
    }

    private static string SafeFontUrl(string? url)
    {
        var u = (url ?? string.Empty).Trim();
        return u.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !u.Contains('"', StringComparison.Ordinal) && !u.Contains(')', StringComparison.Ordinal)
            ? u
            : string.Empty;
    }

    private static string SafeFontFamily(string? family)
    {
        var f = FontFamilyRegex.Replace(family ?? string.Empty, string.Empty).Trim();
        return f.Length > 0 ? f : "Kodchasan";
    }

    private static string[] ParseIds(string? ids)
    {
        return (ids ?? string.Empty)
            .Split(new[] { ',', '\n', '\r', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => Regex.IsMatch(s, "^[a-fA-F0-9-]{32,36}$"))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(100)
            .ToArray();
    }
}
