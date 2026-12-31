namespace SaveOptions;

// Most important first: a waiting save gives way to a more important event.
public enum EventKind
{
    Negative,
    Neutral,
    Positive
}
