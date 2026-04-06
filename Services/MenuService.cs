using BlazorERP.Data;
using BlazorERP.Models;
using Microsoft.Data.SqlClient;

namespace BlazorERP.Services;

/// <summary>
/// Dynamic Menu service — loads menu structure from the database.
/// </summary>
public class MenuService
{
    private readonly DbHelper _db;

    public MenuService(DbHelper db)
    {
        _db = db;
    }

    public async Task<List<MenuItem>> GetMenuTreeAsync()
    {
        const string sql = @"
            SELECT MenuId, ParentMenuId, Title, Url, IconCss, TableId, DisplayOrder, IsDeleted
            FROM sys_Menus WHERE IsDeleted = 0
            ORDER BY DisplayOrder";

        var allItems = await _db.ExecuteReaderAsync(sql, r => new MenuItem
        {
            MenuId = r.GetInt32(0),
            ParentMenuId = r.IsDBNull(1) ? null : r.GetInt32(1),
            Title = r.GetString(2),
            Url = r.IsDBNull(3) ? null : r.GetString(3),
            IconCss = r.IsDBNull(4) ? null : r.GetString(4),
            TableId = r.IsDBNull(5) ? null : r.GetInt32(5),
            DisplayOrder = r.GetInt32(6),
            IsDeleted = r.GetBoolean(7)
        });

        // Build tree structure
        var rootItems = allItems.Where(m => m.ParentMenuId == null).ToList();
        foreach (var item in rootItems)
        {
            item.Children = allItems.Where(m => m.ParentMenuId == item.MenuId).OrderBy(m => m.DisplayOrder).ToList();
        }

        return rootItems;
    }

    /// <summary>Build the URL for a menu item that links to a table.</summary>
    public static string GetMenuUrl(MenuItem item)
    {
        if (item.TableId.HasValue)
            return $"/table/{item.TableId.Value}";
        return item.Url ?? "#";
    }
}
