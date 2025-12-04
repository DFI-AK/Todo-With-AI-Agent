using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Newtonsoft.Json;
using Todo.Libraries.Common;
using Todo.Libraries.Models;

namespace Todo.API.Endpoints
{
    public class Electron : EndpointGroupBase
    {
        public override void Map(RouteGroupBuilder app)
        {
            app.MapGet(nameof(Ask).ToLower(), Ask)
                .RequireAuthorization()
               .WithSummary("Ask Electron")
               .WithDescription("Perform CRUD operation with this AI Agent to create the Todo list only.");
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

            if (string.IsNullOrEmpty(response))
            {
                throw new ApplicationException("No response from AI");
            }

            var stringContent = JsonConvert.DeserializeObject<AiResponse>(response);
            messages.Add(new(AuthorRole.Assistant, response));

            stringContent?.Sender = $"{AuthorRole.Assistant}";

            return !string.IsNullOrEmpty(response) ? TypedResults.Ok(stringContent) : TypedResults.BadRequest();
        }
    }
}
