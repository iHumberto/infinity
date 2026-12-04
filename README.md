🇧🇷 [Leia em Português](README.pt-BR.md)

<div align="center">

![Project Stage][Static-Badge]
![Maintenance][maintenance-shield]
![License][license-shield]
<a href="https://forgejo.humbertof.dev/Humberto/infinity/">![Repository][repo-shield]</a>
![Tests][tests-shield]
</div>

# Infinity

Custom theme for Jellyfin, based on [Finity](https://github.com/prism2001/finity) by prism2001, distributed as a **Jellyfin plugin**: install it from the plugin catalog, configure it from the dashboard, and it keeps working after Jellyfin updates.

## What's different from Finity

### 🎨 Color Theme — Dark Purple

Entire palette rebuilt with purple `#9400D3` as the primary color:

- Page background with purple undertone (`#9400D3`)
- Cards, header, sidebar, and buttons in dark purple tones
- Progress bar, list hover, and scrollbar in purple
- Multi-select border in purple
- Selection checkbox with purple background and white checkmark
- Button hover with transparent purple (no longer solid black)
- Play button with purple fade on hover
- Slideshow backdrop gradient in purple tones

### 🖱️ Hover and Focus Visual Feedback

- Purple border around cards on mouse hover
- Purple border when navigating with remote control/keyboard (`.focused`)
- List items get a subtle purple outline + background on hover

### 📐 Layout and Detail Pages

- Backdrop spans 100% width (`--detail-page-backdrop-width: 100vw`, offset 0)
- Side mask with solid dark gradient (no blur) for text readability
- Mask covers the text area (60vw)
- Seasons in horizontal slider occupying 94% of the screen
- Episodes in a grid with 94% width, navigable via arrows and touch
- Font changed to **Kodchasan** (configurable)

### 🎬 Slideshow

- 16 items (original: 8)
- Clickable slides — navigate to the item's detail page
- Clickable episode titles in grid view
- Interval synchronized with Ken Burns animation (10s)
- `will-change` on animated elements for GPU acceleration
- Fixed position indicator dots
- Fixed timer initialization

### 🖥️ Dashboard and Admin Pages

The theme also styles the admin Dashboard, which the Branding Custom CSS field cannot reach:

- Dark purple background on all admin pages
- **Sidebar**: opaque purple background (`#0D0A14`), pill-shaped navigation items, white text, purple hover with preserved text, spacing between sections
- **Cards and panels**: rounded corners (15px), dark background (`#15121A`), consistent with Home page cards
- **Typography**: Kodchasan font in all MUI components (Typography, Button, Input, ListItem, Tab, Chip, Select, etc.)
- **Forms**: inputs, selects, textareas with dark background and purple focus
- **Buttons**: pill shape on all buttons (default, submit, warning, outlined, text)
- **Plugin pages, metadata manager, and configuration pages** share the same visual theme

## Installation

Infinity is a regular Jellyfin plugin. It needs **Jellyfin 12.4** or newer.

### 1. Add the repository

1. Open **Dashboard > Plugins** and click **Manage Repositories**.
2. Add a new repository:
   - **Name:** `Infinity`
   - **URL:** `https://github.com/iHumberto/infinity/releases/latest/download/manifest.json`
3. Save.

### 2. Install the plugin

1. Back on **Dashboard > Plugins**, open the **Available** filter and find **Infinity**.
2. Click it and choose **Install**.
3. **Restart Jellyfin** (Dashboard > Restart, or restart the container/service).
4. Reload the page in your browser. The theme, the slideshow and the dashboard styles are applied automatically.

That's it: no `index.html` editing, no Custom CSS, no CDN.

### Manual installation

Download `infinity_X.Y.Z.zip` from the [latest release](https://github.com/iHumberto/infinity/releases/latest), extract it into a folder named `Infinity_X.Y.Z.0` inside Jellyfin's `plugins` directory (for Docker: `/config/plugins/`), and restart Jellyfin.

### How it works

On every startup the plugin inserts **one** `<script>` tag into Jellyfin's `index.html`, between `<!-- infinity:begin -->` and `<!-- infinity:end -->` markers. That script reads the settings from the server and loads the theme files, which are embedded in the plugin and served from `/Infinity/Web/`. Because this happens on every startup, the theme survives Jellyfin updates that ship a new `index.html`.

> **Permissions:** Jellyfin must be able to write to its web folder (`/jellyfin/jellyfin-web` in the official Docker image). This is the default for the official image and the Debian/Ubuntu packages. If the log shows `Infinity: sem permissão para gravar`, give the Jellyfin user write access to `index.html`.

### Upgrading from 2.x (CDN method)

Before installing the plugin, remove the old setup, or the theme loads twice:

1. Remove the Infinity lines from `index.html` (or remove the custom `index.html` mount from your `docker-compose.yaml`).
2. In **Dashboard > General > Branding > Custom CSS**, remove the `@import` line and, if present, the block that starts with `/* ══ INFINITY-CONFIG ══ */` (saved by the old configuration page; its `!important` colors would override the plugin settings).
3. Optional: the settings of the old configuration page lived in each browser's `localStorage`; the plugin ignores them and uses the server settings instead.

## ⚙️ Configuration

Go to **Dashboard > Plugins > Infinity** (also in the dashboard side menu). Settings are stored on the server and apply to **every user and device**:

- **General** — turn the theme, the dashboard theme, the slideshow and clickable episode titles on or off
- **Colors** — 10 colors with color picker and live preview (hex, rgb, rgba)
- **Font** — any font family plus an optional stylesheet URL (e.g. Google Fonts)
- **Slideshow** — source (recently added, random or a manual list of IDs), item count, interval, transition, Ken Burns animation, title and logo

👉 [Full configuration guide](docs/en-US/CUSTOMIZATION.md)

## Screenshots

<div align="center">

<img src="screenshots/Screenshot_01.png" title="Home - slideshow 01" width="75%"/>
<img src="screenshots/Screenshot_02.png" title="Home - slideshow 02" width="75%"/></br>
<img src="screenshots/Screenshot_03.png" title="Home - Continue Watching, Next, Recent Movies" width="75%"/>
<img src="screenshots/Screenshot_10.png" title="Home - New colors selection mode" width="75%"/>
<img src="screenshots/Screenshot_04.png" title="Movie page" width="75%"/></br>
<img src="screenshots/Screenshot_05.png" title="New series page, with slide seasons" width="75%"/>
<img src="screenshots/Screenshot_08.png" title="New series page, with bigger grid episodes" width="75%"/>
<img src="screenshots/Screenshot_09.png" title="New Admin dashboard" width="75%"/>
</div>

## 📚 Documentation

- [Usage Guide](docs/en-US/USAGE.md) — install and first steps
- [Customization Guide](docs/en-US/CUSTOMIZATION.md) — colors, font and slideshow
- [FAQ](docs/en-US/FAQ.md) — frequently asked questions
- [Changelog](CHANGELOG.md)

## Building from source

```bash
npm run build                      # rebuilds js/slideshowpure.js from js/modules/
node test/run-tests.js             # theme tests
dotnet build plugin/Jellyfin.Plugin.Infinity -c Release   # plugin DLL (.NET 10 SDK)
```

The plugin embeds `css/` and `js/` from this repository at build time, so the theme files are the single source of truth.

## License

This project is licensed under the [GNU GPL v3](LICENSE).

[maintenance-shield]: https://img.shields.io/maintenance/yes/2026.svg
[Static-Badge]: https://img.shields.io/badge/production-Ready-brightgreen?logo=Forgejo
[repo-shield]: https://img.shields.io/badge/forgejo-repo-brightgreen?logo=forgejo
[license-shield]: https://img.shields.io/badge/License-GNU_GPL_v3-brightgreen?style=flat&logo=gnuprivacyguard
[tests-shield]: https://github.com/iHumberto/infinity/actions/workflows/test.yml/badge.svg
