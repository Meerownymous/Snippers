namespace Passes.SNIP1016_NullLiteral;

public sealed class Variable
{
    public bool IsSet(string name) => System.Environment.GetEnvironmentVariable(name) != null;

    public void Clear(string name) => System.Environment.SetEnvironmentVariable(name, null);

    // System.Text.Json returns null for the JSON literal null.
#pragma warning disable SNIP1016_NullLiteral
    public bool IsSetInJson(string json) => System.Text.Json.JsonSerializer.Deserialize<string>(json) != null;
#pragma warning restore SNIP1016_NullLiteral
}
