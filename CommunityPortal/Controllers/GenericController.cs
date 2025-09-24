using CommunityPortal.DBModels;
using CommunityPortal.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.Json;

namespace CommunityPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenericController : ControllerBase
    {  
        private readonly CommunityPortalContext _context;

        public GenericController(CommunityPortalContext context)
        {
            _context = context;
        }

        [HttpGet("{entityName}")]
        public IActionResult GetAll(string entityName)
        {
            try
            {
                var (query, clrType, _) = GetDbSet(entityName);
                var toListMethod = typeof(Enumerable).GetMethod("ToList")!.MakeGenericMethod(clrType);
                var result = toListMethod.Invoke(null, new object[] { query });
                return Ok(ApiResponse.Success(result!));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }

        [HttpGet("{entityName}/{id}")]
        public IActionResult GetById(string entityName, long id)
        {
            try
            {
                var (_, _,  dbSet) = GetDbSet(entityName);
                var findMethod = dbSet.GetType().GetMethod("Find", new[] { typeof(object[]) });
                var entity = findMethod!.Invoke(dbSet, new object[] { new object[] { id } });
                if (entity == null) return NotFound(ApiResponse.Fail("Record not found"));
                return Ok(ApiResponse.Success(entity));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }

        [HttpPost("{entityName}")]
        public IActionResult Create(string entityName, [FromBody] JsonElement json)
        {
            try
            {
                var (_, clrType, dbSet) = GetDbSet(entityName);
                var obj = JsonSerializer.Deserialize(json.GetRawText(), clrType);
                if (obj == null) return BadRequest(ApiResponse.Fail("Invalid payload"));
                SetAuditFieldsForCreate(obj, clrType);
                dbSet.GetType().GetMethod("Add")!.Invoke(dbSet, new[] { obj });
                _context.SaveChanges();
                return Ok(ApiResponse.Success(obj));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }

        [HttpPut("{entityName}/{id}")]
        public IActionResult Update(string entityName, [FromRoute] long id, [FromBody] JsonElement json)
        {
            try
            {
                var (_, clrType, dbSet) = GetDbSet(entityName);
                var findMethod = dbSet.GetType().GetMethod("Find", new[] { typeof(object[]) });
                var entity = findMethod!.Invoke(dbSet, new object[] { new object[] { id } });
                if (entity == null) return NotFound(ApiResponse.Fail("Record not found"));

                var updatedEntity = JsonSerializer.Deserialize(json.GetRawText(), clrType);
                if (updatedEntity == null) return BadRequest(ApiResponse.Fail("Invalid payload"));
                foreach (var prop in clrType.GetProperties())
                {
                    if (prop.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (json.TryGetProperty(prop.Name, out var value))
                    {
                        // Handle JSON null → C# null
                        if (value.ValueKind == JsonValueKind.Null)
                        {
                            prop.SetValue(entity, null);
                            continue;
                        }

                        // ✅ Unwrap nullable types
                        var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                        object? convertedValue;

                        if (targetType.IsEnum)
                        {
                            convertedValue = Enum.Parse(targetType, value.ToString()!, ignoreCase: true);
                        }
                        else if (targetType == typeof(Guid))
                        {
                            convertedValue = Guid.Parse(value.ToString()!);
                        }
                        else
                        {
                            convertedValue = Convert.ChangeType(value.ToString(), targetType);
                        }

                        prop.SetValue(entity, convertedValue);
                    }
                }

                // Set audit fields
                SetAuditFieldsForUpdate(entity, clrType);
                _context.SaveChanges();
                return Ok(ApiResponse.Success(entity));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }

        [HttpDelete("{entityName}/{id}")]
        public IActionResult Delete(string entityName, long id)
        {
            try
            {
                var (_, _, dbSet) = GetDbSet(entityName);
                var findMethod = dbSet.GetType().GetMethod("Find", new[] { typeof(object[]) });
                var entity = findMethod!.Invoke(dbSet, new object[] { new object[] { id } });
                if (entity == null) return NotFound(ApiResponse.Fail("Record not found"));

                dbSet.GetType().GetMethod("Remove")!.Invoke(dbSet, new[] { entity });
                _context.SaveChanges();
                return Ok(ApiResponse.Success("Deleted successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }


        [HttpPost("exec/{spName}")]
        public IActionResult ExecuteStoredProcedure(string spName, [FromBody] JsonElement? parameters)
        {
            try
            {
                using var command = _context.Database.GetDbConnection().CreateCommand();
                command.CommandText = spName;
                command.CommandType = System.Data.CommandType.StoredProcedure;
                if (parameters.HasValue && parameters.Value.ValueKind == JsonValueKind.Object)
                {
                    foreach (var prop in parameters.Value.EnumerateObject())
                    {
                        object? value = null;

                        switch (prop.Value.ValueKind)
                        {
                            case JsonValueKind.String:
                                value = prop.Value.GetString();
                                break;
                            case JsonValueKind.Number:
                                if (prop.Value.TryGetInt32(out var intVal))
                                    value = intVal;
                                else if (prop.Value.TryGetDecimal(out var decVal))
                                    value = decVal;
                                break;
                            case JsonValueKind.True:
                            case JsonValueKind.False:
                                value = prop.Value.GetBoolean();
                                break;
                            case JsonValueKind.Null:
                                value = DBNull.Value;
                                break;
                        }

                        var sqlParam = new SqlParameter("@" + prop.Name, value ?? DBNull.Value);
                        command.Parameters.Add(sqlParam);
                    }
                }
                 _context.Database.OpenConnection();

                using var reader = command.ExecuteReader();
                var result = new List<Dictionary<string, object>>();
                
                while (reader.Read())
                {
                    var row = new Dictionary<string, object>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    }
                    result.Add(row);
                }

                return Ok(ApiResponse.Success(result));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
            finally
            {
                _context.Database.CloseConnection();
            }
        }
        #region sampleJosn
        //SampleJSON
        //{
        //  "SPName": "dbo.GetRoles",
        //  "SPParams": {
        //    "RoleName": "Admin",
        //    "IsActive": true
        //  },
        //  "SearchColumns": {
        //    "RoleName": "Admin",
        //    "RoleDescription": "Manager"
        //  },
        //  "SortColumns": {
        //    "RoleName": "ASC",
        //    "InsertDate": "DESC"
        //  },
        //  "PageNumber": 1,
        //  "PageSize": 10
        //}
        #endregion
        [HttpPost("execspgrid")]
        public async Task<IActionResult> ExecuteSp([FromBody] JsonElement requestBody)
        {
            try
            {
                string spName = requestBody.GetProperty("SPName").GetString()
                     ?? throw new Exception("SPName is required.");

                var spParams = JsonHelper.ParseParams(requestBody, "SPParams");
                var searchColumns = JsonHelper.ParseParams(requestBody, "SearchColumns");
                var sortColumns = JsonHelper.ParseSortParams(requestBody, "SortColumns");

                int pageNumber = requestBody.TryGetProperty("PageNumber", out var p) ? p.GetInt32() : 1;
                int pageSize = requestBody.TryGetProperty("PageSize", out var ps) ? ps.GetInt32() : 50;

                string spDefinition = await SqlHelper.GetStoredProcedureDefinitionAsync(_context, spName);
                string coreQuery = SqlHelper.ExtractCoreQuery(spDefinition);

                string rawSql = SqlHelper.BuildDynamicSql(coreQuery, spParams, searchColumns, sortColumns, pageNumber, pageSize);

                 var result = await SqlHelper.ExecuteRawSqlAsync(_context, rawSql);
                 int totalRecord = await SqlHelper.GetTotalRecordsAsync(_context, rawSql);
                 return Ok(ApiResponse.Success(new { Total = totalRecord, Rows = result }));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }


        #region Private Method
        private (IQueryable query, Type clrType, object dbSet) GetDbSet(string entityName)
        {
            // Try to resolve entity by simple name (e.g., "UmUser")
            var entityType = _context.Model.GetEntityTypes()
                .FirstOrDefault(e => e.ClrType.Name.Equals(entityName, StringComparison.OrdinalIgnoreCase));

            if (entityType == null)
                throw new Exception($"Entity '{entityName}' not found in DbContext.");

            var clrType = entityType.ClrType;

            // Get DbSet<TEntity>
            var dbSet = _context.GetType()
                                .GetMethod("Set", Type.EmptyTypes)!
                                .MakeGenericMethod(clrType)
                                .Invoke(_context, null)!;

            var query = (IQueryable)dbSet;
            return (query, clrType, dbSet);
        }

        private void SetAuditFieldsForCreate(object entity, Type clrType)
        {
            var now = DateTime.UtcNow;
            long userId = User.GetUserId(); 

            clrType.GetProperty("Active")?.SetValue(entity, true);
            clrType.GetProperty("InsertDate")?.SetValue(entity, now);
            clrType.GetProperty("InsertByUserId")?.SetValue(entity, userId);
            clrType.GetProperty("UpdateDate")?.SetValue(entity, now);
            clrType.GetProperty("UpdateByUserId")?.SetValue(entity, userId);
        }

        private void SetAuditFieldsForUpdate(object entity, Type clrType)
        {
            var now = DateTime.UtcNow;
            long userId = User.GetUserId();

            clrType.GetProperty("UpdateDate")?.SetValue(entity, now);
            clrType.GetProperty("UpdateByUserId")?.SetValue(entity, userId);
        }

        #endregion
    }
}


