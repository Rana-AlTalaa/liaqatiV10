#nullable disable
namespace liaqatiV10.Areas.Admin.Pages.Replyconsultations
{
    public class IndexModel : PageModel
    {
        private readonly IRepoConsultation _repocons;

        public IndexModel(IRepoConsultation repocons)
        {
            _repocons = repocons;
        }

        public string Message { get; set; }
        public Consultation Consultation { get; set; }
        public List<Replyconsultation> ListOfReplyconsultation { get; set; } = new();

        public async Task OnGetAsync(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                Consultation = await _repocons.GetByIDAsync(id);
                if (Consultation != null)
                {
                    ListOfReplyconsultation = await _repocons.GetAllReplyAsync(id) ?? new();
                }
                else
                {
                    Message = "NotFound";
                }
            }
        }
    }
}
