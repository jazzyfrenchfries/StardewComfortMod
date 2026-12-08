using System;
using System.Runtime.CompilerServices;
using StardewComforts;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewComforts.Features;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewComforts.Menus;
using Leclair.Stardew.BetterGameMenu;
namespace StardewMod;

public class ModEntry : Mod
{   
    private ModConfig Config = new();
    private EnergyReminder energyReminder;
    private BirthdayReminder birthdayReminder;
    private FestivalReminder festivalReminder;
    private WeatherReminder weatherReminder;
    private TravellingCartReminder travellingCartReminder;

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();
        energyReminder = new EnergyReminder(helper,Config);
        birthdayReminder = new BirthdayReminder(helper,Config, Monitor);
        festivalReminder = new FestivalReminder(helper,Config, Monitor);
        weatherReminder = new WeatherReminder();
        travellingCartReminder = new TravellingCartReminder(helper,Config);
        energyReminder.Initialize();
        birthdayReminder.Initialize();
        festivalReminder.Initialize();
        travellingCartReminder.Initialise();

        Monitor.Log("Stardew Comforts loaded!", LogLevel.Info);
        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
      
    }
    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e) {
        var betterGameMenu = Helper.ModRegistry.GetApi<IBetterGameMenuApi>(
            "leclair.bettergamemenu");
        if (betterGameMenu != null) {
            betterGameMenu.RegisterTab(
            id: "StardewComforts.Weather",
            order: 165,
            getDisplayName: () => "Weather",
            getIcon: () => (DrawWeatherIcon, true),
            priority: 100,
            getPageInstance: menu => new WeatherPage(
                menu.xPositionOnScreen,
                menu.yPositionOnScreen,
                menu.width,
                menu.height,
                weatherReminder));
            Monitor.Log("Weather tab registered!", LogLevel.Info);

            betterGameMenu.RegisterTab(
                id: "StardewComforts.Crops",
                order: 156,
                getDisplayName: () => "Crop Calendar",
                getIcon: () => (DrawCropIcon, true),
                priority: 100,
                getPageInstance: menu => new CropCalendarPage(
                menu.xPositionOnScreen,
                menu.yPositionOnScreen,
                menu.width,
                menu.height));
        }
        else {
            Monitor.Log("Better Game Menu not found!", LogLevel.Warn);
        }
        var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(
            "spacechase0.GenericModConfigMenu");
        if (configMenu == null) {
            Monitor.Log(
                "Generic Mod Config Menu not found. Skipping settings menu.",
                LogLevel.Info);
            return;
        }
        configMenu.Register(
            ModManifest,
            reset: () => Config = new ModConfig(),
            save: () => Helper.WriteConfig(Config));

        configMenu.AddBoolOption(
            ModManifest,
            getValue: () => Config.EnableEnergyReminders,
            setValue: value => Config.EnableEnergyReminders = value,
            name: () => "Energy reminders",
            tooltip: () => "Get notified when your energy is low.");

        configMenu.AddBoolOption(
            ModManifest,
            getValue: () => Config.EnableBirthdayReminders,
            setValue: value => Config.EnableBirthdayReminders = value,
            name: () => "Birthday reminders",
            tooltip: () => "Get reminded about upcoming birthdays.");

        configMenu.AddBoolOption(
            ModManifest,
            getValue: () => Config.EnableFestivalReminders,
            setValue: value => Config.EnableFestivalReminders = value,
            name: () => "Festival reminders",
            tooltip: () => "Get reminded about upcoming festivals.");

        configMenu.AddBoolOption(
            ModManifest,
            getValue: () => Config.EnableTravellingCartReminders,
            setValue: value => Config.EnableTravellingCartReminders = value,
            name: () => "Travelling Cart reminders",
            tooltip: () => "Get reminded about the travelling cart (includes festivals).");
    
        configMenu.AddNumberOption(
            ModManifest,
            getValue: () => Config.DaysBeforeReminder,
            setValue: value => Config.DaysBeforeReminder = value,
            name: () => "Days before reminder",
            tooltip: () => "How many days ahead should reminders appear?",
            min: 1,
            max: 7,
            interval: 1);

        Monitor.Log("Configuration menu registered!", LogLevel.Info);
    }

    private void DrawWeatherIcon(SpriteBatch batch, Rectangle bounds) {
        int centerX = bounds.X + bounds.Width / 2;
        int centerY = bounds.Y + bounds.Height / 2;
        int size = 8;
        batch.Draw(
            Game1.staminaRect,
            new Rectangle(centerX - size / 2, centerY - size / 2, size, size),
            Color.DarkGoldenrod);
        batch.Draw(
            Game1.staminaRect,
            new Rectangle(centerX - 1, centerY - 18, 2, 7),
            Color.DarkGoldenrod);
        batch.Draw(
            Game1.staminaRect,
            new Rectangle(centerX - 1, centerY + 11, 2, 7),
            Color.DarkGoldenrod);
        batch.Draw(
            Game1.staminaRect,
            new Rectangle(centerX - 18, centerY - 1, 7, 2),
            Color.DarkGoldenrod);
        batch.Draw(
            Game1.staminaRect,
            new Rectangle(centerX + 11, centerY - 1, 7, 2),
            Color.DarkGoldenrod);
    }

    private void DrawCropIcon(SpriteBatch batch, Rectangle bounds) {
    Rectangle sourceRect = Game1.getSourceRectForStandardTileSheet(
        Game1.objectSpriteSheet,
        472,
        16,
        16 );

    float scale = 3f;
    Vector2 pos = new Vector2(
        bounds.X + (bounds.Width - sourceRect.Width * scale) / 2f,
        bounds.Y + (bounds.Height - sourceRect.Height * scale) / 2f);
    batch.Draw(
        Game1.objectSpriteSheet,
        pos,
        sourceRect,
        Color.White,
        0f,
        Vector2.Zero,
        scale,
        SpriteEffects.None,
        1f);
    }
}
