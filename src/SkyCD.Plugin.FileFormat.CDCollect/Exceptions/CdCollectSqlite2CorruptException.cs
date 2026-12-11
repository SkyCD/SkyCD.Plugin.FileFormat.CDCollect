using System;

namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public abstract class CdCollectSqlite2CorruptException(string reason, Exception? innerException = null)
    : InvalidOperationException($"Legacy CDCollect SQLite 2 catalog is corrupt or truncated: {reason}. Restore an intact cds.db backup.", innerException);
