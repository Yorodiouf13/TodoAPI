using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoService _todoService;

        public TodoController(TodoService todoService)
        {
            _todoService = todoService;
        }

        // ============================
        // GET ALL TODOS
        // Accessible User et Admin
        // ============================

        [Authorize]
        [HttpGet]
        public ActionResult<List<Todo>> Get()
        {
            return _todoService.Get();
        }

        // ============================
        // GET TODO BY ID
        // Accessible User et Admin
        // ============================

        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<Todo> Get(string id)
        {
            var todo = _todoService.Get(id);

            if (todo == null)
                return NotFound();

            return todo;
        }

        // ============================
        // CREATE TODO
        // Admin seulement
        // ============================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult<Todo> Create(Todo todo)
        {
            _todoService.Create(todo);

            return CreatedAtAction(nameof(Get), new { id = todo.Id }, todo);
        }

        // ============================
        // UPDATE TODO
        // Admin seulement
        // ============================

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult Update(string id, Todo todo)
        {
            var existingTodo = _todoService.Get(id);

            if (existingTodo == null)
                return NotFound();

            _todoService.Update(id, todo);

            return NoContent();
        }

        // ============================
        // DELETE TODO
        // Admin seulement
        // ============================

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var todo = _todoService.Get(id);

            if (todo == null)
                return NotFound();

            _todoService.Delete(id);

            return NoContent();
        }
    }
}