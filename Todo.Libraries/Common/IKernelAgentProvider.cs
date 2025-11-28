using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;

namespace Todo.Libraries.Common
{
    public interface IKernelAgentProvider
    {
        public bool IsCompleted { get; }
        public ChatCompletionAgent Agent { get; }
        public Kernel KernelBuilder { get; }
    }
}
