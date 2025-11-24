using System;

using System.Net.Http;

using System.Net.Http.Headers;

using System.Text;

using System.Text.Json;

using System.Threading.Tasks;



namespace DesktopCursorCopilot.Services;



public class OpenAIService : IAIService

{

    private readonly string _apiKey;

    private readonly string _model;

    private readonly HttpClient _httpClient;



    public OpenAIService(string apiKey, string model)

    {

        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));

        _model = model ?? throw new ArgumentNullException(nameof(model));



        _httpClient = new HttpClient

        {

            BaseAddress = new Uri("https://api.openai.com/v1/")

        };

        _httpClient.DefaultRequestHeaders.Authorization =

            new AuthenticationHeaderValue("Bearer", _apiKey);

    }



    public async Task<string> GenerateCursorPromptAsync(

        byte[] pngBytes,

        string systemPrompt,

        string userPrompt)

    {

        if (pngBytes == null || pngBytes.Length == 0)

        {

            throw new ArgumentException("PNG bytes are required.", nameof(pngBytes));

        }



        string base64Image = Convert.ToBase64String(pngBytes);

        string dataUrl = "data:image/png;base64," + base64Image;



        var payload = new

        {

            model = _model,

            messages = new object[]

            {

                new

                {

                    role = "system",

                    content = systemPrompt

                },

                new

                {

                    role = "user",

                    content = new object[]

                    {

                        new

                        {

                            type = "text",

                            text = userPrompt

                        },

                        new

                        {

                            type = "image_url",

                            image_url = new

                            {

                                url = dataUrl

                            }

                        }

                    }

                }

            }

        };



        string json = JsonSerializer.Serialize(payload);

        using var content = new StringContent(json, Encoding.UTF8, "application/json");



        using var response = await _httpClient.PostAsync("chat/completions", content);

        string responseJson = await response.Content.ReadAsStringAsync();



        if (!response.IsSuccessStatusCode)

        {

            throw new InvalidOperationException(

                $"OpenAI API error ({response.StatusCode}): {responseJson}"

            );

        }



        using var doc = JsonDocument.Parse(responseJson);

        var root = doc.RootElement;



        if (!root.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)

        {

            return string.Empty;

        }



        var message = choices[0].GetProperty("message");

        string? text = message.GetProperty("content").GetString();



        return text ?? string.Empty;

    }

}

