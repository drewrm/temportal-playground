namespace Workflow;

using Temporalio.Workflows;
using Temporalio.Common;

[Workflow]
public class HelloWorkflow
{
    [WorkflowRun]
    public async Task<string> RunAsync(string name)
    {

	var retryPolicy = new RetryPolicy
	{
	    InitialInterval = TimeSpan.FromSeconds(10),
	    BackoffCoefficient = 2.0f,
	    MaximumAttempts = 3,
	    MaximumInterval = TimeSpan.FromSeconds(30),
	    NonRetryableErrorTypes = new[] { "ActivityFailure" }
	};

	var greeting = await Workflow.ExecuteActivityAsync(
	    (HelloActivity activity) => activity.SayHelloAsync(name),
	    new() { StartToCloseTimeout = TimeSpan.FromSeconds(30) }
	);

	var answer = await Workflow.ExecuteActivityAsync(
	    (LLMActivity activity) => activity.GenerateTextAsync("What is the meaning of life?", name),
	    new() { StartToCloseTimeout = TimeSpan.FromSeconds(30), RetryPolicy = retryPolicy }
	);

	return $"{greeting}\n\n{answer}";
    }
}
