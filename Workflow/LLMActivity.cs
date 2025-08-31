namespace Workflow;

using Temporalio.Activities;
using LangChain.Chains;
using LangChain.Chains.HelperChains;
using LangChain.Memory;
using LangChain.Prompts;
using LangChain.Providers;
using LangChain.Providers.OpenAI;
using LangChain.Providers.OpenAI.Predefined;
using LangChain.Schema;

using tryAGI.OpenAI;
using static LangChain.Chains.Chain;

public class LLMActivity
{

    private readonly OpenAiProvider provider;
    private readonly OpenAiChatModel chatProvider;
    private readonly PromptTemplate prompt;

    public LLMActivity()
    {
        provider = OpenAiProvider.ToLmStudioProvider(new Uri("http://localhost:1234/v1"));
        chatProvider = new OpenAiChatModel(provider,"gpt-oss-20b");
        prompt = PromptTemplate.FromTemplate( "Do not make any controversial statements in your answers. Finish with a joke. {input}");
    }

    [Activity]
    public async Task<string> GenerateTextAsync(string question, string name)
    {
        var chain = new LLMChain(chatProvider, "input", "response");
        chain.UseCache(true);
        var chainValues = new ChainValues("input", $"Address the user by the name: {name}. {question}");
        var response = await chain.CallAsync(chainValues);
        return response.Value.TryGetValue("response", out var ans) ? ans.ToString() ?? "" : "";
    }
}
