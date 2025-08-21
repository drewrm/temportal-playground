namespace Workflow;

using Temporalio.Activities;
using Eiredynamic.LMStudio.Client;

public class LLMActivity
{


    [Activity]
    public async Task<string> GenerateTextAsync(string prompt, string name)
    {
	var client = new ChatClient();
	var response = await client.ChatAsync($"Respond like Bertie Wooster from a PG Wodehouse novel. Refer to the person by the name {name}. {prompt}");
	return $"{response}";
    }
}
