namespace Workflow;

using Temporalio.Activities;

public class HelloActivity
{

    [Activity]
    public string SayHelloAsync(string name)
    {
	return $"Hello, {name}!";
    }
}
