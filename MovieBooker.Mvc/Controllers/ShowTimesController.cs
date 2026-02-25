using Microsoft.AspNetCore.Mvc;
using MovieBooker.Mvc.Services;

namespace MovieBooker.Mvc.Controllers
{
    public class ShowTimesController : Controller
    {
        private readonly ShowTimeApiClient _showTimeApi;

        public ShowTimesController(ShowTimeApiClient showTimeApi)
        {
            _showTimeApi = showTimeApi;
        }

        // GET: /ShowTimes/Index?movieId=1
        public async Task<IActionResult> Index(int movieId)
        {
            var showTimes = await _showTimeApi.GetByMovieAsync(movieId);
            return View(showTimes);
        }
    }

}
