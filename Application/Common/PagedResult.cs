//using Far7tnaBackend.Application.DTOs.Categories;

//namespace Far7tnaBackend.Application.Common;
//public class PagedResult<T>
//{
//    private List<CategoryListItemDto> items;

//    public PagedResult(List<CategoryListItemDto> items, int total, int page, int pageSize)
//    {
//        this.items = items;
//        Total = total;
//        Page = page;
//        PageSize = pageSize;
//    }

//    public required int Page { get; set; }
//    public required int PageSize { get; set; }
//    public required int Total { get; set; }
//    public required IEnumerable<T> Items { get; set; }
//}

using System.Collections.Generic;
using System.Linq;

namespace Far7tnaBackend.Application.Common
{
    public class PagedResult<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
        public IReadOnlyList<T> Items { get; set; } = new List<T>();

        public PagedResult()
        {
        }

        public PagedResult(IEnumerable<T> items, int total, int page, int pageSize)
        {
            Items = items.ToList();
            Total = total;
            Page = page;
            PageSize = pageSize;
        }
    }
}