using Galaxy.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Galaxy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecommendationsController : ControllerBase
    {
        private readonly SeatAdvisor _advisor;

        public RecommendationsController(SeatAdvisor advisor) => _advisor = advisor;

        [HttpPost]
        public async Task<IActionResult> Suggest([FromBody] RecommendationRequest request, CancellationToken ct)
        {
            var text = request.Text?.Trim();
            if (string.IsNullOrEmpty(text)) return BadRequest("Nasıl bir masa istediğini yaz.");
            if (text.Length > 300) return BadRequest("İsteğini en fazla 300 karakterle yaz.");
            return Ok(await _advisor.SuggestAsync(text, ct));
        }

        public class RecommendationRequest
        {
            public string? Text { get; set; }
        }
    }
}
