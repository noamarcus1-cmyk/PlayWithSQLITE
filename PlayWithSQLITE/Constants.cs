using Microsoft.Maui.Storage;
using SQLite;

namespace PlayWithSQLITE;

public static class Constants
{
    public const string DatabaseFilename = "SchoolLms.db3";

    public const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}
