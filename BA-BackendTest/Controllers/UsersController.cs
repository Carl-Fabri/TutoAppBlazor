using Microsoft.AspNetCore.Mvc;
using BL.Models;

namespace BA_BackendTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // In-memory store
        private static readonly List<UserListModel> Users = new List<UserListModel>();
        private static int _nextId = 1;

        [HttpGet("GetUsers")]
        public ActionResult<List<UserListModel>> GetUsers()
        {
            return Ok(Users);
        }

        [HttpGet("GetUserById/{id}")]
        public ActionResult<UserListModel> GetUserById(int id)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost("CreateUser")]
        public ActionResult CreateUser([FromBody] UserListModel model)
        {
            model.Id = _nextId++;
            Users.Add(model);
            return CreatedAtAction(nameof(GetUserById), new { id = model.Id }, model);
        }

        [HttpPut("UpdateUser")]
        public ActionResult UpdateUser([FromBody] UserListModel model)
        {
            var existing = Users.FirstOrDefault(u => u.Id == model.Id);
            if (existing == null) return NotFound();
            existing.FirstName = model.FirstName;
            existing.LastName = model.LastName;
            existing.UserName = model.UserName;
            existing.Password = model.Password;
            return NoContent();
        }

        [HttpDelete("DeleteUser/{id}")]
        public ActionResult DeleteUser(int id)
        {
            var existing = Users.FirstOrDefault(u => u.Id == id);
            if (existing == null) return NotFound();
            Users.Remove(existing);
            return NoContent();
        }
    }
}
