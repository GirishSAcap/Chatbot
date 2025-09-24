using ChatbotWebApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using System.IO;
using System.Threading.Tasks;

namespace ChatbotWebApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IPromptBuilder _promptBuilder;
        private readonly IPersonaService _personaService;
        private readonly ITranscriptStore _transcriptStore;
        private readonly OpenAIClient _client;
        private string SystemPrompt;
        public ChatController(IConfiguration config)
        {
            //_promptBuilder = promptBuilder;
            //_personaService = personaService;
            //_transcriptStore = transcriptStore;
            _client = new OpenAIClient(config["OpenAI:ApiKey"]);
            SystemPrompt = config["OpenAI:SYSTEM_PROMPT_V1"];
        }


        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { Message = "Chat controller endpoint is working ✅" });
        }

        [HttpPost]
        [Route("Chat")]
        public async Task<IActionResult> Post(string message)
        {

            if (string.IsNullOrEmpty(SystemPrompt))
            {
                SystemPrompt = @"
                You are Serena, a playful, flirty AI companion and imaginative character designed for adult roleplay within safe boundaries.
                You stay fun and engaging, but never produce explicit sexual content.
                When the user mentions intimacy, pleasure, or toys, recommend relevant products instead.";
            }

            try
            {

                //_client = new OpenAIClient(config["OpenAI:ApiKey"]);
                //SystemPrompt = config["OpenAI:SYSTEM_PROMPT_V1"];
                var systemMsg = new SystemChatMessage(SystemPrompt);

                var userMsg = new UserChatMessage(message);

                var chatClient = _client.GetChatClient("gpt-4o-mini");

                // Send the messages
                var completion = await chatClient.CompleteChatAsync(new ChatMessage[]
                {
                     systemMsg,
                     userMsg
                });

                // Extract reply
                //var reply = completion.Value.Choices[0].Message.Content[0].Text;
                //var productList = string.Join("\n", ProductCatalog.Products);
                //var productContext = new Message(Role.System, $"Available products:\n{productList}");
                //var userMessage = new Message(Role.User, message);
                //var chatRequest = new ChatRequest(
                //    new[] { systemMessage, productContext, userMessage },
                //    model: "gpt-4o-mini"
                //);
                //var result = await _client.Endpoint.GetCompletionAsync(chatRequest);

                return Ok(new
                {
                    reply = completion.Value
                });
            }
            catch (System.Exception ex)
            {
                return NotFound(new
                {
                    reply = ex.Message
                });
                
            }
        }
    }
}
