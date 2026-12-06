namespace liaqatiV10.ViewModels
{
    /// <summary>
    /// نموذج عرض الترويسة الموحّدة لصفحات الكتالوج (Hero + شريط البحث).
    /// </summary>
    public class CatalogHeroVM
    {
        public string Eyebrow { get; set; } = "خدمات لياقتي";
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string BackgroundImage { get; set; } = "/images/strong-man-training-gym.png";
        public string SearchPlaceholder { get; set; } = "ابحث هنا...";
        public string? SearchInputName { get; set; }
    }
}
