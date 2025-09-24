using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ChatbotWebApi.Services
{
    public class ChatService : IChatService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public ChatService(HttpClient http, IConfiguration config, IWebHostEnvironment env)
        {
            _http = http;
            _config = config;
            _env = env;
        }

        public async Task<string> GenerateImageAsync(string prompt, string outputFileName, CancellationToken ct = default)
        {
            var baseUrl = _config["Automatic1111:Url"]?.TrimEnd('/') ?? throw new InvalidOperationException("Automatic1111:Url missing in config");
            var url = $"{baseUrl}/sdapi/v1/txt2img";
            var payload = new
            {
                prompt = prompt,
                steps = 20,
                cfg_scale = 7.0,
                width = 768,
                height = 1024
            };

            var json = JsonSerializer.Serialize(payload);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var resp = await _http.PostAsync(url, content, ct);
            resp.EnsureSuccessStatusCode();

            var respJson = await resp.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(respJson);
            if (!doc.RootElement.TryGetProperty("images", out var imagesElem) || imagesElem.GetArrayLength() == 0)
                throw new Exception("No images returned from Automatic1111");

            var b64 = imagesElem[0].GetString() ?? throw new Exception("empty image data");
            var bytes = Convert.FromBase64String(b64);

            var relFolder = _config["Storage:ImageFolder"] ?? "wwwroot/generated";
            var fileName = outputFileName;
            if (!fileName.EndsWith(".png")) fileName += ".png";
            var diskPath = Path.Combine(_env.ContentRootPath, relFolder, fileName);
            await File.WriteAllBytesAsync(diskPath, bytes, ct);

            var urlPath = "/" + Path.Combine(relFolder.Replace("\\\\", "/").Replace("wwwroot/", ""), fileName).Replace("\\\\", "/");
            return urlPath;
        }
    }
}
