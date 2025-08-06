public class OrderParams
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;

    public string SortBy { get; set; } = "OrderDate";   // ✅ mặc định
    public string Status { get; set; } = "";            // ✅ cho phép tất cả
    public string SearchTerm { get; set; } = "";        // ✅ không lọc từ khoá
}
