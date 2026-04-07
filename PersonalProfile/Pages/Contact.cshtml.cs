using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualBasic;

namespace PersonalProfile.Pages
{
    public class ContactModel : PageModel
    {
        //Declaring Properties
        public string ContactEmail { get; set; } = "20243577s.ubaguio.edu";
        public string PhoneNumber { get; set; } = "+639 123 45678";
        public string Address { get; set; } = "Tuba, Philex Mines";

        public void OnGet()
        {
        }
    }
}
