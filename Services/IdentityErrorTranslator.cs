namespace liaqatiV10.Services
{
    /// <summary>
    /// ترجمة أخطاء ASP.NET Core Identity القياسية إلى رسائل عربية موحّدة
    /// لاستخدامها في صفحات التسجيل وتغيير/استعادة كلمة المرور وإدارة الحساب.
    /// </summary>
    public static class IdentityErrorTranslator
    {
        public static string Translate(IdentityError error) => error.Code switch
        {
            "DuplicateUserName" or "DuplicateEmail" =>
                "تعذّر استخدام هذا البريد الإلكتروني. إن كان لديك حساب فاستخدم تسجيل الدخول أو استعادة كلمة المرور.",
            "PasswordMismatch" => "كلمة المرور الحالية غير صحيحة.",
            "PasswordTooShort" => "كلمة المرور قصيرة جداً، يجب أن تكون 10 أحرف على الأقل.",
            "PasswordRequiresDigit" => "كلمة المرور يجب أن تحتوي على رقم واحد على الأقل.",
            "PasswordRequiresLower" => "كلمة المرور يجب أن تحتوي على حرف إنجليزي صغير.",
            "PasswordRequiresUpper" => "كلمة المرور يجب أن تحتوي على حرف إنجليزي كبير.",
            "PasswordRequiresNonAlphanumeric" => "كلمة المرور يجب أن تحتوي على رمز خاص.",
            "PasswordRequiresUniqueChars" => "كلمة المرور يجب أن تحتوي على 4 أحرف مختلفة على الأقل.",
            "InvalidToken" => "انتهت صلاحية الرابط أو تم استخدامه مسبقاً. اطلب رابطاً جديداً.",
            "InvalidEmail" => "البريد الإلكتروني غير صالح.",
            "InvalidUserName" => "اسم المستخدم غير صالح، استخدم حروفاً إنجليزية وأرقاماً فقط.",
            _ => error.Description
        };
    }
}
