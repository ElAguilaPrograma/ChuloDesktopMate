namespace ChuloDesktopMate;

/// <summary>Body animations the character can play.</summary>
public enum BodyAnimation
{
    Idle,
    Walk,
    Crouch,
    Leap,
    Hang,
    Climb,
    SitDown,
    SwingFeet,
    Fall,
    Frustrated,
}

/// <summary>Section of an animation file. An end of zero means the whole file.</summary>
public sealed record BodyClip(string Path, float Start = 0f, float End = 0f)
{
    /// <summary>Repeats the clip until another one plays.</summary>
    public bool Loop { get; init; }

    /// <summary>Moves the upper arms away from the body.</summary>
    public bool SpreadArms { get; init; }

    /// <summary>Removes the horizontal travel recorded in the file.</summary>
    public bool InPlace { get; init; }
}
