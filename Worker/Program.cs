using Microsoft.Extensions.Logging;
using Temporalio.Client;
using Temporalio.Worker;
using Temporalio.Extensions.OpenTelemetry;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;


var client = await TemporalClient.ConnectAsync(new("localhost:7233") {
    Interceptors = new[] { new TracingInterceptor() }
});

using var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddFilter("Microsoft", LogLevel.Warning)
        .AddFilter("System", LogLevel.Warning)
        .AddFilter("Temporalio", LogLevel.Information)
        .AddConsole()
	.AddOpenTelemetry(options =>
    {
        options.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("HelloWorker"));
        options.AddOtlpExporter(opt =>
        {
            opt.Protocol = OtlpExportProtocol.Grpc;
            opt.Endpoint = new Uri("http://localhost:4317");
        });
    });
});

using var meterProvider = Sdk.CreateMeterProviderBuilder()
    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("HelloWorker"))
    .AddMeter("MyCompany.MyProduct.MyLibrary")
    .AddOtlpExporter(options =>
    {
        options.Endpoint = new Uri("http://localhost:4317"); // gRPC OTLP endpoint
        options.Protocol = OtlpExportProtocol.Grpc;
    })
    .Build();

var logger = loggerFactory.CreateLogger<Program>();

using var tokenSource = new CancellationTokenSource();


using var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("HelloWorker"))
    .AddHttpClientInstrumentation()
        .AddSource(
            "MyCompany.MyProduct.MyLibrary",
            TracingInterceptor.ClientSource.Name,
            TracingInterceptor.WorkflowsSource.Name,
            TracingInterceptor.ActivitiesSource.Name
            )
        .AddOtlpExporter(opt =>
            {
            opt.Protocol = OtlpExportProtocol.Grpc;
            opt.Endpoint = new Uri("http://localhost:4317");
            })
    .AddConsoleExporter()
    .Build();


var activities = new Workflow.HelloActivity();
var llmActivities = new Workflow.LLMActivity();

using var worker = new TemporalWorker(
    client,
    new TemporalWorkerOptions("hello-task-queue")
        .AddWorkflow<Workflow.HelloWorkflow>()
        .AddActivity(activities.SayHelloAsync)
        .AddActivity(llmActivities.GenerateTextAsync)
);

logger.LogInformation("Starting worker...");

Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true; 
    tokenSource.Cancel();
};

try 
{
    await worker.ExecuteAsync(tokenSource.Token);
} catch (OperationCanceledException) 
{
    logger.LogInformation("Worker stopped.");
}
