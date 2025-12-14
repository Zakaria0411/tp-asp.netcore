
using Microsoft.CodeAnalysis.CSharp.Syntax;
using tp_todos.Models;
using tp_todos.ViewModels;

namespace tp_todos.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {

            return new Todo
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut,

            };
        }
    }
}