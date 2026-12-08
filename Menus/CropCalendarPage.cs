using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.GameData.Crops;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Menus;

namespace StardewComforts.Menus;

public class CropCalendarPage : IClickableMenu
{
    private static readonly string[] Seasons = { "spring", "summer", "fall", "winter" };
    private static readonly string[] DayHeaders = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

    private int selectedSeasonIndex;
    private ClickableTextureComponent prevSeasonButton = null!;
    private ClickableTextureComponent nextSeasonButton = null!;

    private readonly Dictionary<int, List<(string CropName, string HarvestItemId)>> deadlinesByDay = new();

    private string hoveredTooltip = "";

    public CropCalendarPage(int x, int y, int width, int height)
        : base(x, y, width, height) {
        selectedSeasonIndex = Array.IndexOf(Seasons, Game1.currentSeason.ToLowerInvariant());
        if (selectedSeasonIndex < 0)
            selectedSeasonIndex = 0;

        SetupButtons();
        RebuildSeasonData();
    }

    private void SetupButtons() {
        int centerX = xPositionOnScreen + width / 2;
        int headerY = yPositionOnScreen + 106;

        prevSeasonButton = new ClickableTextureComponent(
            new Rectangle(centerX - 365, headerY, 48, 44),
            Game1.mouseCursors,
            new Rectangle(352, 495, 12, 11),
            4f );

        nextSeasonButton = new ClickableTextureComponent(
            new Rectangle(centerX + 317, headerY, 48, 44),
            Game1.mouseCursors,
            new Rectangle(365, 495, 12, 11),
            4f );
    }

    private void RebuildSeasonData() {
        deadlinesByDay.Clear();
        for (int d = 1; d <= 28; d++)
            deadlinesByDay[d] = new List<(string, string)>();

        string seasonKey = Seasons[selectedSeasonIndex];
        Season targetSeason = seasonKey switch {
            "spring" => Season.Spring,
            "summer" => Season.Summer,
            "fall" => Season.Fall,
            _ => Season.Winter
        };

        var cropData = DataLoader.Crops(Game1.content);

        foreach (var (seedId, crop) in cropData) {
            if (crop.Seasons == null || !crop.Seasons.Contains(targetSeason))
                continue;

            int totalGrowthDays = crop.DaysInPhase?.Sum() ?? 0;
            if (totalGrowthDays <= 0)
                continue;

            int consecutiveSeasons = 1;
            int checkIdx = selectedSeasonIndex;
            while (consecutiveSeasons < 4) {
                checkIdx = (checkIdx + 1) % 4;
                Season nextS = Seasons[checkIdx] switch {
                    "spring" => Season.Spring,
                    "summer" => Season.Summer,
                    "fall" => Season.Fall,
                    _ => Season.Winter
                };
                if (crop.Seasons.Contains(nextS))
                    consecutiveSeasons++;
                else
                    break;
            }

            int totalAvailableDays = consecutiveSeasons * 28;
            int lastDayFromSeasonStart = totalAvailableDays - totalGrowthDays;

            if (lastDayFromSeasonStart >= 1 && lastDayFromSeasonStart <= 28) {
                string itemId = !string.IsNullOrEmpty(crop.HarvestItemId) ? crop.HarvestItemId : seedId;
                ParsedItemData itemData = ItemRegistry.GetDataOrErrorItem(itemId);

                deadlinesByDay[lastDayFromSeasonStart].Add((itemData.DisplayName, itemId));
            }
        }
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true) {
        base.receiveLeftClick(x, y, playSound);

        if (prevSeasonButton.containsPoint(x, y)) {
            selectedSeasonIndex = (selectedSeasonIndex + 3) % 4;
            RebuildSeasonData();
            if (playSound) Game1.playSound("shwip");
        }
        else if (nextSeasonButton.containsPoint(x, y)) {
            selectedSeasonIndex = (selectedSeasonIndex + 1) % 4;
            RebuildSeasonData();
            if (playSound) Game1.playSound("shwip");
        }
    }

    public override void performHoverAction(int x, int y) {
        base.performHoverAction(x, y);
        prevSeasonButton.tryHover(x, y);
        nextSeasonButton.tryHover(x, y);
    }

    public override void draw(SpriteBatch b) {
        base.draw(b);
        hoveredTooltip = "";

        int centerX = xPositionOnScreen + width / 2;
        string seasonTitle = char.ToUpper(Seasons[selectedSeasonIndex][0]) + Seasons[selectedSeasonIndex][1..];

        SpriteText.drawStringHorizontallyCenteredAt(
            b,
            $"{seasonTitle} Planting Deadlines",
            centerX,
            yPositionOnScreen + 102 );
        prevSeasonButton.draw(b);
        nextSeasonButton.draw(b);

        int gridLeft = xPositionOnScreen + 48;
        int gridTop = yPositionOnScreen + 185;
        int gridWidth = width - 96;
        int gridHeight = height - 245;
        int cellW = gridWidth / 7;
        int cellH = gridHeight / 4;

        for (int col = 0; col < 7; col++) {
            Vector2 labelSize = Game1.smallFont.MeasureString(DayHeaders[col]);
            Utility.drawTextWithShadow(
                b,
                DayHeaders[col],
                Game1.smallFont,
                new Vector2(gridLeft + col * cellW + (cellW - labelSize.X) / 2f, gridTop - 28),
                Game1.textColor);
        }

        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        bool isCurrentSeason = Seasons[selectedSeasonIndex] == Game1.currentSeason.ToLowerInvariant();

        for (int day = 1; day <= 28; day++) {
            int index = day - 1;
            int col = index % 7;
            int row = index / 7;

            Rectangle cellRect = new Rectangle(
                gridLeft + col * cellW,
                gridTop + row * cellH,
                cellW - 4,
                cellH - 4 );

            bool isToday = isCurrentSeason && day == Game1.dayOfMonth;
            bool isPast = isCurrentSeason && day < Game1.dayOfMonth;

            Color bgColor = isToday
                ? new Color(255, 225, 130)
                : isPast
                    ? new Color(210, 185, 150)
                    : new Color(245, 222, 185);
            b.Draw(Game1.staminaRect, cellRect, bgColor);
            DrawBorder(b, cellRect, isToday ? Color.DarkGoldenrod : new Color(160, 110, 65), isToday ? 3 : 2);

            Utility.drawTextWithShadow(
                b,
                day.ToString(),
                Game1.tinyFont,
                new Vector2(cellRect.X + 6, cellRect.Y + 4),
                isPast ? Color.Gray : Game1.textColor);

            var crops = deadlinesByDay[day];
            float iconScale = 2f;
            int iconSize = (int)(16 * iconScale); 
            int iconsPerRow = Math.Max(1, (cellRect.Width - 8) / iconSize);
            int maxIcons = iconsPerRow * 2; 

            int startX = cellRect.X + 6;
            int startY = cellRect.Y + 24;

            for (int i = 0; i < Math.Min(crops.Count, maxIcons); i++) {
                ParsedItemData itemData = ItemRegistry.GetDataOrErrorItem(crops[i].HarvestItemId);
                Rectangle srcRect = itemData.GetSourceRect();

                int iconCol = i % iconsPerRow;
                int iconRow = i / iconsPerRow;

                Vector2 iconPos = new Vector2(
                    startX + iconCol * iconSize,
                    startY + iconRow * iconSize
                );

                Color iconTint = isPast ? Color.White * 0.65f : Color.White;

                b.Draw(
                    itemData.GetTexture(),
                    iconPos,
                    srcRect,
                    iconTint,
                    0f,
                    Vector2.Zero,
                    iconScale,
                    SpriteEffects.None,
                    1f
                );
            }
            if (cellRect.Contains(mouseX, mouseY) && crops.Count > 0) {
                hoveredTooltip = $"Day {day} - Last day to plant:\n" +
                                 string.Join("\n", crops.Select(c => $"• {c.CropName}"));
            }
        }

        if (!string.IsNullOrEmpty(hoveredTooltip)) {
            drawHoverText(b, hoveredTooltip, Game1.smallFont);
        }
    }

    private static void DrawBorder(SpriteBatch b, Rectangle rect, Color color, int thickness) {
        b.Draw(Game1.staminaRect, new Rectangle(rect.X, rect.Y, rect.Width, thickness), color);
        b.Draw(Game1.staminaRect, new Rectangle(rect.X, rect.Bottom - thickness, rect.Width, thickness), color);
        b.Draw(Game1.staminaRect, new Rectangle(rect.X, rect.Y, thickness, rect.Height), color);
        b.Draw(Game1.staminaRect, new Rectangle(rect.Right - thickness, rect.Y, thickness, rect.Height), color);
    }
}