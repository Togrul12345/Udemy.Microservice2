using System.ComponentModel.DataAnnotations;

namespace UdemyMicroservice.Web.Pages.Auth.SignUp
{
    public record SignUpViewModel
    {
        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Username is required.")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }
      
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string PasswordConfirm { get; set; }

       



        public static SignUpViewModel Empty => new SignUpViewModel()
        {
            Email = string.Empty,
            FirstName = string.Empty,
            LastName = string.Empty,
            Password = string.Empty,
            PasswordConfirm = string.Empty,
            UserName = string.Empty
        };
            
        public static SignUpViewModel Example => new SignUpViewModel()
        {
            Email = "adil@gmail.com",
            FirstName = "Adil",
            LastName = "Bekirov",
            Password = "123456",
            PasswordConfirm = "123456",
            UserName = "adilbekirov"
        };
    }
}
