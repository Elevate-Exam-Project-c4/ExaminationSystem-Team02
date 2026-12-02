namespace exam_system.Common.Enums.Quiz;

/// <summary>
/// Quiz-wide availability (identical for every student), derived at read time.
/// </summary>
public enum QuizAvailability : byte
{
    /// <summary>Now is before StartDate.</summary>
    Upcoming = 1,

    /// <summary>StartDate &lt;= now &lt; EndDate.</summary>
    Available = 2,

    /// <summary>Entry is closed but unexpired in-progress attempts remain.</summary>
    EntryClosed = 3,

    /// <summary>Entry is closed and every attempt is finalized.</summary>
    Finished = 4
}
