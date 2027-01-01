using RimWorld;
using UnityEngine;
using Verse;

namespace SaveOptions;

public static class MenuWidth
{
    public const string UIRethemedMainBarId = "LazyFridayStudio.UIRethemed.MainBar";

    // The button column in MainMenuDrawer.DoMainMenuControls
    private const float ButtonWidth = 170f;
    private const float LabelPadding = 10f;
    // UI Rethemed - Main Bar draws an icon beside each label
    private const float IconLabelPadding = 46f;

    private static LoadedLanguage? measuredFor;
    private static float extraWidth;

    // How much wider the menu's buttons must be for the save and quit labels to fit on one line
    public static float Extra
    {
        get
        {
            if (!SaveOptionsMod.Settings.SaveAndQuit || Current.ProgramState != ProgramState.Playing)
            {
                return 0f;
            }

            Measure();
            return extraWidth;
        }
    }

    private static void Measure()
    {
        if (measuredFor == LanguageDatabase.activeLanguage)
        {
            return;
        }

        measuredFor = LanguageDatabase.activeLanguage;
        GameFont font = Text.Font;
        Text.Font = GameFont.Small;
        float label = Mathf.Max(Text.CalcSize("SaveAndQuitToMainMenu".Translate()).x, Text.CalcSize("SaveAndQuitToOS".Translate()).x);
        Text.Font = font;
        float padding = ModLister.GetActiveModWithIdentifier(UIRethemedMainBarId, ignorePostfix: true) != null ? IconLabelPadding : LabelPadding;
        extraWidth = Mathf.Max(0f, Mathf.Ceil(label + padding - ButtonWidth));
    }
}
