using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webPagedemo.DAL;
using webPagedemo.Model;



namespace webPagedemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoItemsWithController : ControllerBase
    {
        [HttpGet]

        public ActionResult<ToDoItems> GetToDoItem()
        {
            using var conn = DataBase.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText=@"SELECT Id , Name, IsComplete, Secret FROM ToDoItems";
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return NotFound();
            return new ToDoItems
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                IsComplete = reader.GetBoolean(2),
                Secret = reader.IsDBNull(3) ? null: reader.GetString(3)
            };

           
            

        }
        [HttpGet("{id}")]
        public ActionResult<ToDoItems> GetTodoItem(int id)
        {
            using var conn = DataBase.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
            @"SELECT Id, Name, IsComplete, Secret FROM TodoItems WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", id);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return NotFound();
            return new ToDoItems
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                IsComplete = reader.GetBoolean(2),
                Secret = reader.IsDBNull(3) ? null : reader.GetString(3)
            };
        }
        [HttpPost]
        public ActionResult<ToDoItems> PostTodoItem(ToDoItems item)
        {
            using var conn = DataBase.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
            @"INSERT INTO TodoItems (Name, IsComplete, Secret)
VALUES ($Name, $IsComplete, $secret);
SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$Name", item.Name);
            cmd.Parameters.AddWithValue("$IsComplete", item.IsComplete);
            cmd.Parameters.AddWithValue("$Secret", item.Secret);
            item.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return CreatedAtAction(nameof(GetTodoItem), new { id = item.Id }, item);
        }
        [HttpPut("{id}")]
        public IActionResult PutTodoItem(int id, ToDoItems item)
        {
            if (id != item.Id)
                return BadRequest();
            using var conn = DataBase.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
            @"UPDATE TodoItems
SET Name=$name, IsComplete=$isComplete, Secret=$secret

WHERE Id=$id";
            cmd.Parameters.AddWithValue("$Id", item.Id);
            cmd.Parameters.AddWithValue("$Name", item.Name);
            cmd.Parameters.AddWithValue("$IsComplete", item.IsComplete);
            cmd.Parameters.AddWithValue("$Secret", item.Secret);
            int rows = cmd.ExecuteNonQuery();
            if (rows == 0)
                return NotFound();
            return NoContent();
        }


    }
}
