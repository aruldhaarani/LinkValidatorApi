using LinkValidatorApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LinkValidatorApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LinksController : ControllerBase
    {
        private readonly LinkService _linkService;

        public LinksController(LinkService linkService)
        {
            _linkService = linkService;
        }

        [HttpPost]
        public async Task<IActionResult> AddLinks([FromBody] System.Text.Json.JsonElement body)
        {
            List<string>? urls = null;

            try
            {
                if (body.ValueKind == System.Text.Json.JsonValueKind.Array)
                {
                    urls = System.Text.Json.JsonSerializer.Deserialize<List<string>>(body.GetRawText());
                }
                else if (body.ValueKind == System.Text.Json.JsonValueKind.Object)
                {
                    // Accept { "urls": [ ... ] } or { "url": "..." }
                    if (body.TryGetProperty("urls", out var p) && p.ValueKind == System.Text.Json.JsonValueKind.Array)
                    {
                        urls = System.Text.Json.JsonSerializer.Deserialize<List<string>>(p.GetRawText());
                    }
                    else if (body.TryGetProperty("url", out var single) && single.ValueKind == System.Text.Json.JsonValueKind.String)
                    {
                        urls = new List<string> { single.GetString()! };
                    }
                }
                else if (body.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    urls = new List<string> { body.GetString()! };
                }
            }
            catch (System.Text.Json.JsonException)
            {
                return BadRequest("Invalid JSON payload for URLs.");
            }

            if (urls == null || urls.Count == 0)
                return BadRequest("URL list is empty or payload shape is unsupported. Provide a JSON array of strings or { \"urls\": [..] }.");

            await _linkService.AddLinksAsync(urls);
            return Ok(new { message = $"{urls.Count} links added successfully." });
        }

        [HttpPost("validate")]
        public async Task<IActionResult> ValidateLinks()
        {
            await _linkService.ValidateAllAsync();
            return Ok(new { message = "Validation triggered successfully." });
        }

        [HttpGet("broken")]
        public async Task<IActionResult> GetBrokenLinks()
        {
            var broken = await _linkService.GetBrokenLinksAsync();
            return Ok(new { count = broken.Count, links = broken });
        }
    }
}
