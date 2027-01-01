using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace SaveOptions;

[HarmonyPatch(typeof(MainTabWindow_Menu), nameof(MainTabWindow_Menu.RequestedTabSize), MethodType.Getter)]
public static class Patch_MainTabWindow_Menu_RequestedTabSize
{
    public static void Postfix(ref Vector2 __result)
    {
        __result.x += MenuWidth.Extra;
    }
}
