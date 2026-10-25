namespace liaqatiV10.Models
{
    public abstract class BaseEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None), Key, HiddenInput]
        public string? Id { get; set; }
        // افتراضي null — لا قيمة ديناميكية هنا (DateTime.Now على المتغذّى ذي HasData
        // تجعل الموديل يتغيّر مع كل بناء = PendingModelChangesWarning).
        // الصفحات تضبط CreatedDate عند الإنشاء، أو عبر Interceptor لاحقًا.
        public DateTime? CreatedDate { get; set; }

    }
}
