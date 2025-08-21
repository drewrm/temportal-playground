using Temporalio.Client;

var client = await TemporalClient.ConnectAsync(new("localhost:7233"));

var name = args.Length == 1 ? args[0] : "World"; 

var result = await client.ExecuteWorkflowAsync(
    (Workflow.HelloWorkflow workflow) => workflow.RunAsync(name),
    new(id: $"hello-workflow-id-{Guid.NewGuid()}", taskQueue: "hello-task-queue")
);

Console.WriteLine($"{result}");
