# Changelog

All notable changes to Infinity. Versions follow [Semantic Versioning](https://semver.org/).

## [3.0.4] - 2026-12-05

### Fixed
- Clickable slideshow: clicking a slide stopped opening the item page once the slideshow rebuilt its container (going back to the home page, for example). The click is now handled at the document level, so it works for every container.
- Clickable episode titles: after opening another series or season without reloading the page, titles were no longer clickable. Same fix, at the document level.
- Slideshow, "Recently Added" source: items the user already watched are left out when "Hide played in latest" is on (Jellyfin's default), matching Jellyfin's own Recently Added row. Before, a movie whose file was replaced (re-download, quality upgrade) got a new creation date and came back to the slideshow as if it were new.

## [3.0.3] - 2026-12-05

### Fixed
- Detail pages (movies and series): the backdrop was cut by a hard horizontal line in the middle of the screen when backdrop transparency is off. The content area now fades in over the image, like the home slideshow.

## [3.0.2] - 2026-12-04

### Fixed
- "Server Logo" text on the slideshow loading screen: the banner path was hard-coded and no longer exists in Jellyfin 12.4 (the file name now carries a build hash). The banner URL is now read from Jellyfin's own splash screen style, and the image only shows if it loads.

## [3.0.1] - 2026-12-04

### Fixed
- Slideshow pause button overlapping the position dots when there are many items (14+); it now sits just below the dots.

## [3.0.0] - 2026-12-04

Infinity is now a **Jellyfin plugin**. Install it from the plugin catalog; no more `index.html` editing, Custom CSS or CDN.

### Added
- Jellyfin plugin (Jellyfin 12.4+, .NET 10): injects one `<script>` into `index.html` on every startup, so the theme survives Jellyfin updates.
- Theme files embedded in the plugin and served by Jellyfin at `/Infinity/Web/`.
- Official configuration page in **Dashboard > Plugins > Infinity**: general toggles, 10 colors with live preview, font, slideshow. Settings are stored on the server and apply to every user and device.
- Plugin repository: `https://github.com/iHumberto/infinity/releases/latest/download/manifest.json`.

### Changed
- The accent color now drives the whole interface: the dashboard had 27 hard-coded purple values, and the lighter/transparent shades are now derived from the chosen color.
- The font setting now applies everywhere (`--font-family-base`); Kodchasan was hard-coded in 9 rules.
- The old configuration page injected into the dashboard is disabled when the plugin is present.

### Fixed
- Black bar above the slideshow on the home page (Jellyfin 12.4).
- Slideshow rendered below the home sections right after logging in.
- "Branding" item misaligned in the dashboard side menu (Jellyfin 12.4).

### Upgrading from 2.x
Remove the Infinity lines from `index.html` (or the custom `index.html` mount), and from the Branding Custom CSS remove the `@import` line and any `/* ══ INFINITY-CONFIG ══ */` block. See the README.

## [2.0.0]

Last version installed through `index.html` + Branding Custom CSS (jsDelivr CDN).
