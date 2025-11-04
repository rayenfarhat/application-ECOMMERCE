using System.ComponentModel.DataAnnotations;

namespace WebApplication2.ViewModels
{
    public class CreateRoleViewModel
    {
        [Required(ErrorMessage = "Le nom du rôle est requis")]
        [Display(Name = "Nom du rôle")]
        public string RoleName { get; set; }
    }
}
