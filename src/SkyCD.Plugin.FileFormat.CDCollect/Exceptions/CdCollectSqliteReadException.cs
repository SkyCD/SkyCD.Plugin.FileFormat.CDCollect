using System;

namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqliteReadException(Exception innerException)
    : CdCollectCorruptDatabaseException("The catalog could not be read.", innerException);
