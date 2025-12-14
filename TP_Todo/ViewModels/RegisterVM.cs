using System.ComponentModel.DataAnnotations;

namespace TP_Todo.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "L'identifiant est obligatoire")]
        public string Identifiant { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        public string MotDePasse { get; set; }

        [Required(ErrorMessage = "La confirmation de mot de passe est obligatoire")]
        public string ConfirmationMotDePasse { get; set; }
    }
}
