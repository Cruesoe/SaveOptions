using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace SaveOptions;

// Widens the menu's buttons and moves the links across; before UI Rethemed - Main Bar, which sizes the links from their position
[HarmonyPatch(typeof(OptionListingUtility), nameof(OptionListingUtility.DrawOptionListing))]
public static class Patch_OptionListingUtility_DrawOptionListing_Widen
{
    [HarmonyBefore(MenuWidth.UIRethemedMainBarId)]
    public static void Prefix(ref Rect rect, List<ListableOption> optList)
    {
        float extra = MenuWidth.Extra;
        if (optList.Count > 0 && optList[0] is ListableOption_WebLink)
        {
            rect.x += extra;
        }
        else
        {
            rect.width += extra;
        }
    }
}
