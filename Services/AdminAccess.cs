using System.Security.Claims;

namespace liaqatiV10.Services
{
    /// <summary>
    /// دوال موحّدة لفحص صلاحية الإدارة أو ملكية الخبير للعناصر داخل لوحة التحكم.
    /// </summary>
    public static class AdminAccess
    {
        public static bool IsAdmin(ClaimsPrincipal user) =>
            user.HasClaim(c => c.Type == Database.Admin && c.Value == "true");

        public static string? CurrentUserId(ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.NameIdentifier);

        public static bool CanManage(ClaimsPrincipal user, string? ownerUserId) =>
            IsAdmin(user) || (!string.IsNullOrEmpty(ownerUserId) && ownerUserId == CurrentUserId(user));

        public static string? ExpertScopeUserId(ClaimsPrincipal user) =>
            IsAdmin(user) ? null : CurrentUserId(user);
    }
}