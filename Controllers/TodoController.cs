
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using tp_todos.Mappers;
using tp_todos.Models;
using tp_todos.Services;
using tp_todos.ViewModels;

namespace tp_todos.Controllers
{
    public class TodoController : Controller
    {
        ISessionManagerService session;
        public TodoController(ISessionManagerService session)
        {
            this.session = session;
        }
        private Todo todo;
        private Todo Todo;

        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count;
            return View();
        }


        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();

            }
            List<Todo> list;
            if (HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();
            }
            else
            {
                list = session.Get<List<Todo>>("todos", HttpContext);
            }

            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);

            list.Add(todo);

            session.Add("todos", list, HttpContext);



            return RedirectToAction(nameof(Index));
        }
    }
}
