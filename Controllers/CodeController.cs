using Microsoft.AspNetCore.Mvc;
using CodeDebugger.Services;

namespace CodeDebugger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CodeController : ControllerBase
    {
        private readonly AiAnalysisService _aiService;
        private readonly DbService _dbService;

        public CodeController(AiAnalysisService aiService, DbService dbService)
        {
            _aiService = aiService;
            _dbService = dbService;
        }

        public class AnalyzeRequest
        {
            public string Language { get; set; } = string.Empty;
            public string Code { get; set; } = string.Empty;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze([FromBody] AnalyzeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Language) || string.IsNullOrWhiteSpace(request.Code))
            {
                return BadRequest("Language and Code are required.");
            }

            try
            {
                var response = await _aiService.AnalyzeCodeAsync(request.Language, request.Code);
                var id = await _dbService.InsertAnalysisAsync(request.Language, request.Code, response);

                return Ok(new { id, aiResponse = response });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}
