using liaqatiV10.ViewModels;
using System.Globalization;

namespace liaqatiV10.Services
{
    public static class CommonMethods
    {
        public static string Id_Guid() => Guid.NewGuid().ToString();
        public static string SafeImage(string? path, string fallback = "/Images/default.png")
        {
            if (string.IsNullOrWhiteSpace(path)) return fallback;
            var p = path.Trim();
            if (p.StartsWith("~/")) p = "/" + p[2..];
            if ((p.StartsWith("/") && !p.StartsWith("//")) ||
                p.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                p.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return p;
            }
            return fallback;
        }
        public static string GetArabicDateTime(DateTime? dateTime) => dateTime?.ToString("dddd dd,MMMM,yyyy", new CultureInfo("ar-AE")) ?? "";
        public static QueryPageResult<T> GetPageResult<T>(IQueryable<T> ListOfData, QueryParameters qp) where T : class
        {
            if (qp.Size < 1) qp.Size = 10;
            if (qp.CurPage < 1) qp.CurPage = 1;

            QueryPageResult<T> queryPageResult = new()
            {
                TotalCount = ListOfData.Count()
            };
            queryPageResult.TotalPages = (int)Math.Ceiling(queryPageResult.TotalCount / (double)qp.Size);
            if (queryPageResult.TotalPages < qp.CurPage || qp.CurPage < 1)
            {
                qp.CurPage = 1;
            }
            if ((qp.CurPage - 1) > 0)
                queryPageResult.PreviousPage = qp.CurPage - 1;

            if ((qp.CurPage + 1) <= queryPageResult.TotalPages)
                queryPageResult.NextPage = qp.CurPage + 1;

            if (queryPageResult.TotalCount == 0)
                queryPageResult.FirstRowOnPage = queryPageResult.LastRowOnPage = 0;
            else
            {
                queryPageResult.FirstRowOnPage = (qp.CurPage - 1) * qp.Size + 1;
                queryPageResult.LastRowOnPage = Math.Min(qp.CurPage * qp.Size, queryPageResult.TotalCount);
            }

            queryPageResult.ListOfData = ListOfData.Skip(qp.Size * (qp.CurPage - 1)).Take(qp.Size);
            return queryPageResult;
        }
    }
}
