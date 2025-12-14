using System.ComponentModel.DataAnnotations;
using TP_Todo.Enums;
using TP_Todo.ViewModels;

namespace TP_Todo.Models
{
    public class Todo
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public string Description { get; set; }
        public DateTime DateLimite { get; set; }
        public State Statut { get; set; }

    }
}
