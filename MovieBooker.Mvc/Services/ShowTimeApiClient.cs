using MovieBooker.Mvc.Models.DTOs;
namespace MovieBooker.Mvc.Services
{
    public class ShowTimeApiClient
    {
        private readonly HttpClient HttpClient;

        public ShowTimeApiClient(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        // GET: api/showtimes/movie/{movieId}
        public async Task<List<ShowTimeDto>> GetByMovieAsync(int movieId)
        {
            return await HttpClient.GetFromJsonAsync<List<ShowTimeDto>>($"api/showtimes/movie/{movieId}");
        }
    }
}
