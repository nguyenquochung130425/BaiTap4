using System.ComponentModel.DataAnnotations;

namespace BaiTap4.Models
{
    public class User
    {
        [Required(ErrorMessage = "Không được để trống")]
        [StringLength(50, MinimumLength = 3,
        ErrorMessage = "Tên từ 3 đến 50 ký tự")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Không được để trống")]
        [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
        public string Password { get; set; }

        [Compare("Password",
        ErrorMessage = "Xác nhận mật khẩu không đúng")]
        public string ConfirmPassword { get; set; }
    }
}