
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace ACM.Backend.Controllers
{
    [ApiController]
    [Route("api/ai/rag")]
    public class AiGatewayController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AiGatewayController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("sessions")]
        public Task<IActionResult> GetSessions()
        {
            return ForwardRequest("api/ai/rag/sessions");
        }

        [HttpGet("sessions/{sessionId:guid}")]
        public Task<IActionResult> GetSession(Guid sessionId)
        {
            return ForwardRequest(
                $"api/ai/rag/sessions/{sessionId}");
        }

        [HttpDelete("sessions/{sessionId:guid}")]
        public Task<IActionResult> DeleteSession(Guid sessionId)
        {
            return ForwardRequest(
                $"api/ai/rag/sessions/{sessionId}");
        }

        [HttpDelete("sessions/{sessionId:guid}/documents/{documentId:guid}")]
        public Task<IActionResult> DeleteDocument(
            Guid sessionId, Guid documentId)
        {
            return ForwardRequest(
                $"api/ai/rag/sessions/{sessionId}/documents/{documentId}");
        }

        [HttpPost("chat")]
        public Task<IActionResult> Chat()
        {
            return ForwardRequest("api/ai/rag/chat");
        }

        [HttpPost("process-document")]
        public Task<IActionResult> ProcessDocument()
        {
            return ForwardRequest("api/ai/rag/process-document");
        }

        private async Task<IActionResult> ForwardRequest(string path)
        {
            var client = _httpClientFactory.CreateClient("AIBackend");

            using var request = new HttpRequestMessage(
                new HttpMethod(Request.Method), path);

            if (HttpMethods.IsPost(Request.Method))
            {
                request.Content = new StreamContent(Request.Body);

                if (!string.IsNullOrEmpty(Request.ContentType))
                {
                    request.Content.Headers.TryAddWithoutValidation(
                        "Content-Type", Request.ContentType);
                }
            }

            try
            {
                using var response = await client.SendAsync(
                    request, HttpContext.RequestAborted);

                var body = await response.Content.ReadAsStringAsync();

                return new ContentResult
                {
                    StatusCode = (int)response.StatusCode,
                    Content = body,
                    ContentType = response.Content.Headers.ContentType
                        ?.ToString() ?? "application/json"
                };
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new
                {
                    message = "Unable to connect to the AI backend."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new
                {
                    message = "AI backend request timed out."
                });
            }
        }
    }
}
