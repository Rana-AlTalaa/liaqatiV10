namespace liaqatiV10.Models
{
    public class ContactUs : BaseEntity
    {
        [Required, Display(Name = "الإسم الكامل")]
        public string? FullName { get; set; }

        [Required, EmailAddress, Display(Name = "البريد الإلكتروني")]
        public string? Email { get; set; }

        [Required, Display(Name = "رقم الهاتف")]
        public string? Phone { get; set; }
        [Required, Display(Name = "الملاحظات"), StringLength(500, MinimumLength = 10, ErrorMessage = " رجاءً ادخل ملاحظاتك")]

        public string? MessageContent { get; set; }

    }
}
