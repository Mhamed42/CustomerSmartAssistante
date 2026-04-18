using System.ComponentModel.DataAnnotations;

namespace CustomerSmartAssistante.Models.User
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "National ID or Phone Number is required")]
        public string Identifier { get; set; } = string.Empty; // Can be National ID or Phone Number

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
}