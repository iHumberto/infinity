# ❓ Frequently Asked Questions

> Common questions about the Infinity plugin for Jellyfin.

## Installation

### Infinity doesn't show up in the plugin catalog.

Check the repository URL in **Dashboard > Plugins > Manage Repositories**. It must be exactly:

```
https://github.com/iHumberto/infinity/releases/latest/download/manifest.json
```

Infinity requires Jellyfin **12.4** or newer; older versions don't list it.

### I installed the plugin, but the theme doesn't appear.

1. Did you **restart Jellyfin** after installing? Plugins only load on startup.
2. Reload the page skipping the cache (Ctrl+F5 or Cmd+Shift+R).
3. Check that **Enable the Infinity theme** is on, in **Dashboard > Plugins > Infinity**.
4. Look at the Jellyfin log for lines starting with `Infinity:`.

### The theme doesn't load and the log says "sem permissão para gravar".

The plugin needs to write one line into Jellyfin's `index.html`, and the Jellyfin user can't write to the web folder. Give it write access to `index.html` in the web folder:

| Installation | Web folder |
|---|---|
| Docker (jellyfin/jellyfin) | `/jellyfin/jellyfin-web/` |
| Docker (linuxserver/jellyfin) | `/usr/share/jellyfin/web/` |
| Linux packages | `/usr/share/jellyfin/web/` |
| Windows | `C:\Program Files\Jellyfin\Server\jellyfin-web\` |

If you mount a custom `index.html` read-only in Docker, remove that mount: the plugin replaces it.

### The theme loads twice, or looks wrong after upgrading from 2.x.

The old installation is still active. Remove the Infinity lines from `index.html` (or the custom `index.html` mount) and, in **Dashboard > General > Branding > Custom CSS**, the `@import` line and any `/* ══ INFINITY-CONFIG ══ */` block. See [Upgrading from 2.x](../../README.md#upgrading-from-2x-cdn-method).

### Do I still need to edit `index.html` or the Custom CSS field?

No. The plugin does both jobs. Leave the Custom CSS field free for your own tweaks.

### Does Infinity load anything from the internet?

The theme files are embedded in the plugin and served by your own Jellyfin. Only the default font (Kodchasan) comes from Google Fonts, plus any font URL you configure.

## Configuration

### Are settings saved per user?

No. Settings are stored on the server and apply to everyone, on every browser and device.

### I changed a setting, but other people don't see it.

Changes apply on the next page load. Ask them to reload Jellyfin.

### Why didn't the colors change?

Make sure you clicked **Save**. The live preview only shows how it looks on the configuration page; the change is only stored after saving.

If you used Infinity 2.x, also check the Branding Custom CSS field for an old `/* ══ INFINITY-CONFIG ══ */` block: its colors win over the plugin settings.

### Can I still use the Branding Custom CSS field?

Yes. Your Custom CSS loads together with Infinity, so you can use it for small tweaks. The plugin settings are the recommended way to change colors and font.

## Slideshow

### The slideshow shows few or no items.

Check the source on the configuration page:
- **Recently added**: only recent items. If nothing was added lately, it may show few.
- **Random**: needs movies or series in your libraries.
- **Manual list**: check the IDs. Invalid IDs are ignored.

### The slideshow appears a moment after the page loads.

That's expected: it loads the items from the server after the home page appears, usually in about a second.

### Can I turn off the slideshow?

Yes. Turn off **Home page slideshow** in the **General** section and save. The rest of the theme keeps working.

## Updates

### How do I update?

Jellyfin shows new versions in **Dashboard > Plugins**. Install the update and restart Jellyfin. With automatic plugin updates enabled, Jellyfin does it on its own.

### Does the theme survive Jellyfin updates?

Yes. The plugin re-inserts its tag in `index.html` on every startup, so a Jellyfin update that ships a new `index.html` is handled automatically.

## Troubleshooting

### The admin dashboard is unstyled.

Check that **Theme in the admin dashboard** is on in the **General** section.

### I'm getting a Content Security Policy (CSP) error.

If your reverse proxy sends CSP headers, allow `https://fonts.googleapis.com` and `https://fonts.gstatic.com` (Kodchasan and Google Fonts), plus the host of any font URL you configure. The theme files come from your own server.
