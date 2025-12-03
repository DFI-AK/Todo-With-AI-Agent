using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;
using Todo.Infrastructure.Plugins;
using Todo.Libraries.Common;
using Todo.Libraries.Models;

namespace Todo.Infrastructure.Services
{
    internal sealed class KernelAgentProvider : IKernelAgentProvider
    {
        public bool IsCompleted { get; } = false;

        public ChatCompletionAgent Agent { get; } = new();

        public Kernel KernelBuilder { get; } = new();

        public KernelAgentProvider(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            IsCompleted = false;

            var foundarySection = configuration.GetSection("Foundary");

            string modelId = foundarySection["ModelId"] ?? throw new InvalidOperationException("Failed to get the model name from appsettings.");
            var url = foundarySection["Url"] ?? throw new InvalidOperationException("Foundary URL is null or empty");
            var apiKey = foundarySection["API_Key"] ?? throw new InvalidOperationException("Foundary API key is null or empty");

            var kernel = Kernel.CreateBuilder().AddAzureOpenAIChatCompletion(deploymentName: modelId, endpoint: url, apiKey: apiKey);

            KernelBuilder = kernel.Build();

            KernelBuilder.Plugins.AddFromType<TodoListPlugin>(serviceProvider: serviceProvider);
            KernelBuilder.Plugins.AddFromType<TodoItemPlugin>(serviceProvider: serviceProvider);

            ChatResponseFormat format = ChatResponseFormat.ForJsonSchema(AIJsonUtilities.CreateJsonSchema(typeof(AiResponse)));

            Agent = new()
            {
                Name = "TodoManagerAgent",
                Instructions = """
                Always return a JSON object that strictly matches the AiResponse schema.
                Never return text outside JSON.
                Populate the Sender, SuggestedOperations, TextResponse and Todos fields using plugin outputs.
                """,
                Kernel = KernelBuilder,
                Arguments = new(new AzureOpenAIPromptExecutionSettings()
                {
                    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
                    ResponseFormat = format
                }),
            };
        }
    }
}
