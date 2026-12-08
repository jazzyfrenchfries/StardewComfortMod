
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;
using StardewComforts.Features;
using StardewValley.BellsAndWhistles;

namespace StardewComforts.Menus;

public class WeatherPage : IClickableMenu
{
    private readonly WeatherReminder weatherReminder;

    public WeatherPage(
        int x,
        int y,
        int width,
        int height,
        WeatherReminder weatherReminder
    ) : base(x, y, width, height) {
        this.weatherReminder = weatherReminder;
    }

    private string GetWeatherName() {
        return weatherReminder.tomorrowWeather switch {
            "Sun" => "Sunny",
            "Rain" => "Rainy",
            "Storm" => "Stormy",
            "Wind" => "Windy",
            "Snow" => "Snowy",
            "GreenRain" => "Green Rain",
            "Festival" => "Festival",
            "Wedding" => "Wedding",
            _ => "Unknown"
        };
    }

    private void DrawWeatherIcon(SpriteBatch b, string weather) {
        
    }

    private string GetWeatherDescription() {
        return weatherReminder.tomorrowWeather switch {
            "Sun" => "A lovely sunny day on the farm.",
            "Rain" => "Rain will water your crops for you.",
            "Storm" => "Stormy weather is on the way!",
            "Wind" => "Expect windy weather tomorrow.",
            "Snow" => "Snow is expected tomorrow.",
            "GreenRain" => "Strange green rain is coming...",
            "Festival" => "There's a festival happening tomorrow!",
            "Wedding" => "There's a wedding happening tomorrow!",
            _ => "The forecast is looking a little mysterious."
        };
    }

    private void DrawCenteredSpriteText(SpriteBatch b, string text, int yPos, int maxWidth) {
        int textWidth = SpriteText.getWidthOfString(text, maxWidth);
        int centeredX = xPositionOnScreen + (width - textWidth) / 2;

        SpriteText.drawString(
            b,
            text,
            centeredX,
            yPos,
            width: maxWidth
        );
    }
    public override void draw(SpriteBatch b) {
        base.draw(b);

        int maxTextWidth = width - 128;
        float centerX = xPositionOnScreen + width / 2f;
        DrawCenteredSpriteText(b, "Tomorrow's Weather", yPositionOnScreen + 40, maxTextWidth);
        DrawCenteredSpriteText(b, GetWeatherName(), yPositionOnScreen + 120, maxTextWidth);
        string wrappedDescription = Game1.parseText(GetWeatherDescription(), Game1.dialogueFont, maxTextWidth);
        Vector2 descSize = Game1.dialogueFont.MeasureString(wrappedDescription);
        Vector2 descPos = new Vector2(centerX - descSize.X / 2f, yPositionOnScreen + 210);

        Utility.drawTextWithShadow(
            b,
            wrappedDescription,
            Game1.dialogueFont,
            descPos,
            Game1.textColor
        );
        DrawWeatherIcon(b, weatherReminder.tomorrowWeather);
    }
}
