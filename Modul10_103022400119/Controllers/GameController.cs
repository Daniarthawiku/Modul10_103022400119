using Microsoft.AspNetCore.Mvc;
using Modul10_103022400119.Models;

namespace Modul10_103022400119.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private List<Game> listGames = new List<Game>
        {
            new Game
            {
                Id = 1,
                Nama = "Valorant",
                Developer = "Riot Games",
                TahunRilis = 2020,
                Genre = "FPS",
                Rating = 8.5,
                Platform = new List<string> { "PC" },
                Mode = new List<string> { "Multiplayer" },
                IsOnline = true,
                harga = 0
            },
            new Game
            {
                Id = 2,
                Nama = "GTA V",
                Developer = "Rockstar Games",
                TahunRilis = 2013,
                Genre = "Open World",
                Rating = 9.5,
                Platform = new List<string> { "PC", "PS 4", "Xbox"},
                Mode = new List<string> { "Single-player", "Multiplayer" },
                IsOnline = true,
                harga = 300000
            },
            new Game
            {
                Id = 3,
                Nama = "The Witcher 3",
                Developer = "CD Projekt Red",
                TahunRilis = 2015,
                Genre = "RPG",
                Rating = 9.7,
                Platform = new List<string> { "PC", "PS 4", "Xbox", "Switch"},
                Mode = new List<string> { "Single-player",},
                IsOnline = false,
                harga = 250000
            }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Game>> GetAll()
        {

            return Ok (listGames);
        }

        [HttpGet("{id}")]
        public ActionResult<Game> GetGameById(int id)
        {
            var game = listGames.FirstOrDefault(g => g.Id == id);
            if (game == null)
            {
                return NotFound();
            }
            return Ok(listGames[id]);
        }

        [HttpPost]
        public ActionResult<Game> Create(Game newGame)
        {
            // newGame.Id = listGames.Max(g => g.Id) + 1;
            listGames.Add(newGame);
            return Ok(newGame);
            // return CreatedAtAction(nameof(GetGameById), new { id = newGame.Id }, newGame);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var game = listGames.FirstOrDefault(g => g.Id == id);
            if (game == null)
            {
                return NotFound();
            }
            listGames.Remove(game);
            return Ok(new { message = $"Game {id} berhasil dihapus" });
        }
    }
}
