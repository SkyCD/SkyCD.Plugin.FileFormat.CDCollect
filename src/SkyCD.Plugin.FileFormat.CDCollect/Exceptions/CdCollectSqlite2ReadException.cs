using System;

namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2ReadException(Exception innerException)
    : CdCollectSqlite2CorruptException("The catalog could not be read.", innerException);
