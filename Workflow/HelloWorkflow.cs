namespace Workflow;

using Temporalio.Workflows;
using Temporalio.Common;
using System.Diagnostics;
using OpenTelemetry;
using OpenTelemetry.Trace;
using OpenTelemetry.Resources;
using OpenTelemetry.Exporter;

[Workflow]
public class HelloWorkflow
{
    [WorkflowRun]
    public async Task<string> RunAsync(string question, string name)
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
            new() { StartToCloseTimeout = TimeSpan.FromSeconds(60) }
        );

        var answer = await Workflow.ExecuteActivityAsync(
            (LLMActivity activity) => activity.GenerateTextAsync(question, name),
            new() { StartToCloseTimeout = TimeSpan.FromSeconds(60), RetryPolicy = retryPolicy }
        );

        return $"{greeting}\n\n{answer}";
    }
}
