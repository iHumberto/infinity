using System;
using System.Collections.Generic;
using Jellyfin.Plugin.Infinity.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.Infinity;

/// <summary>
/// Plugin Infinity: tema, slideshow e página de configuração.
/// </summary>
public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    /// <summary>GUID fixo do plugin (não mudar: é a identidade dele no catálogo).</summary>
    public static readonly Guid PluginGuid = Guid.Parse("9d399ccc-fc66-41e8-b26b-a64aee41b9bd");

    /// <summary>
    /// Initializes a new instance of the <see cref="Plugin"/> class.
    /// </summary>
    /// <param name="applicationPaths">Caminhos da aplicação.</param>
    /// <param name="xmlSerializer">Serializador XML da configuração.</param>
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }

    /// <summary>Instância atual, usada pelo controller e pelo injetor.</summary>
    public static Plugin? Instance { get; private set; }

    /// <inheritdoc />
    public override string Name => "Infinity";

    /// <inheritdoc />
    public override Guid Id => PluginGuid;

    /// <inheritdoc />
    public override string Description => "Tema Infinity e slideshow da home, com configuração pelo painel.";

    /// <inheritdoc />
    public IEnumerable<PluginPageInfo> GetPages()
    {
        var ns = GetType().Namespace;
        return new[]
        {
            new PluginPageInfo
            {
                Name = "Infinity",
                DisplayName = "Infinity",
                EnableInMainMenu = true,
                MenuIcon = "palette",
                EmbeddedResourcePath = ns + ".Configuration.configPage.html",
            },
        };
    }
}
