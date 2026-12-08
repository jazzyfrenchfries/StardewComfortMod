using System;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace StardewComforts.Features;

public class TravellingCartReminder
{
    private readonly IModHelper helper;
    private readonly ModConfig config;

    public TravellingCartReminder(IModHelper helper, ModConfig config) {
        this.helper = helper;
        this.config =config;
    }

    public void Initialise() {
        helper.Events.GameLoop.DayStarted += OnDayStarted;
    }

    public void OnDayStarted(object ? sender, DayStartedEventArgs e){
        if (!config.EnableTravellingCartReminders) {
            return;
        }

        int dayOfWeek = Game1.dayOfMonth % 7;
        bool isRegularCartDay = dayOfWeek == 5 || dayOfWeek == 7;
        bool isNightMarket = Game1.currentSeason == "winter" && Game1.dayOfMonth is >= 15 and <= 17;
        bool isDesertFestival = Game1.currentSeason == "spring" && Game1.dayOfMonth is >= 15 and <= 17;

        if (isRegularCartDay)
        {
            Game1.addHUDMessage(new HUDMessage(
                "The Traveling Cart is in Cindersap Forest today (6am - 8pm)!",
                HUDMessage.newQuest_type
            ));
        }
        else if (isNightMarket)
        {
            Game1.addHUDMessage(new HUDMessage(
                "The Traveling Cart is open at the Night Market tonight (5pm - 2am)!",
                HUDMessage.newQuest_type
            ));
        }
        else if (isDesertFestival)
        {
            Game1.addHUDMessage(new HUDMessage(
                "The Traveling Cart is visiting the Desert Festival today (12pm - 2am)!",
                HUDMessage.newQuest_type
            ));
        }
    }
}
