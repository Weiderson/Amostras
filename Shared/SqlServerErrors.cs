using Microsoft.Data.SqlClient;

namespace Amostras.Shared;

internal static class SqlServerErrors
{
    internal const string SearchCollation = "Latin1_General_100_CI_AS";
    internal const string StatusForeignKey = "FK_Amostras_Status_StatusId";

    internal static bool IsDuplicate(Exception exception) =>
        FindSqlException(exception)?.Number is 2601 or 2627;

    internal static bool IsAccountEmailDuplicate(Exception exception) =>
        FindSqlException(exception) is { Number: 2601 or 2627 } sqlException &&
        (sqlException.Message.Contains("'EmailIndex'", StringComparison.Ordinal) ||
         sqlException.Message.Contains("'UserNameIndex'", StringComparison.Ordinal));

    internal static bool IsStatusReference(Exception exception) =>
        FindSqlException(exception) is { Number: 547 } sqlException &&
        sqlException.Message.Contains(StatusForeignKey, StringComparison.Ordinal);

    private static SqlException? FindSqlException(Exception exception) =>
        exception as SqlException ?? exception.InnerException as SqlException;
}
