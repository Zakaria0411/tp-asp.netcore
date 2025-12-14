using System;
using Mono.TextTemplating;
using tp_todos.ViewModels;

namespace tp_todos.Models
{
    public class Todo
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public string Description { get; set; }
        public DateTime DateLimite { get; set; }
        public Enums.State Statut { get; set; }


    }
}