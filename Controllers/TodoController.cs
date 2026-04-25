using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    // this is the main folder where all logic we right no need of service and service implementiion 

    public class TodoController : Controller
    {
        private readonly TodoDbContext context;

        public TodoController(TodoDbContext todobcontext)
        {
            context = todobcontext;
        }

        public IActionResult Todos()
        {
          var todos =   context.Todos.ToList();
            return View(todos);
        }

        public IActionResult AddEditTodo()
        {
           
            return View();
        }
       
        [HttpPost]
        public IActionResult AddEditTodoSubmit(Todo todos)
        {
            if (todos.Id == 0)
            {
                context.Todos.Add(todos); 
            }
            else
            {
                context.Todos.Update(todos); 
            }

            context.SaveChanges(); // Data save karo
            return RedirectToAction("Todos");
        }

        public IActionResult DeleteTodo(int id)
        {
            var todo = context.Todos.Find(id);
            if (todo != null)
            {
                context.Todos.Remove(todo);
                context.SaveChanges();
            }
            return RedirectToAction("Todos");
        }
    

}
}
