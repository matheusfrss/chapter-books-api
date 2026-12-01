using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Chapter.Infrastructure.Data;

internal static class SqlServerConstraint
{
    public static bool IsUniqueViolation(Exception exception) =>
        exception is DbUpdateException
        {
            InnerException: SqlException { Number: 2601 or 2627 }
        };
}
