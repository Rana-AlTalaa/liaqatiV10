using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using liaqatiV10.Models;

namespace liaqatiV10.Pages.Notifications
{
    public class IndexModel : PageModel
    {
        public IRepoNotification _repoNotification;

        public IndexModel(IRepoNotification repoNotification)
        {
            _repoNotification = repoNotification;
        }

     
       



        [BindProperty(SupportsGet = true)]
        public VMListNotification List { get; set; }=new VMListNotification();


        public async Task OnGet(string? id)
        {
            DateTime? date = DateTime.Today;

            if(id is not null)
            {


                List<Notification> List2 = await _repoNotification.GetByUserAsync(id);

                List<Notification> n = List2.Where(n => n.DATE == DateTime.Today).ToList();


                List.Today = n;




                List<Notification> nn = List2.Where(n => n.DATE == DateTime.Today.AddDays(-1)).ToList();
                 List.yesterday = nn;

                
                // "أخرى" = كل الإشعارات غير تاريخ اليوم وأمس
                List2 = List2.Where(n => n.DATE != DateTime.Today && n.DATE != DateTime.Today.AddDays(-1)).ToList();

                List.Other = List2;
                

            }







        }
    }
}
