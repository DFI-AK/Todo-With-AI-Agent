using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Newtonsoft.Json;
using Todo.Libraries.Common;
using Todo.Libraries.Models;

namespace Todo.API.Endpoints
{
    public static class Electron
    {
        public static WebApplication MapElectronEndpoints(this WebApplication app)
        {
            app.MapGet(nameof(Ask).ToLower(), Ask)
                .WithSummary("Ask Electron")
                .WithDescription("Perform CRUD operation with this AI Agent to create the Todo list only.");

            return app;
        }

        static async ValueTask<Results<Ok<AiResponse>, BadRequest>> Ask(IKernelAgentProvider provider, string userPrompt)
        {
            string response = string.Empty;

            List<ChatMessageContent> messages = [
                new(AuthorRole.User,userPrompt)];

            provider.Agent.InvokeAsync(messages);

            await foreach (ChatMessageContent aiResponse in provider.Agent.InvokeAsync(messages))
            {
                response += aiResponse.Content;
            }
            var stringContent = JsonConvert.DeserializeObject<AiResponse>(response);
            messages.Add(new(AuthorRole.Assistant, response));

            stringContent?.Sender = $"{AuthorRole.Assistant}";

            return !string.IsNullOrEmpty(response) ? TypedResults.Ok(stringContent) : TypedResults.BadRequest();
        }
    }
}
