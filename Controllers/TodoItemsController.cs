using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webPagedemo.Model;

namespace webPagedemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemsController : ControllerBase
    {
        private static readonly List<ToDoItems> _todoItems = new() {
            new ToDoItems{
            Id =1,
            Name = "Learn .NET Core",
            IsComplete =true,
            Secret ="Shh!" ,
            },

             new ToDoItems{
            Id =2,
            Name = "Build web API",
            IsComplete =false,
            Secret ="Secret-2!" ,
            },

        };
        private static long _nextId = 3;
        [HttpGet]
        public ActionResult<List<ToDoItems>> GetTodoItems()
        {
            return _todoItems;
        }

        [HttpGet("{id}")]
        public ActionResult<ToDoItems> GetTodoItems(long id)
        {
            var todoItem = _todoItems.FirstOrDefault(t => t.Id == id);

            if (todoItem == null)
            {
                return NotFound();
            }


            return todoItem;

        }
        [HttpPost]
        public void PostTodoItem(ToDoItems todoitem)
        {
            todoitem.Id = _nextId;
            _todoItems.Add(todoitem);
        }
        [HttpDelete("{id}")]
        public void DeleteTodoItems(long id)
        {
            var todoItem = _todoItems.FirstOrDefault(t => t.Id == id);
            _todoItems.Remove(todoItem);
        }
        [HttpPut ("{id}")]
        public IActionResult PutTodoItems( long id, ToDoItems todoItem)
        {
            if (id != todoItem.Id)
            {
                return BadRequest();
            }
            var existingItem = _todoItems.FirstOrDefault(t => t.Id == id);
            if(existingItem == null)
            {
                return NotFound();
            }
            existingItem.Name = todoItem.Name;
            existingItem.IsComplete= todoItem.IsComplete;
            return NoContent();
        }

    }
}
