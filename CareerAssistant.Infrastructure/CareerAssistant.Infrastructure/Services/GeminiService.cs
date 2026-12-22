using CareerAssistant.Core.IServices;
using CareerAssistant.Core.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CareerAssistant.Infrastructure.Services;

/// <summary>
/// Provides text generation through the Google Gemini API.
/// </summary>
public class GeminiService : IAiService
{
    #region Dependencies

    private readonly HttpClient _httpClient;
    private readonly GeminiSettings _settings;
    private readonly ILogger<GeminiService> _logger;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="GeminiService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to call Gemini.</param>
    /// <param name="options">The configured Gemini settings.</param>
    /// <param name="logger">The logger used to record API errors.</param>
    public GeminiService(HttpClient httpClient, IOptions<GeminiSettings> options, ILogger<GeminiService> logger)
    {
        _httpClient = httpClient;
        _settings = options.Value;
        _logger = logger;
    }

    #endregion

    #region Text Generation

    /// <summary>
    /// Generates text using the configured Gemini model.
    /// </summary>
    /// <param name="prompt">The prompt to send to Gemini.</param>
    /// <returns>The generated text.</returns>
    public async Task<string> GenerateAsync(string prompt)
    {
        // Build the Gemini endpoint and request payload.
        var url = $"{_settings.BaseUrl}/models/{_settings.Model}:generateContent";
        var body = new
        {
            contents = new[]
              {
                    new { parts = new[] { new { text = prompt } } }
                },
            //This tells Gemini to return only JSON, with no extra words around it.
            generationConfig = new
            {
                responseMimeType = "application/json"
            }
        };

        // Send the prompt to Gemini using the configured API key.
        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(body)
        };
        request.Headers.Add("x-goog-api-key", _settings.ApiKey);
        _logger.LogInformation("Calling Gemini at {Url}", url);
        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Gemini call failed with {Status}: {Error}", (int)response.StatusCode, error);
            throw new InvalidOperationException("The AI service could not process the request.");
        }

        // Extract the generated text from the Gemini response.
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        var text = json.RootElement
               .GetProperty("candidates")[0]
               .GetProperty("content")
               .GetProperty("parts")[0]
               .GetProperty("text")
               .GetString();

        return text ?? string.Empty;
    }

    #endregion
}