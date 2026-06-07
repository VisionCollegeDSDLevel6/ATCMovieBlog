using System.Text.Json;
using ATCMovieBlog.DTOs;

namespace ATCMovieBlog.Services
{
    public class MovieApiService
    {
        private readonly HttpClient _httpClient;

        public MovieApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<MovieApiDto?> GetMovieAsync(string title)
        {
            var response = await _httpClient.GetAsync(
                $"https://www.omdbapi.com/?t={title}&apikey=5eb5569e");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<MovieApiDto>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }
    }
}