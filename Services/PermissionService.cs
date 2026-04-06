using BlazorERP.Data;
using BlazorERP.Models;
using Microsoft.Data.SqlClient;

namespace BlazorERP.Services;

/// <summary>
/// Permission service — checks what a user/role can do on each table.
/// </summary>
public class PermissionService
{
    private readonly DbHelper _db;

    public PermissionService(DbHelper db)
    {
        _db = db;
    }

    /// <summary>Get permissions for a user on a specific table.</summary>
    public async Task<Permission?> GetUserPermissionAsync(int userId, int tableId)
    {
        const string sql = @"
            SELECT TOP 1 p.PermissionId, p.RoleId, p.TableId, p.CanView, p.CanCreate, p.CanEdit, p.CanDelete
            FROM sys_Permissions p
            INNER JOIN sys_UserRoles ur ON ur.RoleId = p.RoleId
            WHERE ur.UserId = @UserId AND p.TableId = @TableId
            ORDER BY p.CanView DESC, p.CanCreate DESC, p.CanEdit DESC, p.CanDelete DESC";

        var list = await _db.ExecuteReaderAsync(sql, r => new Permission
        {
            PermissionId = r.GetInt32(0),
            RoleId = r.GetInt32(1),
            TableId = r.GetInt32(2),
            CanView = r.GetBoolean(3),
            CanCreate = r.GetBoolean(4),
            CanEdit = r.GetBoolean(5),
            CanDelete = r.GetBoolean(6)
        },
        new SqlParameter("@UserId", userId),
        new SqlParameter("@TableId", tableId));

        return list.FirstOrDefault();
    }

    /// <summary>Get all permissions for a specific role.</summary>
    public async Task<List<Permission>> GetRolePermissionsAsync(int roleId)
    {
        const string sql = @"
            SELECT p.PermissionId, p.RoleId, p.TableId, t.TableName, t.DisplayName, 
                   p.CanView, p.CanCreate, p.CanEdit, p.CanDelete
            FROM sys_Permissions p
            INNER JOIN sys_Tables t ON t.TableId = p.TableId
            WHERE p.RoleId = @RoleId AND t.IsDeleted = 0
            ORDER BY t.DisplayName";

        return await _db.ExecuteReaderAsync(sql, r => new Permission
        {
            PermissionId = r.GetInt32(0),
            RoleId = r.GetInt32(1),
            TableId = r.GetInt32(2),
            TableName = r.GetString(3),
            TableDisplayName = r.GetString(4),
            CanView = r.GetBoolean(5),
            CanCreate = r.GetBoolean(6),
            CanEdit = r.GetBoolean(7),
            CanDelete = r.GetBoolean(8)
        },
        new SqlParameter("@RoleId", roleId));
    }

    /// <summary>Get all roles.</summary>
    public async Task<List<Role>> GetRolesAsync()
    {
        const string sql = "SELECT RoleId, RoleName, Description, IsDeleted FROM sys_Roles WHERE IsDeleted = 0 ORDER BY RoleName";
        return await _db.ExecuteReaderAsync(sql, r => new Role
        {
            RoleId = r.GetInt32(0),
            RoleName = r.GetString(1),
            Description = r.IsDBNull(2) ? null : r.GetString(2),
            IsDeleted = r.GetBoolean(3)
        });
    }

    /// <summary>Save/update permission for a role on a table.</summary>
    public async Task SavePermissionAsync(int roleId, int tableId, bool canView, bool canCreate, bool canEdit, bool canDelete)
    {
        const string sql = @"
            IF EXISTS (SELECT 1 FROM sys_Permissions WHERE RoleId = @RoleId AND TableId = @TableId)
                UPDATE sys_Permissions SET CanView = @CanView, CanCreate = @CanCreate, CanEdit = @CanEdit, CanDelete = @CanDelete
                WHERE RoleId = @RoleId AND TableId = @TableId
            ELSE
                INSERT INTO sys_Permissions (RoleId, TableId, CanView, CanCreate, CanEdit, CanDelete)
                VALUES (@RoleId, @TableId, @CanView, @CanCreate, @CanEdit, @CanDelete)";

        await _db.ExecuteNonQueryAsync(sql,
            new SqlParameter("@RoleId", roleId),
            new SqlParameter("@TableId", tableId),
            new SqlParameter("@CanView", canView),
            new SqlParameter("@CanCreate", canCreate),
            new SqlParameter("@CanEdit", canEdit),
            new SqlParameter("@CanDelete", canDelete));
    }
}
