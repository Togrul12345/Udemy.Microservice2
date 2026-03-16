using System.ComponentModel.DataAnnotations;

namespace UdemyMicroservice.Web.Pages.Auth.SignIn
{
    public record SignInViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }
        public static SignInViewModel Empty => new SignInViewModel()
        {

            Email = string.Empty,
            Password = string.Empty
        };
    }
}
