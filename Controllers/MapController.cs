using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;

namespace IntercityCarRental.Controllers
{
    public class MapController(IHttpClientFactory clients, IConfiguration config) : Controller
    {
        public IActionResult Index() => View();

        [HttpGet("map/tiles/{z:int}/{x:int}/{y:int}.png")]
        [EnableRateLimiting("Map")]
        public Task<IActionResult> Tile(int z, int x, int y, CancellationToken cancellationToken)
        {
            if (z is < 0 or > 19 || x < 0 || y < 0 || x >= (1 << z) || y >= (1 << z))
                return Task.FromResult<IActionResult>(BadRequest());

            return Fetch($"https://maps.geoapify.com/v1/tile/positron/{z}/{x}/{y}.png",
                "image/png", cancellationToken);
        }

        [HttpGet("map/geocode")]
        [EnableRateLimiting("Map")]
        public Task<IActionResult> Geocode(string? text, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length > 300)
                return Task.FromResult<IActionResult>(BadRequest());

            var url = QueryHelpers.AddQueryString(
                "https://api.geoapify.com/v1/geocode/search?format=json", "text", text);
            return Fetch(url, "application/json", cancellationToken);
        }

        [HttpGet("map/route")]
        [EnableRateLimiting("Map")]
        public Task<IActionResult> Route(
            double? startLat, double? startLon, double? endLat, double? endLon,
            CancellationToken cancellationToken)
        {
            if (startLat is not (>= -90 and <= 90) || startLon is not (>= -180 and <= 180)
                || endLat is not (>= -90 and <= 90) || endLon is not (>= -180 and <= 180))
                return Task.FromResult<IActionResult>(BadRequest());

            var waypoints = string.Create(CultureInfo.InvariantCulture, $"{startLat},{startLon}|{endLat},{endLon}");
            var url = QueryHelpers.AddQueryString(
                "https://api.geoapify.com/v1/routing?mode=drive", "waypoints", waypoints);
            return Fetch(url, "application/json", cancellationToken);
        }

        private async Task<IActionResult> Fetch(string url, string contentType, CancellationToken cancellationToken)
        {
            var key = config["Geoapify:ApiKey"];
            if (string.IsNullOrWhiteSpace(key))
                return StatusCode(StatusCodes.Status503ServiceUnavailable);

            using var client = clients.CreateClient("Geoapify");
            try
            {
                using var response = await client.GetAsync(
                    QueryHelpers.AddQueryString(url, "apiKey", key), cancellationToken);
                if (!response.IsSuccessStatusCode)
                    return StatusCode(StatusCodes.Status502BadGateway);

                return File(await response.Content.ReadAsByteArrayAsync(cancellationToken), contentType);
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status502BadGateway);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
        }
    }
}
