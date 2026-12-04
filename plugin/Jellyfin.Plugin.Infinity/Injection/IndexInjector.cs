using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Common.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Infinity.Injection;

/// <summary>
/// Insere (ou atualiza) uma única tag de script no index.html do jellyfin-web a cada inicialização.
/// Como roda toda vez que o servidor sobe, sobrevive às atualizações da imagem, que trazem um
/// index.html novo. O bloco fica entre marcadores, então a operação é idempotente.
/// </summary>
public sealed class IndexInjector : IHostedService
{
    /// <summary>Marcador de início do bloco injetado.</summary>
    public const string Begin = "<!-- infinity:begin -->";

    /// <summary>Marcador de fim do bloco injetado.</summary>
    public const string End = "<!-- infinity:end -->";

    private static readonly Regex BlockRegex = new(
        Regex.Escape(Begin) + ".*?" + Regex.Escape(End) + @"\s*",
        RegexOptions.Singleline | RegexOptions.Compiled);

    private readonly IApplicationPaths _paths;
    private readonly ILogger<IndexInjector> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexInjector"/> class.
    /// </summary>
    /// <param name="paths">Caminhos da aplicação (WebPath aponta para o jellyfin-web).</param>
    /// <param name="logger">Logger.</param>
    public IndexInjector(IApplicationPaths paths, ILogger<IndexInjector> logger)
    {
        _paths = paths;
        _logger = logger;
    }

    /// <summary>
    /// Gera o index.html com o bloco do Infinity. Separado para poder ser testado sem servidor.
    /// </summary>
    /// <param name="html">Conteúdo atual do index.html.</param>
    /// <param name="version">Versão do plugin (vai como ?v= para invalidar o cache).</param>
    /// <returns>O novo conteúdo, ou null se não houver &lt;/head&gt;.</returns>
    public static string? Inject(string html, string version)
    {
        var clean = BlockRegex.Replace(html, string.Empty);
        var idx = clean.IndexOf("</head>", StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
        {
            return null;
        }

        var block = Begin
            + "<script defer src=\"../Infinity/Web/js/infinity-loader.js?v=" + version + "\"></script>"
            + End + "\n";
        return clean.Insert(idx, block);
    }

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken)
    {
        var webPath = _paths.WebPath;
        var index = string.IsNullOrEmpty(webPath) ? null : Path.Combine(webPath, "index.html");
        if (index is null || !File.Exists(index))
        {
            _logger.LogWarning("Infinity: index.html do jellyfin-web não encontrado (WebPath={WebPath}); o tema não será injetado", webPath);
            return Task.CompletedTask;
        }

        try
        {
            var version = AssetVersion();
            var html = File.ReadAllText(index);
            var updated = Inject(html, version);
            if (updated is null)
            {
                _logger.LogWarning("Infinity: {Index} não tem </head>; nada injetado", index);
            }
            else if (updated != html)
            {
                File.WriteAllText(index, updated);
                _logger.LogInformation("Infinity: loader {Version} injetado em {Index}", version, index);
            }
            else
            {
                _logger.LogInformation("Infinity: loader {Version} já estava em {Index}", version, index);
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogError(ex, "Infinity: sem permissão para gravar {Index}. Rode o Jellyfin com permissão de escrita no jellyfin-web", index);
        }
        catch (IOException ex)
        {
            _logger.LogError(ex, "Infinity: erro ao atualizar {Index}", index);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Versão usada no ?v= dos assets: versão do plugin + hash do conteúdo embutido em Web/.
    /// Assim qualquer mudança no tema invalida o cache do navegador, mesmo sem trocar a versão.
    /// </summary>
    /// <returns>Por exemplo 0.1.0-3fa2c91b.</returns>
    public static string AssetVersion()
    {
        var asm = typeof(IndexInjector).Assembly;
        using var sha = SHA256.Create();
        foreach (var name in asm.GetManifestResourceNames().Where(n => n.Contains(".Web.", StringComparison.Ordinal)).OrderBy(n => n, StringComparer.Ordinal))
        {
            using var stream = asm.GetManifestResourceStream(name);
            if (stream is null)
            {
                continue;
            }

            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            var bytes = ms.ToArray();
            sha.TransformBlock(bytes, 0, bytes.Length, null, 0);
        }

        sha.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
        var hash = Convert.ToHexString(sha.Hash!).Substring(0, 8).ToLowerInvariant();
        return (asm.GetName().Version?.ToString(3) ?? "0") + "-" + hash;
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
