namespace BlazorERP.Models;

public class TableDefinition
{
    public int TableId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? IconCss { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class FieldDefinition
{
    public int FieldId { get; set; }
    public int TableId { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string FieldType { get; set; } = "string";
    public int? MaxLength { get; set; }
    public bool IsRequired { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool IsEditable { get; set; } = true;
    public int DisplayOrder { get; set; }
    public string? DefaultValue { get; set; }
    public int? LookupTableId { get; set; }
    public string? LookupDisplayField { get; set; }
    public bool IsDeleted { get; set; }
}

public class DataRecord
{
    public long DataId { get; set; }
    public int TableId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public Dictionary<string, string?> Values { get; set; } = new();
}

public class MenuItem
{
    public int MenuId { get; set; }
    public int? ParentMenuId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Url { get; set; }
    public string? IconCss { get; set; }
    public int? TableId { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsDeleted { get; set; }
    public List<MenuItem> Children { get; set; } = new();
}

public class AppUser
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsDeleted { get; set; }
}

public class Permission
{
    public int PermissionId { get; set; }
    public int RoleId { get; set; }
    public int TableId { get; set; }
    public string? TableName { get; set; }
    public string? TableDisplayName { get; set; }
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public class LookupItem
{
    public long DataId { get; set; }
    public string DisplayValue { get; set; } = string.Empty;
}
