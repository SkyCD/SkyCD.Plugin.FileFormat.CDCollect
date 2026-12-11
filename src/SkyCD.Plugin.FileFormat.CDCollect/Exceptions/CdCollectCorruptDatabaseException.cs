using System;

namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

/// <summary>
/// Thrown when a CDcollect database file is corrupted, truncated, or unreadable.
/// </summary>
public abstract class CdCollectCorruptDatabaseException(string? reason = null, Exception? innerException = null)
    : InvalidOperationException(
        string.IsNullOrWhiteSpace(reason)
            ? "CDcollect database is corrupt or unreadable."
            : $"CDcollect database is corrupt or unreadable: {reason}", innerException);
