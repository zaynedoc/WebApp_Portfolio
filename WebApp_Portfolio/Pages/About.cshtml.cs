using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp_Portfolio.Pages
{
    public class AboutModel : PageModel
    {
        /*
         * OnGet() - Runs when the About page is requested
         * 
         * Currently empty since we're using static content.
         * Later you could load dynamic data like:
         * - Skills from a database
         * - Education history
         * - Work experience
         */
        public void OnGet()
        {
        }
    }
}
