namespace Shared.Commom.Responses;

public class PageResponse<T>
{
public IEnumerable<T>? Data { get; set; }
public int TotalRecords { get; set; }
public int PageSize { get; set; } = 10 ;
public int PageNo { get; set; } =1;

}
