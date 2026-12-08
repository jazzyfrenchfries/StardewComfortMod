# Stardew Comforts

A lightweight quality-of-life mod for **Stardew Valley** built for fun, adding helpful daily reminders and convenient pause-menu tabs so you never miss an important date or deadline.

## Features

- **Energy Reminder:** Alerts you when your energy drops to 25% so you never forget to refuel.
- **Upcoming Event Reminders:** Get notified about upcoming **Festivals**, **Villager Birthdays**, and **Traveling Cart** days.
- **Customizable Reminder Timing:** Choose how many days in advance you receive event reminders (1 to 7 days ahead, defaulting to the day before).
- **Tomorrow's Weather Tab:** Check tomorrow's forecast anytime directly from a custom tab in the pause menu—no TV required.
- **Crop Planting Calendar Tab:** A full 28-day seasonal calendar in the pause menu showing the **last day to plant each crop** before the end of the season, complete with crop icons and hover details.

## Screenshots

<p align="center">
  <img src="screenshots/weather-tab.png" alt="Tomorrow's Weather Tab" width="700" />
  <br />
  <em>Check tomorrow's weather from anywhere in the pause menu.</em>
</p>

<p align="center">
  <img src="screenshots/crop-calendar.png" alt="Crop Planting Calendar Tab" width="700" />
  <br />
  <em>Visual 28-day planting deadline calendar for every season.</em>
</p>

## Requirements

- [SMAPI](https://smapi.io/) (Stardew Modding API)
- [Better Game Menu](https://www.nexusmods.com/stardewvalley/mods/25650) *(required for the custom pause menu tabs)*
- [Generic Mod Config Menu](https://www.curseforge.com/stardewvalley/mods/generic-mod-config-menu) *(optional, for configuring settings in-game)*

## Installation

1. Install **SMAPI** and the required dependencies listed above.
2. Download the latest release of **Stardew Comforts** from the [Releases](../../releases) page.
3. Extract the `StardewComforts` folder into your Stardew Valley `Mods` directory.
4. Launch the game through SMAPI.

*(If you're new to modding, [Stardew Valley Wiki Modding Guide](https://stardewvalleywiki.com/Modding:Player_Guide/Getting_Started) has step-by-step instructions.)*

## Configuration

You can customize **Stardew Comforts** in-game via **Generic Mod Config Menu** (accessible from the title screen or the bottom of the in-game Options tab), or by editing the `config.json` file generated in the mod folder after launching the game once:

| Setting | Default | Description |
| :--- | :--- | :--- |
| `EnableEnergyReminders` | `true` | Notify when energy reaches 25%. |
| `EnableBirthdayReminders` | `true` | Remind you about upcoming villager birthdays. |
| `EnableFestivalReminders` | `true` | Remind you about upcoming festivals. |
| `EnableTravelingCartReminder` | `true` | Remind you when the Traveling Cart is open. |
| `DaysBeforeReminder` | `1` | How many days ahead (1–7) to show reminders. |

## Credits & Acknowledgments

- Built using the [Stardew Valley Wiki Modding Documentation](https://stardewvalleywiki.com/Modding:Index).
- Custom pause menu tabs powered by [Better Game Menu](https://www.nexusmods.com/stardewvalley/mods/25650).
- In-game configuration powered by [Generic Mod Config Menu](https://www.curseforge.com/stardewvalley/mods/generic-mod-config-menu).
- As this is something I have never encountered before, AI tools were used during development to help explore Stardew Valley's APIs alongside official documentation .