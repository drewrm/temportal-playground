using Temporalio.Client;
using Temporalio.Worker;


var client = await TemporalClient.ConnectAsync(new("localhost:7233"));

using var tokenSource = new CancellationTokenSource();

Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true; // Prevent the process from terminating.
    tokenSource.Cancel();
};

var activities = new Workflow.HelloActivity();
var llmActivities = new Workflow.LLMActivity();

using var worker = new TemporalWorker(
    client,
    new TemporalWorkerOptions("hello-task-queue")
	.AddWorkflow<Workflow.HelloWorkflow>()
	.AddActivity(activities.SayHelloAsync)
	.AddActivity(llmActivities.GenerateTextAsync)
);

Console.WriteLine("Starting worker...");
try 
{
    await worker.ExecuteAsync(tokenSource.Token);
} catch (OperationCanceledException) 
{
    Console.WriteLine("Worker stopped.");
}
