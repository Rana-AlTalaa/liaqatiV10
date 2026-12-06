namespace liaqatiV10.Pages.Favorites
{
    public class CreateModel : PageModel
    {
        readonly IRepoFavorite _repoFavorite;

        public CreateModel(IRepoFavorite repoFavorite)
        {
            _repoFavorite = repoFavorite;
        }

        [BindProperty(SupportsGet = true)]
        public Favorite favorite { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? returnUrl { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userid))
            {
                return Challenge();
            }

            favorite.Id = CommonMethods.Id_Guid();
            favorite.UserId = userid;

            await _repoFavorite.AddEntityAsync(favorite);

            if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
            {
                returnUrl = Url.Content("~/");
            }
            return LocalRedirect(returnUrl);
        }
    }
}
