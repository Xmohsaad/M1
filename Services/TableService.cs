using BlazorERP.Data;
using BlazorERP.Models;
using Microsoft.Data.SqlClient;

namespace BlazorERP.Services;

/// <summary>
/// Service for managing table and field definitions (metadata).
/// </summary>
public class TableService
{
    private readonly DbHelper _db;

    public TableService(DbHelper db)
    {
        _db = db;
    }

    public async Task<List<TableDefinition>> GetAllTablesAsync()
    {
        const string sql = "SELECT TableId, TableName, DisplayName, IconCss, IsDeleted, CreatedAt, UpdatedAt FROM sys_Tables WHERE IsDeleted = 0 ORDER BY TableName";
        return await _db.ExecuteReaderAsync(sql, r => new TableDefinition
        {
            TableId = r.GetInt32(0),
            TableName = r.GetString(1),
            DisplayName = r.GetString(2),
            IconCss = r.IsDBNull(3) ? null : r.GetString(3),
            IsDeleted = r.GetBoolean(4),
            CreatedAt = r.GetDateTime(5),
            UpdatedAt = r.IsDBNull(6) ? null : r.GetDateTime(6)
        });
    }

    public async Task<TableDefinition?> GetTableByIdAsync(int tableId)
    {
        const string sql = "SELECT TableId, TableName, DisplayName, IconCss, IsDeleted, CreatedAt, UpdatedAt FROM sys_Tables WHERE TableId = @TableId AND IsDeleted = 0";
        var list = await _db.ExecuteReaderAsync(sql, r => new TableDefinition
        {
            TableId = r.GetInt32(0),
            TableName = r.GetString(1),
            DisplayName = r.GetString(2),
            IconCss = r.IsDBNull(3) ? null : r.GetString(3),
            IsDeleted = r.GetBoolean(4),
            CreatedAt = r.GetDateTime(5),
            UpdatedAt = r.IsDBNull(6) ? null : r.GetDateTime(6)
        }, new SqlParameter("@TableId", tableId));
        return list.FirstOrDefault();
    }

    public async Task<List<FieldDefinition>> GetFieldsAsync(int tableId)
    {
        const string sql = @"SELECT FieldId, TableId, FieldName, DisplayName, FieldType, MaxLength, 
                             IsRequired, IsVisible, IsEditable, DisplayOrder, DefaultValue, 
                             LookupTableId, LookupDisplayField, IsDeleted 
                             FROM sys_Fields WHERE TableId = @TableId AND IsDeleted = 0 
                             ORDER BY DisplayOrder";
        return await _db.ExecuteReaderAsync(sql, r => new FieldDefinition
        {
            FieldId = r.GetInt32(0),
            TableId = r.GetInt32(1),
            FieldName = r.GetString(2),
            DisplayName = r.GetString(3),
            FieldType = r.GetString(4),
            MaxLength = r.IsDBNull(5) ? null : r.GetInt32(5),
            IsRequired = r.GetBoolean(6),
            IsVisible = r.GetBoolean(7),
            IsEditable = r.GetBoolean(8),
            DisplayOrder = r.GetInt32(9),
            DefaultValue = r.IsDBNull(10) ? null : r.GetString(10),
            LookupTableId = r.IsDBNull(11) ? null : r.GetInt32(11),
            LookupDisplayField = r.IsDBNull(12) ? null : r.GetString(12),
            IsDeleted = r.GetBoolean(13)
        }, new SqlParameter("@TableId", tableId));
    }

    public async Task<int> CreateTableAsync(string tableName, string displayName, string? iconCss)
    {
        const string sql = "INSERT INTO sys_Tables (TableName, DisplayName, IconCss) VALUES (@TableName, @DisplayName, @IconCss)";
        var id = await _db.InsertAndGetIdAsync(sql,
            new SqlParameter("@TableName", tableName),
            new SqlParameter("@DisplayName", displayName),
            new SqlParameter("@IconCss", (object?)iconCss ?? DBNull.Value));
        return (int)id;
    }

    public async Task UpdateTableAsync(int tableId, string displayName, string? iconCss)
    {
        const string sql = "UPDATE sys_Tables SET DisplayName = @DisplayName, IconCss = @IconCss, UpdatedAt = GETDATE() WHERE TableId = @TableId";
        await _db.ExecuteNonQueryAsync(sql,
            new SqlParameter("@TableId", tableId),
            new SqlParameter("@DisplayName", displayName),
            new SqlParameter("@IconCss", (object?)iconCss ?? DBNull.Value));
    }

    public async Task<int> CreateFieldAsync(FieldDefinition field)
    {
        const string sql = @"INSERT INTO sys_Fields (TableId, FieldName, DisplayName, FieldType, MaxLength, IsRequired, IsVisible, IsEditable, DisplayOrder, DefaultValue, LookupTableId, LookupDisplayField)
                             VALUES (@TableId, @FieldName, @DisplayName, @FieldType, @MaxLength, @IsRequired, @IsVisible, @IsEditable, @DisplayOrder, @DefaultValue, @LookupTableId, @LookupDisplayField)";
        var id = await _db.InsertAndGetIdAsync(sql,
            new SqlParameter("@TableId", field.TableId),
            new SqlParameter("@FieldName", field.FieldName),
            new SqlParameter("@DisplayName", field.DisplayName),
            new SqlParameter("@FieldType", field.FieldType),
            new SqlParameter("@MaxLength", (object?)field.MaxLength ?? DBNull.Value),
            new SqlParameter("@IsRequired", field.IsRequired),
            new SqlParameter("@IsVisible", field.IsVisible),
            new SqlParameter("@IsEditable", field.IsEditable),
            new SqlParameter("@DisplayOrder", field.DisplayOrder),
            new SqlParameter("@DefaultValue", (object?)field.DefaultValue ?? DBNull.Value),
            new SqlParameter("@LookupTableId", (object?)field.LookupTableId ?? DBNull.Value),
            new SqlParameter("@LookupDisplayField", (object?)field.LookupDisplayField ?? DBNull.Value));
        return (int)id;
    }

    public async Task SoftDeleteTableAsync(int tableId)
    {
        const string sql = "UPDATE sys_Tables SET IsDeleted = 1, UpdatedAt = GETDATE() WHERE TableId = @TableId";
        await _db.ExecuteNonQueryAsync(sql, new SqlParameter("@TableId", tableId));
    }
}
