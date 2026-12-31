using HarmonyLib;
using RimWorld;
using Verse;

namespace SaveOptions;

[HarmonyPatch(typeof(LetterStack), nameof(LetterStack.ReceiveLetter),
    new[] { typeof(Letter), typeof(string), typeof(int), typeof(bool) })]
public static class Patch_LetterStack_ReceiveLetter
{
    public static void Postfix(LetterStack __instance, Letter let, int delayTicks)
    {
        if (KindOf(let.def) is not EventKind kind || !SaveOptionsMod.Settings.SavesOn(kind) || Current.ProgramState != ProgramState.Playing ||
            delayTicks > 0 || !__instance.LettersListForReading.Contains(let) ||
            Patch_DamageWorker_AddInjury_FinalizeAndAddInjury.AddingInjury)
        {
            return;
        }
        Current.Game?.GetComponent<NegativeEventSaver>()?.RequestSave(let, kind);
    }

    private static EventKind? KindOf(LetterDef def)
    {
        if (def == LetterDefOf.ThreatBig || def == LetterDefOf.NegativeEvent)
        {
            return EventKind.Negative;
        }
        if (def == LetterDefOf.NeutralEvent)
        {
            return EventKind.Neutral;
        }
        return def == LetterDefOf.PositiveEvent ? EventKind.Positive : null;
    }
}
