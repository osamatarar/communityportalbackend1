using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;
using System.Text.RegularExpressions;

public static class SqlHelper
{
    public static async Task<string> GetStoredProcedureDefinitionAsync(DbContext context, string spName)
    {
        var connection = context.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = @"SELECT OBJECT_DEFINITION(OBJECT_ID(@spName)) AS ProcedureDefinition";
        var param = command.CreateParameter();
        param.ParameterName = "@spName";
        param.Value = spName;
        command.Parameters.Add(param);
        var result = await command.ExecuteScalarAsync();
        return result?.ToString() ?? throw new Exception($"SP '{spName}' not found.");

    }

    public static string ExtractCoreQuery(string spDefinition)
    {
        int start = spDefinition.IndexOf("--CodeStarted--", StringComparison.OrdinalIgnoreCase);
        int end = spDefinition.IndexOf("--CodeEndStarted--", StringComparison.OrdinalIgnoreCase);
        if (start < 0 || end <= start)
            throw new Exception("CodeStarted / CodeEndStarted markers not found in SP.");

        return spDefinition.Substring(start + "--CodeStarted--".Length, end - (start + "--CodeStarted--".Length)).Trim();
    }

    public static string BuildDynamicSql(
        string coreQuery,
        Dictionary<string, object>? spParams = null,
        Dictionary<string, object>? searchColumns = null,
        Dictionary<string, string>? sortColumns = null,
        int pageNumber = 1,
        int pageSize = 50)
    {
        string query = coreQuery;

        // ----------------------------
        // 1. Replace SP parameters
        // ----------------------------
        if (spParams != null)
        {
            foreach (var kvp in spParams)
            {
                string paramName = kvp.Key.StartsWith("@") ? kvp.Key : "@" + kvp.Key;
                object? value = kvp.Value;

                if (value == null)
                {
                    // Remove the condition entirely if value is null
                    query = Regex.Replace(
                        query,
                        $@"\(\s*{Regex.Escape(paramName)}\s*IS NULL\s*OR[^\)]+\)",
                        "1=1",
                        RegexOptions.IgnoreCase);
                }
                else
                {
                    string replacement = value switch
                    {
                        string or DateTime => $"'{value}'",
                        bool b => b ? "1" : "0",
                        _ => value.ToString()!
                    };

                    query = Regex.Replace(
                            query,
                            Regex.Escape(paramName),  // just escape the parameter, no \b
                            replacement,
                            RegexOptions.IgnoreCase);

                }
            }
        }

        // Replace any remaining @parameters with NULL
        query = Regex.Replace(query, @"@\w+", "NULL");

        // ----------------------------
        // 2. Multi-column search
        // ----------------------------
        if (searchColumns != null && searchColumns.Count > 0)
        {
            var searchClauses = new List<string>();
            foreach (var kvp in searchColumns)
            {
                if (kvp.Value != null)
                {
                    string val = kvp.Value is string or DateTime ? $"'%{kvp.Value}%'" : kvp.Value.ToString()!;
                    searchClauses.Add($"{kvp.Key} LIKE {val}");
                }
            }

            if (searchClauses.Count > 0)
            {
                query += query.IndexOf("WHERE", StringComparison.OrdinalIgnoreCase) >= 0
                    ? " AND (" + string.Join(" OR ", searchClauses) + ")"
                    : " WHERE " + string.Join(" OR ", searchClauses);
            }
        }

        // ----------------------------
        // 3. Remove existing ORDER BY
        // ----------------------------
        // Safely remove existing ORDER BY only if it exists at the end of the query
        var regex = new Regex(@"\bORDER\s+BY\b[\s\S]*$", RegexOptions.IgnoreCase);
        query = regex.Replace(query, "").Trim();


        // ----------------------------
        // 4. Multi-column sort
        // ----------------------------
        if (sortColumns != null && sortColumns.Count > 0)
        {
            var sortClauses = sortColumns.Select(kvp => $"{kvp.Key} {kvp.Value.ToUpper()}");
            query += " ORDER BY " + string.Join(", ", sortClauses);
        }
        else
        {
            query += " ORDER BY 1"; // Default
        }

        // ----------------------------
        // 5. Pagination
        // ----------------------------
        query += $" OFFSET {(pageNumber - 1) * pageSize} ROWS FETCH NEXT {pageSize} ROWS ONLY";

        return query;
    }


    public static async Task<int> GetTotalRecordsAsync(DbContext context, string coreQuery)
    {

        string queryWithoutSelect = Regex.Replace(
    coreQuery,
    @"^SELECT[\s\S]+?FROM",   // everything from SELECT to the first FROM
    "SELECT COUNT(1) FROM",
    RegexOptions.IgnoreCase);

        // 2. Remove ORDER BY ... OFFSET ... FETCH
        string countQuery = Regex.Replace(
            queryWithoutSelect,
            @"ORDER\s+BY[\s\S]+$",   // everything from ORDER BY to the end
            "",
            RegexOptions.IgnoreCase).Trim();

        var connection = context.Database.GetDbConnection();
        try
        {
            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();
            
            await using var command = connection.CreateCommand();
            command.CommandText = countQuery;
            command.CommandType = System.Data.CommandType.Text;

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error executing count SQL: {ex.Message}", ex);
        }
    }


    public static async Task<List<Dictionary<string, object?>>> ExecuteRawSqlAsync(DbContext context, string sql)
    {
        var result = new List<Dictionary<string, object?>>();
        var connection = context.Database.GetDbConnection();
        try
        {
            if (connection.State != System.Data.ConnectionState.Open)
                await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.CommandType = System.Data.CommandType.Text;

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object?>();
                for (int i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                result.Add(row);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error executing SQL: {ex.Message}", ex);
        }
        return result;
    }

}
