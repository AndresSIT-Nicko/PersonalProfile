using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PersonalProfile.Pages
{
    public class AboutModel : PageModel
    {
        //Declaring Properties
        public string Name { get; set; } = " Andres Nicko P. ";
        public string Age { get; set; } = "19";
        public string Gender { get; set; } = "Male";
        public string Nationality { get; set; } = "Filipino";
        public string University { get; set; } = "University of Baguio";
        public string Course { get; set; } = "Bachelor of Science in Information Technology";
        public void OnGet()
        {
            //Initializing Properties
           // Name = "Nicko P. Andres";
           // Age = "19 ";
           // Gender = "";

        }
    }
}
