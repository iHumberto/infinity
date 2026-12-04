# 🚀 How to Install and Use Infinity

> A step-by-step guide to install the Infinity plugin on your Jellyfin server.

## What is Infinity

Infinity is a Jellyfin plugin that changes how your Jellyfin looks. It gives you a dark purple design, an animated slideshow on the home page, and a matching style for the admin panel. Everything is configured from the dashboard, and the settings apply to every user and device.

## Before you start

- **Jellyfin 12.4** or newer.
- An **administrator** account.
- Jellyfin must be able to write to its web folder. This is the default for the official Docker image and the Debian/Ubuntu packages (see the [FAQ](FAQ.md#the-theme-doesnt-load-and-the-log-says-sem-permissão-para-gravar)).

## Installation

### Step 1: Add the Infinity repository

1. Open the Jellyfin **Dashboard**.
2. Go to **Plugins** and click **Manage Repositories**.
3. Click **+** (add) and fill in:
   - **Name:** `Infinity`
   - **URL:** `https://github.com/iHumberto/infinity/releases/latest/download/manifest.json`
4. Save.

### Step 2: Install the plugin

1. Go back to **Plugins** and select the **Available** filter.
2. Click **Infinity** and then **Install**.
3. When Jellyfin says the plugin will be installed after a restart, **restart Jellyfin** (Dashboard > Restart, or restart the container/service).

### Step 3: Verify

1. Reload Jellyfin in your browser (Ctrl+F5 once, to skip the old cache).
2. You should see the dark purple theme and the slideshow on the home page.
3. Open the Dashboard: the admin panel also has the new style.
4. **Dashboard > Plugins** lists **Infinity** as *Active*.

## What to expect

- The theme applies everywhere: home page, movie and series pages, the player and the admin panel.
- The home page shows an animated slideshow with images from your library.
- You can click slideshow items and episode titles to navigate.
- Nothing is removed from Jellyfin. To go back to the default look, turn off **Enable the Infinity theme** in the plugin settings, or uninstall the plugin.

## Updating

When a new version is released, Jellyfin shows the update in **Dashboard > Plugins**. Install it and restart Jellyfin. If automatic plugin updates are enabled, Jellyfin does it on its own.

## Uninstalling

1. **Dashboard > Plugins > Infinity > Uninstall**.
2. Restart Jellyfin.

The `<script>` tag the plugin added to `index.html` stays until Jellyfin's web files are replaced (for example, on the next Jellyfin update or container recreation). It does nothing without the plugin: the browser gets a 404 and loads the default interface.

## Need help?

See the [FAQ](FAQ.md) for common questions, or the [Customization Guide](CUSTOMIZATION.md) to personalize the theme.
