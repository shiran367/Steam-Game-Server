using Microsoft.AspNetCore.Mvc;
using FirstHomeworkGame.BL;
using System.Xml.Linq;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FirstHomeworkGame.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        // GET: api/<GameController>
        [HttpGet]
        public IEnumerable<Game> Get()
        {

            Game games = new Game();

            return games.Read();
        }


        [HttpGet("GetByName/{name}")]
        public IEnumerable<Game> Get1(string name)
        {

            Game games = new Game();

            return games.GetByName(name);
        }




        [HttpGet("SearchInMyGame/{id}/{name}")]
        public IEnumerable<Game> Get2(int id,string name)
        {

            Game games = new Game();

            return games.SearchInMyGame(id,name);
        }




        [HttpGet("GetAllTags")]
        public IEnumerable<string> Get2()
        {

            Game games = new Game();

            return games.GetAllTags();
        }

        [HttpGet("GetByTags")]
        public List<Game> Get3([FromQuery] string[] tag)
        {

            Game games = new Game();

            return games.GetByTags(tag);
        }




        // GET api/<GameController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            Game gameModel = new Game();

            Game foundGame = gameModel.GetById(id);

            if (foundGame == null)
            {
                return NotFound(new { message = $"Game with ID {id} was not found." });
            }

            return Ok(foundGame);


        }

        // POST api/<GameController>
        [HttpPost]
        public int Post([FromBody] Game game)
        {

           int numEffected= game.InsertGame();

           return numEffected;

        }




        [HttpPost("MyGame")]
        public IActionResult Post2([FromQuery] int userId, [FromQuery] int gameId)
        {
            try
            {
                Game game = new Game();
                int numEffected = game.InsertMyGame(userId, gameId);
                return Ok(numEffected);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }




        // PUT api/<GameController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Game game)
        {
            if (id != game.Id)
            {
                return BadRequest(new { message = "ID mismatch: The ID in the URL does not match the object ID." });
            }

            bool result = game.UpdateGame(id,game);

            if (result)
            {
                return Ok(new { message = "Game updated successfully" });
            }
            else
            {
                return NotFound(new { message = $"Update failed: Game with ID {id} was not found." });
            }
        }

        // DELETE api/<GameController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            Game games = new Game();
            bool success = games.DeleteGame(id);

            if (success)
            {
                return Ok(new { message = "Game deleted successfully.", id = id });
            }
            else
            {
                return NotFound(new { message = $"Game with ID {id} was not found." });
            }
        }
    }
}
