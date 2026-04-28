using Microsoft.AspNetCore.Mvc;
using TPModul9_103082400014.Models;

namespace tpmodul9_NIM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private static List<Movie> movies = new List<Movie>
        {
            new Movie {
                Title = "Pengabdi Setan",
                Director = "Joko Anwar",
                Stars = new List<string> { "Tara Basro", "Dimas Aditya" },
                Description = "keluarga yang mengalami teror supranatural setelah ibunya meninggal"
            },
            new Movie {
                Title = "Gundala",
                Director = "Joko Anwar",
                Stars = new List<string> { "Abimana Aryasatya", "Tara Basro" },
                Description = "Film Superhero"
            },
            new Movie {
                Title = "Perempuan Tanah Jahannam",
                Director = "Joko Anwar",
                Stars = new List<string> { "Tara Basro", "Marisa Anita" },
                Description = "film horor gore"
            }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Movie>> GetAllMovies()
        {
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public ActionResult<Movie> GetMovie(int id)
        {
            if (id < 0 || id >= movies.Count)
                return NotFound();

            return Ok(movies[id]);
        }

        [HttpPost]
        public ActionResult<Movie> PostMovie(Movie movie)
        {
            movies.Add(movie);
            return CreatedAtAction(nameof(GetMovie), new { id = movies.Count - 1 }, movie);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteMovie(int id)
        {
            if (id < 0 || id >= movies.Count)
                return NotFound();

            movies.RemoveAt(id);
            return NoContent();
        }
    }
}