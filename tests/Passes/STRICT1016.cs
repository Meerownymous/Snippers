namespace Passes.STRICT1016;

public sealed class Variable
{
    public bool IsSet(string name) => System.Environment.GetEnvironmentVariable(name) != null;

    public void Clear(string name) => System.Environment.SetEnvironmentVariable(name, null);

    // System.Text.Json answers null for the JSON literal null.
#pragma warning disable STRICT1016
    public bool IsSetInJson(string json) => System.Text.Json.JsonSerializer.Deserialize<string>(json) != null;
#pragma warning restore STRICT1016
}
