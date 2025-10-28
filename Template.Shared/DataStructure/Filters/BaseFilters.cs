namespace Template.Shared.DataStructure.Filters;

public abstract class BaseFilters
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
