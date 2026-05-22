namespace DotnetApiTemplatev10.Models.Responses;

public class PaginationResponse<T>(List<T> data, int pageNumber, int pageSize, int totalRecords)
{
    public int PageNumber { get; set; } = pageNumber;
    public int PageSize { get; set; } = pageSize;
    public string? SortBy { get; set; }
    public string? SortDirection { get; set; }
    public int TotalRecords { get; set; } = totalRecords;
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling((double)TotalRecords / PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
    public List<T> List { get; set; } = data;
}