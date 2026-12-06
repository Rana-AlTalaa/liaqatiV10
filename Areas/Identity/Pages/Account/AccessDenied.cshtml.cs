// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this File to you under the MIT license.
#nullable disable

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Areas.Identity.Pages.Account
{
    // كل صفحات الموقع تتطلب دخولاً (MapRazorPages().RequireAuthorization)، وصفحة الرفض يجب أن تُعرض للمستخدم نفسه
    [AllowAnonymous]
    public class AccessDeniedModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
