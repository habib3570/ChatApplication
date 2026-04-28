using System.ComponentModel.DataAnnotations;

namespace ChatApplication.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Email দিন")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password দিন")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "কমপক্ষে ৬ অক্ষর দিন")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Password আবার দিন")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password মিলছে না")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}