using TP_Todo.Models;
using TP_Todo.ViewModels;

namespace TP_Todo.Mappers
{
    public class UserMapper
    {
        public static User FromRegisterVM(RegisterVM vm)
        {
            return new User
            {
                Identifiant = vm.Identifiant,
                MotDePasse = vm.MotDePasse
            };
        }
    }
}
