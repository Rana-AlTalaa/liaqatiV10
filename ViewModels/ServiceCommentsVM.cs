namespace liaqatiV10.ViewModels
{
    public class ServiceCommentsVM
    {
        public List<Comment_Servies>? Comments { get; set; }
        public string? ServiceId { get; set; }
        public string? TypeName { get; set; }
        public bool IsSignedIn { get; set; }
    }

    public class ArticleCommentsVM
    {
        public List<Comments>? Comments { get; set; }
        public string? ArticleId { get; set; }
        public bool IsSignedIn { get; set; }
    }
}
