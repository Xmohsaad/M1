using BlazorERP.Data;
using BlazorERP.Models;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace BlazorERP.Services;

/// <summary>
/// Authentication service — Login, password hashing, user management.
/// Uses classic ADO.NET.
/// </summary>
public class AuthService
{
    private readonly DbHelper _db;

    public AuthService(DbHelper db)
    {
        _db = db;
    }

    /// <summary>Simple SHA256 password hash (for demo purposes).</summary>
    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    /// <summary>Authenticate user by username and password.</summary>
    public async Task<AppUser?> LoginAsync(string username, string password)
    {
        var hash = HashPassword(password);
        const string sql = @"
            SELECT u.UserId, u.Username, u.FullName, u.Email, u.IsActive
            FROM sys_Users u
            WHERE u.Username = @Username AND u.PasswordHash = @PasswordHash 
              AND u.IsActive = 1 AND u.IsDeleted = 0";

        var users = await _db.ExecuteReaderAsync(sql, r => new AppUser
        {
            UserId = r.GetInt32(0),
            Username = r.GetString(1),
            FullName = r.GetString(2),
            Email = r.IsDBNull(3) ? null : r.GetString(3),
            IsActive = r.GetBoolean(4)
        },
        new SqlParameter("@Username", username),
        new SqlParameter("@PasswordHash", hash));

        var user = users.FirstOrDefault();
        if (user == null) return null;

        // Load roles
        const string rolesSql = @"
            SELECT r.RoleName FROM sys_Roles r
            INNER JOIN sys_UserRoles ur ON ur.RoleId = r.RoleId
            WHERE ur.UserId = @UserId AND r.IsDeleted = 0";

        user.Roles = await _db.ExecuteReaderAsync(rolesSql,
            r => r.GetString(0),
            new SqlParameter("@UserId", user.UserId));

        return user;
    }

    /// <summary>Get all users.</summary>
    public async Task<List<AppUser>> GetAllUsersAsync()
    {
        const string sql = @"
            SELECT u.UserId, u.Username, u.FullName, u.Email, u.IsActive, u.IsDeleted
            FROM sys_Users u WHERE u.IsDeleted = 0 ORDER BY u.FullName";

        return await _db.ExecuteReaderAsync(sql, r => new AppUser
        {
            UserId = r.GetInt32(0),
            Username = r.GetString(1),
            FullName = r.GetString(2),
            Email = r.IsDBNull(3) ? null : r.GetString(3),
            IsActive = r.GetBoolean(4),
            IsDeleted = r.GetBoolean(5)
        });
    }

    /// <summary>Create a new user.</summary>
    public async Task<int> CreateUserAsync(string username, string password, string fullName, string? email, int roleId)
    {
        var hash = HashPassword(password);
        const string sql = "INSERT INTO sys_Users (Username, PasswordHash, FullName, Email) VALUES (@Username, @PasswordHash, @FullName, @Email)";
        var userId = (int)await _db.InsertAndGetIdAsync(sql,
            new SqlParameter("@Username", username),
            new SqlParameter("@PasswordHash", hash),
            new SqlParameter("@FullName", fullName),
            new SqlParameter("@Email", (object?)email ?? DBNull.Value));

        const string roleSql = "INSERT INTO sys_UserRoles (UserId, RoleId) VALUES (@UserId, @RoleId)";
        await _db.ExecuteNonQueryAsync(roleSql,
            new SqlParameter("@UserId", userId),
            new SqlParameter("@RoleId", roleId));

        return userId;
    }

    /// <summary>Update the admin password hash to use our SHA256 hash (for first run).</summary>
    public async Task EnsureAdminPasswordAsync()
    {
        var hash = HashPassword("admin123");
        const string sql = "UPDATE sys_Users SET PasswordHash = @Hash WHERE Username = 'admin'";
        await _db.ExecuteNonQueryAsync(sql, new SqlParameter("@Hash", hash));
    }
}
