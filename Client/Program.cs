using Microsoft.Extensions.Logging;
using Temporalio.Client;
using Temporalio.Extensions.OpenTelemetry;
using System.Diagnostics;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddFilter("Microsoft", LogLevel.Warning)
        .AddFilter("System", LogLevel.Warning)
        .AddFilter("Temporalio", LogLevel.Information)
        .AddConsole()
    .AddOpenTelemetry(options =>
    {
        options.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("HelloClient"));
        options.AddOtlpExporter(opt =>
        {
            opt.Protocol = OtlpExportProtocol.Grpc;
            opt.Endpoint = new Uri("http://localhost:4317");
        });
    });
});

var logger = loggerFactory.CreateLogger<Program>();

var client = await TemporalClient.ConnectAsync(new("localhost:7233"){
    Interceptors = new[] { new TracingInterceptor() }
});

logger.LogInformation($"Connected to Temporal server {client.Options}");

var MyActivitySource = new ActivitySource("MyCompany.MyProduct.MyLibrary");

using var tracerProvider = Sdk.CreateTracerProviderBuilder()
	.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("HelloClient"))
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

var question = args.Length == 2 ? args[0] : "What should I eat for dinner?"; 
var name = args.Length == 2 ? args[1] : "Mr Thompson"; 

logger.LogInformation($"Starting workflow with question '{question}' for user '{name}'");

var result = await client.ExecuteWorkflowAsync(
    (Workflow.HelloWorkflow workflow) => workflow.RunAsync(question, name),
    new(id: $"hello-workflow-id-{Guid.NewGuid()}", taskQueue: "hello-task-queue")
);

logger.LogInformation($"Workflow completed with result:\n{result}");
