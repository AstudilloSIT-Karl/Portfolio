
using System.Net.Http.Headers;

namespace Portfolio.Services
{
    public class SupabaseStorageService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public SupabaseStorageService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> UploadImageAsync(IFormFile image)
        {
            if (image == null || image.Length == 0)
                throw new ArgumentException("No image was selected.");

            var allowedTypes = new[]
            {
                "image/jpeg",
                "image/png",
                "image/webp"
            };

            if (!allowedTypes.Contains(image.ContentType))
                throw new ArgumentException(
                    "Only JPG, PNG, and WebP images are allowed.");

            var supabaseUrl = _configuration["Supabase:Url"];
            var secretKey = _configuration["Supabase:SecretKey"];

            if (string.IsNullOrWhiteSpace(supabaseUrl) ||
                string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException(
                    "Supabase settings are missing from User Secrets.");
            }

            var extension = Path.GetExtension(image.FileName)
                .ToLowerInvariant();

            var fileName = $"{Guid.NewGuid()}{extension}";

            var baseUrl = supabaseUrl.Trim().TrimEnd('/');

            var uploadUrl =
                $"{baseUrl}/storage/v1/object/Project-Images/{Uri.EscapeDataString(fileName)}";

            using var content = new StreamContent(image.OpenReadStream());

            content.Headers.ContentType =
                new MediaTypeHeaderValue(image.ContentType);

            using var request = new HttpRequestMessage(
                HttpMethod.Post, uploadUrl);

            request.Headers.Add("apikey", secretKey);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", secretKey);

            request.Headers.Add("x-upsert", "false");
            request.Content = content;

            using var response = await _httpClient.SendAsync(request);

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Supabase upload failed: {responseBody}");
            }

            return
    $"{baseUrl}/storage/v1/object/public/Project-Images/{Uri.EscapeDataString(fileName)}";
        }
    }
}
