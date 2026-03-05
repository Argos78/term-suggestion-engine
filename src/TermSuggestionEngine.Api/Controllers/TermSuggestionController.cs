namespace TechnicalTest.TermSuggestionEngine.Api.Controllers;

[ApiController]
[Route("suggestions")]
public class TermSuggestionController(
    ITermSuggestionAppService termSuggestionAppService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(TermSuggestionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ComputeSuggestions([FromBody] TermSuggestionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Pattern))
        {
            return BadRequest(new ErrorResponse { Error = ApiErrors.InvalidRequest, Message = $"{nameof(request.Pattern)} must not be empty." });
        }

        if (request.NumberOfSuggestions <= 0)
        {
            return BadRequest(new ErrorResponse { Error = ApiErrors.InvalidRequest, Message = $"{nameof(request.NumberOfSuggestions)} must be greater than zero." });
        }

        var result = await termSuggestionAppService.GetTermSuggestionsAsync(request);

        return Ok(result);
    }
}
