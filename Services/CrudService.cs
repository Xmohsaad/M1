using BlazorERP.Data;
using BlazorERP.Models;
using Microsoft.Data.SqlClient;

namespace BlazorERP.Services;

/// <summary>
/// Generic CRUD engine — one service handles ALL tables.
/// Insert / Update / Delete / Select using the EAV model.
/// This is the heart of the dynamic ERP system.
/// </summary>
public class CrudService
{
    private readonly DbHelper _db;
    private readonly TableService _tableService;

    public CrudService(DbHelper db, TableService tableService)
    {
        _db = db;
        _tableService = tableService;
    }

    /// <summary>Get all records for a table (excluding soft-deleted).</summary>
    public async Task<List<DataRecord>> GetAllAsync(int tableId)
    {
        var fields = await _tableService.GetFieldsAsync(tableId);

        const string sql = @"
            SELECT d.DataId, d.TableId, d.IsDeleted, d.CreatedAt, d.CreatedBy, d.UpdatedAt, d.UpdatedBy
            FROM sys_Data d
            WHERE d.TableId = @TableId AND d.IsDeleted = 0
            ORDER BY d.DataId DESC";

        var records = await _db.ExecuteReaderAsync(sql, r => new DataRecord
        {
            DataId = r.GetInt64(0),
            TableId = r.GetInt32(1),
            IsDeleted = r.GetBoolean(2),
            CreatedAt = r.GetDateTime(3),
            CreatedBy = r.IsDBNull(4) ? null : r.GetInt32(4),
            UpdatedAt = r.IsDBNull(5) ? null : r.GetDateTime(5),
            UpdatedBy = r.IsDBNull(6) ? null : r.GetInt32(6)
        }, new SqlParameter("@TableId", tableId));

        // Load values for all records using parameterized query
        if (records.Count > 0)
        {
            var dataIds = records.Select(r => r.DataId).ToList();
            var paramNames = dataIds.Select((_, i) => $"@did{i}").ToList();
            var inClause = string.Join(",", paramNames);

            var valuesSql = $@"
                SELECT dv.DataId, f.FieldName, dv.FieldValue
                FROM sys_DataValues dv
                INNER JOIN sys_Fields f ON f.FieldId = dv.FieldId
                WHERE dv.DataId IN ({inClause})";

            var sqlParams = dataIds.Select((id, i) => new SqlParameter($"@did{i}", id)).ToArray();

            var values = await _db.ExecuteReaderAsync(valuesSql, r => new
            {
                DataId = r.GetInt64(0),
                FieldName = r.GetString(1),
                FieldValue = r.IsDBNull(2) ? null : r.GetString(2)
            }, sqlParams);

            var lookup = values.GroupBy(v => v.DataId)
                .ToDictionary(g => g.Key, g => g.ToDictionary(v => v.FieldName, v => v.FieldValue));

            foreach (var record in records)
            {
                if (lookup.TryGetValue(record.DataId, out var vals))
                {
                    record.Values = vals;
                }
            }
        }

        return records;
    }

    /// <summary>Get a single record by ID.</summary>
    public async Task<DataRecord?> GetByIdAsync(int tableId, long dataId)
    {
        const string sql = @"
            SELECT d.DataId, d.TableId, d.IsDeleted, d.CreatedAt, d.CreatedBy, d.UpdatedAt, d.UpdatedBy
            FROM sys_Data d
            WHERE d.DataId = @DataId AND d.TableId = @TableId AND d.IsDeleted = 0";

        var records = await _db.ExecuteReaderAsync(sql, r => new DataRecord
        {
            DataId = r.GetInt64(0),
            TableId = r.GetInt32(1),
            IsDeleted = r.GetBoolean(2),
            CreatedAt = r.GetDateTime(3),
            CreatedBy = r.IsDBNull(4) ? null : r.GetInt32(4),
            UpdatedAt = r.IsDBNull(5) ? null : r.GetDateTime(5),
            UpdatedBy = r.IsDBNull(6) ? null : r.GetInt32(6)
        },
        new SqlParameter("@DataId", dataId),
        new SqlParameter("@TableId", tableId));

        var record = records.FirstOrDefault();
        if (record == null) return null;

        const string valuesSql = @"
            SELECT f.FieldName, dv.FieldValue
            FROM sys_DataValues dv
            INNER JOIN sys_Fields f ON f.FieldId = dv.FieldId
            WHERE dv.DataId = @DataId";

        var values = await _db.ExecuteReaderAsync(valuesSql, r => new
        {
            FieldName = r.GetString(0),
            FieldValue = r.IsDBNull(1) ? null : r.GetString(1)
        }, new SqlParameter("@DataId", dataId));

        record.Values = values.ToDictionary(v => v.FieldName, v => v.FieldValue);
        return record;
    }

    /// <summary>Generic INSERT — works for ANY table.</summary>
    public async Task<long> InsertAsync(int tableId, Dictionary<string, string?> values, int? userId)
    {
        // 1. Insert the data record
        const string insertDataSql = "INSERT INTO sys_Data (TableId, CreatedBy) VALUES (@TableId, @CreatedBy)";
        var dataId = await _db.InsertAndGetIdAsync(insertDataSql,
            new SqlParameter("@TableId", tableId),
            new SqlParameter("@CreatedBy", (object?)userId ?? DBNull.Value));

        // 2. Insert field values
        var fields = await _tableService.GetFieldsAsync(tableId);
        foreach (var field in fields)
        {
            if (values.TryGetValue(field.FieldName, out var value))
            {
                const string insertValueSql = "INSERT INTO sys_DataValues (DataId, FieldId, FieldValue) VALUES (@DataId, @FieldId, @FieldValue)";
                await _db.ExecuteNonQueryAsync(insertValueSql,
                    new SqlParameter("@DataId", dataId),
                    new SqlParameter("@FieldId", field.FieldId),
                    new SqlParameter("@FieldValue", (object?)value ?? DBNull.Value));
            }
        }

        return dataId;
    }

    /// <summary>Generic UPDATE — works for ANY table.</summary>
    public async Task UpdateAsync(int tableId, long dataId, Dictionary<string, string?> values, int? userId)
    {
        // Update the timestamp
        const string updateDataSql = "UPDATE sys_Data SET UpdatedAt = GETDATE(), UpdatedBy = @UpdatedBy WHERE DataId = @DataId AND TableId = @TableId";
        await _db.ExecuteNonQueryAsync(updateDataSql,
            new SqlParameter("@DataId", dataId),
            new SqlParameter("@TableId", tableId),
            new SqlParameter("@UpdatedBy", (object?)userId ?? DBNull.Value));

        // Update field values (UPSERT pattern)
        var fields = await _tableService.GetFieldsAsync(tableId);
        foreach (var field in fields)
        {
            if (values.TryGetValue(field.FieldName, out var value))
            {
                const string upsertSql = @"
                    IF EXISTS (SELECT 1 FROM sys_DataValues WHERE DataId = @DataId AND FieldId = @FieldId)
                        UPDATE sys_DataValues SET FieldValue = @FieldValue WHERE DataId = @DataId AND FieldId = @FieldId
                    ELSE
                        INSERT INTO sys_DataValues (DataId, FieldId, FieldValue) VALUES (@DataId, @FieldId, @FieldValue)";
                await _db.ExecuteNonQueryAsync(upsertSql,
                    new SqlParameter("@DataId", dataId),
                    new SqlParameter("@FieldId", field.FieldId),
                    new SqlParameter("@FieldValue", (object?)value ?? DBNull.Value));
            }
        }
    }

    /// <summary>Soft Delete — marks record as deleted without removing it.</summary>
    public async Task SoftDeleteAsync(int tableId, long dataId, int? userId)
    {
        const string sql = "UPDATE sys_Data SET IsDeleted = 1, UpdatedAt = GETDATE(), UpdatedBy = @UpdatedBy WHERE DataId = @DataId AND TableId = @TableId";
        await _db.ExecuteNonQueryAsync(sql,
            new SqlParameter("@DataId", dataId),
            new SqlParameter("@TableId", tableId),
            new SqlParameter("@UpdatedBy", (object?)userId ?? DBNull.Value));
    }

    /// <summary>Get lookup items for a lookup field.</summary>
    public async Task<List<LookupItem>> GetLookupItemsAsync(int lookupTableId, string displayFieldName)
    {
        var sql = $@"
            SELECT d.DataId, dv.FieldValue
            FROM sys_Data d
            INNER JOIN sys_DataValues dv ON dv.DataId = d.DataId
            INNER JOIN sys_Fields f ON f.FieldId = dv.FieldId
            WHERE d.TableId = @TableId AND d.IsDeleted = 0
              AND f.FieldName = @FieldName
            ORDER BY dv.FieldValue";

        return await _db.ExecuteReaderAsync(sql, r => new LookupItem
        {
            DataId = r.GetInt64(0),
            DisplayValue = r.IsDBNull(1) ? "" : r.GetString(1)
        },
        new SqlParameter("@TableId", lookupTableId),
        new SqlParameter("@FieldName", displayFieldName));
    }
}
