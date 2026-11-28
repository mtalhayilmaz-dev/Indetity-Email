using Microsoft.AspNetCore.Http;
namespace MYAcademy_IdentityEmail.Models
{
    

    public class ProfileViewModel
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? Email { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile? Image { get; set; } // Yeni fotoğraf seçmek için

        // Şifre değiştirmek isterse
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }
    }
}
