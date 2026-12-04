# 🎨 Customizing the Infinity Theme

> Change colors, font and slideshow from the dashboard, without editing any files.

## What is it

The Infinity configuration page lets the server administrator customize the theme from the dashboard. Settings are stored **on the server**, so they apply to every user, browser and device.

## Opening the configuration page

1. Log in as an **administrator**.
2. Open the **Dashboard**.
3. Click **Infinity** in the side menu, or go to **Plugins > Infinity**.

The page has five sections: **General**, **Colors**, **Font**, **Slideshow** and **About**. Click **Save** to apply the changes; people who already have Jellyfin open see them after reloading the page.

## General

| Option | What it does |
|---|---|
| Enable the Infinity theme | Off: Jellyfin goes back to its default look (the plugin stays installed) |
| Theme in the admin dashboard | Applies the Infinity colors to the dashboard, settings and plugin pages |
| Home page slideshow | Full-width highlights at the top of the home page |
| Clickable episode titles | In the episode grid, the title opens the episode page |

## Colors

Ten colors you can change:

| Color | What it affects |
|---|---|
| Background | Overall background |
| Text | Main interface text |
| Accent | Links, buttons, selections, progress bars, toggles, scrollbar |
| Card background | Background of content blocks |
| Header | Top bar |
| Sidebar | Left menu |
| Buttons | Button background |
| Warning | Alert and danger actions |
| Selection border | Outline of selected or focused items, checkboxes |
| Text fields | Background of inputs |

To change a color, click the **colored square** to open the color picker, or type in the text field. Accepted formats: `#RGB`, `#RRGGBB`, `#RRGGBBAA`, `rgb()` and `rgba()`. An invalid value gets a red outline and is not saved.

The page shows a **live preview** while you edit, so you can try colors before saving. The lighter and transparent shades of the accent color (hover, selected items, progress bars) are calculated from the color you choose.

## Font

1. **Font family:** the font name, for example `Inter` or `Poppins`.
2. **Font stylesheet URL (optional):** an `https://` link to a stylesheet that defines the font, for example `https://fonts.googleapis.com/css2?family=Inter:wght@400;600&display=swap`.

Leave the URL empty to use a font that is already available, or the default **Kodchasan**.

> 💡 On Google Fonts, pick a font, click **Get embed code**, and copy only the URL inside `href="..."`.

## Slideshow

| Setting | What it does | Min | Max |
|---|---|---|---|
| Number of items | How many items rotate in the slideshow | 1 | 100 |
| Interval (seconds) | Time between slides | 1 | 300 |
| Transition (ms) | Fade time between slides | 0 | 10,000 |
| Ken Burns (seconds) | Duration of the slow zoom on the background | 1 | 60 |

And three on/off options:
- **Ken Burns animation** — slow zoom on the background image.
- **Show the title as text** — shows the item name.
- **Hide the title logo** — hides the item's logo image.

### Item source

- **Recently added** — default. The newest movies and series.
- **Random** — random movies and series from your library.
- **Manual list of IDs** — you choose exactly what appears. A text box appears: one ID per line, or separated by commas. Invalid IDs are ignored.

> 💡 **Finding an item ID:** open the movie or series page. The ID is in the address bar, after `id=`: `.../details?id=a1b2c3d4...`.

## Saving and restoring

- **Save** — stores the settings on the server. They survive restarts and Jellyfin updates.
- **Restore defaults** — fills the form with the original Infinity values. Click **Save** afterwards to apply them.
