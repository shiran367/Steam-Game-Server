using Microsoft.AspNetCore.Mvc;
using FirstHomeworkGame.BL;
using System.Diagnostics.Eventing.Reader;
using System.Xml.Linq;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FirstHomeworkGame.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        // GET: api/<UserController>
        [HttpGet]
        public List<User> Get()
        {
            User users = new User();

            return users.Read();

        }

        // GET api/<UserController>/5
        [HttpGet("GetUserGames/{id}")]
        public List<Game> Get(int id)
        {
            User users = new User();

            return users.ReadUsersGames(id);
        }



        // GET api/<UserController>/5
        [HttpGet("GetRecommendedGames/{id}")]
        public List<Game> Get3(int id)
        {
            User users = new User();

            return users.ReadRecommendedGames(id);
        }









        // POST api/<UserController>
        [HttpPost("Register")]
        public int Post([FromBody] User user)
        {
           
            int numEffected = user.Register();

            return numEffected;
        }




        // POST: api/User/5/AddGame
        [HttpPost("{userId}/AddGame")]
        public IActionResult AddGameToUser(int userId, [FromBody] Game game)
        {
            try
            {
                User user = new User();
                user.Id = userId; // מגדירים את ה-ID של המשתמש שקיבלנו מה-URL

                bool isSuccess = user.AddGameToCollection(userId,game);

                if (isSuccess)
                {
                    return Ok(new { message = "The game was successfully added to your collection!" });
                }
                else
                {
                    return BadRequest(new { message = "Failed to add the game. It might already be in your collection." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error: " + ex.Message });
            }
        }







        [HttpPost("Login/{email}/{password}")]
        public IActionResult PostLogin(string email, string password)
        {

            User user = new User();

            var result = user.Login(email, password);

            if (result.id !=0)
            {
                return Ok(new
                {
                    id = result.id,
                    name = result.name,
                    email = result.email,
                    message = "Login successful! Welcome back."
                });
            }
            else
            {
                return NotFound(new
                {
                    message = "Login failed: Invalid email or password."
                });
            }
        }



        // PUT api/<UserController>/5
        [HttpPut("Update/{id}/{name}/{password}")]
        public IActionResult Put(int id, [FromRoute] string name, string password)
        {
            User user = new User();
            bool result =user.UpdateUser(id,name,password);

            if(result) {

                return Ok(new
                {
                   
                    message = "Update success."
                });
            }
            else
            {
                return NotFound(new
                {
                    message = "Update failed: Invalid id or name or password."
                });
            }

        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            User user = new User();
            bool result = user.DeleteUser(id);

            if (result)
            {

                return Ok(new
                {
                   
                    message = "Delete success."
                });
            }
            else
            {
                return NotFound(new
                {
                    message = "Delete failed: Invalid id."
                });
            }
        }

    }

}

