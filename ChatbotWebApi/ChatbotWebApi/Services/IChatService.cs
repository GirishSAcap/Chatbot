using System.Threading;
using System.Threading.Tasks;

namespace ChatbotWebApi.Services
{
    public interface IChatService
    {
        Task<string> GenerateImageAsync(string prompt, string outputFileName, CancellationToken ct = default);
    }
}
