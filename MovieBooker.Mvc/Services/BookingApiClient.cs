using MovieBooker.Mvc.Models.DTOs;
namespace MovieBooker.Mvc.Services
{
    public class BookingApiClient
    {
        private readonly HttpClient HttpClient;

        public BookingApiClient(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        // POST: api/bookings
        public async Task<BookingDto?> BookAsync(CreateBookingDto createBookingDto)
        {
            var response = await HttpClient.PostAsJsonAsync("api/bookings", createBookingDto);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<BookingDto>();
        }

        // GET: api/bookings/{id}
        public async Task<BookingDto?> GetAsync(int id)
        {
            return await HttpClient.GetFromJsonAsync<BookingDto>(
                $"api/bookings/{id}");
        }

        // DELETE: api/bookings/{id}
        public async Task CancelAsync(int id)
        {
            await HttpClient.DeleteAsync($"api/bookings/{id}");
        }
    }
}
