using MovieBooker.Mvc.Models.DTOs;
namespace MovieBooker.Mvc.Services
{
    public class SeatApiClient
    {
        private readonly HttpClient HttpClient;

        public SeatApiClient(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<List<SeatDto>?> GetAvailableSeatsAsync(int showTimeId)
        {
            return await HttpClient.GetFromJsonAsync<List<SeatDto>>(
                $"api/seats/available/{showTimeId}");
        }
    }

}
