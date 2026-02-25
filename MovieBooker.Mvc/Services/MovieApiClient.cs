using MovieBooker.Mvc.Models.DTOs;
namespace MovieBooker.Mvc.Services
{
    public class MovieApiClient
    {
        private readonly HttpClient HttpClient;

        public MovieApiClient(HttpClient httpClient)
        {
            HttpClient = httpClient;
            Console.WriteLine(HttpClient.BaseAddress);

        }

        // GET: api/movies
        public async Task<List<MovieDto>?> GetMoviesAsync()
        {
            return await HttpClient.GetFromJsonAsync<List<MovieDto>>("api/movies");
        }
    }
}
