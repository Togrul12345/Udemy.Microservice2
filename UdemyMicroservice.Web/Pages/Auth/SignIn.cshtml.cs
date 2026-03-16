using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UdemyMicroservice.Web.Pages.Auth.SignIn;

namespace UdemyMicroservice.Web.Pages.Auth
{
    public class SignInModel : PageModel
    {
        public required SignInViewModel SignInViewModel { get; set; } = SignInViewModel.Empty;
        public void OnGet()
        {
        }
    }
}
