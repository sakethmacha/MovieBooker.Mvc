using Microsoft.AspNetCore.Mvc;
using MovieBooker.Mvc.Services;

namespace MovieBooker.Mvc.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieApiClient _movieApi;

        public MoviesController(MovieApiClient movieApi)
        {
            _movieApi = movieApi;
        }

        // GET: /Movies
        public async Task<IActionResult> Index()
        {
            var movies = await _movieApi.GetMoviesAsync();
            return View(movies);
        }
    }
}
