namespace Workflow;

using System.Net.Http.Json;
using Temporalio.Activities;

class IpInfo
{
    public string? ip { get; set; }
}

public class HelloActivity
{

    private static readonly HttpClient client = new HttpClient();

    [Activity]
    public async Task<string> SayHelloAsync(string name)
    {

        var response = await client.GetFromJsonAsync<IpInfo>("https://api6.ipify.org?format=json");
        return $"Hello, {name} from IPv6 {response?.ip}!";
    }
}
