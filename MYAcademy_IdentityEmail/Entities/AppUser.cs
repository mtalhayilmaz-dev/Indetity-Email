using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmail.Entities
{
    public class AppUser : IdentityUser
    {

        [Required(ErrorMessage ="Ad alanı  zorunludur")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Soyad alanı  zorunludur")]
        public string Surname { get; set; }
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        public int? ValidCode { get; set; }
        public DateTime? EmailVerificationCodeExpiry { get; set; }

        public bool RememberMe { get; set; }



    }
}
