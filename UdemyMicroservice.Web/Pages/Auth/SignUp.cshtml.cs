using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UdemyMicroservice.Web.Pages.Auth.SignUp;

namespace UdemyMicroservice.Web.Pages.Auth
{
    public class SignUpModel(SignUpService service) : PageModel
    {
        [BindProperty] public required SignUpViewModel SignUpViewModel { get; set; } = SignUpViewModel.Empty;
        public void OnGet()
        {

        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid == false)
            {
                return Page();
            }
            var result = await service.CreateAccount(SignUpViewModel);
            if (result.IsFail)
            {
                ModelState.AddModelError(string.Empty, result.Fail!.Title!);
                if (!string.IsNullOrEmpty(result.Fail.Detail))
                {
                    ModelState.AddModelError(string.Empty, result.Fail.Detail!);
                }
                return Page();
            }
            else
            {
                return RedirectToPage("/Index");
            }
        }

    }
}
