using ChatbotWebApi.Model;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatbotWebApi.Services
{
    public interface ITranscriptStore
    {
        Task AddMessageAsync(string sessionId, string role, string text);
        Task<List<TranscriptMessage>> GetRecentMessagesAsync(string sessionId, int limit);
    }

    public class InMemoryTranscriptStore : ITranscriptStore
    {
        private readonly ConcurrentDictionary<string, List<TranscriptMessage>> _sessions = new();

        public Task AddMessageAsync(string sessionId, string role, string text)
        {
            var list = _sessions.GetOrAdd(sessionId, _ => new List<TranscriptMessage>());
            list.Add(new TranscriptMessage { Role = role, Text = text });
            return Task.CompletedTask;
        }

        public Task<List<TranscriptMessage>> GetRecentMessagesAsync(string sessionId, int limit)
        {
            if (_sessions.TryGetValue(sessionId, out var list))
            {
                return Task.FromResult(list.TakeLast(limit).ToList());
            }
            return Task.FromResult(new List<TranscriptMessage>());
        }
    }
}
