using UnityEngine;
using RimWorld;
using Verse;

namespace SaveOptions;

// The class name is written into save files, so it stays although it now handles every kind of event.
public sealed class NegativeEventSaver : GameComponent
{
    private readonly Game game;
    // Indexed by EventKind, so one kind's cooldown never holds back another's save.
    private readonly float[] lastSaveTimes = { float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity };
    private string? pendingName;
    private EventKind pendingKind;
    private EventKind? queuedKind;

    public NegativeEventSaver(Game game) => this.game = game;

    public void RequestSave(Letter letter, EventKind kind)
    {
        SaveOptionsSettings settings = SaveOptionsMod.Settings;
        if (!settings.SavesOn(kind) || (pendingName != null && pendingKind <= kind) || queuedKind == kind ||
            Time.realtimeSinceStartup - lastSaveTimes[(int)kind] < settings.CooldownSeconds)
        {
            return;
        }
        pendingKind = kind;
        pendingName = SavePolicies.EventSaveName(kind, letter.Label.RawText.StripTags(), settings.AppendEventLabel);
    }

    public override void GameComponentUpdate()
    {
        if (pendingName == null)
        {
            return;
        }
        if (!SaveOptionsMod.Settings.SavesOn(pendingKind))
        {
            pendingName = null;
            return;
        }
        if (queuedKind != null || GameDataSaveLoader.SavingIsTemporarilyDisabled)
        {
            return;
        }

        string fileName = pendingName;
        EventKind kind = pendingKind;
        pendingName = null;
        queuedKind = kind;
        LongEventHandler.QueueLongEvent(() =>
        {
            try
            {
                if (SaveOptionsMod.Settings.SavesOn(kind) && SaveService.TrySave(game, fileName))
                {
                    lastSaveTimes[(int)kind] = Time.realtimeSinceStartup;
                    Messages.Message("SaveOptions_SavedEventFile".Translate(fileName), MessageTypeDefOf.SilentInput, false);
                }
            }
            finally
            {
                queuedKind = null;
            }
        }, "SavingLongEvent", false, null);
    }
}
