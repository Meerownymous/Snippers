namespace Passes.SNIP1003_InterfaceRequired;

// The base class from the package already implements the interface.
public sealed class Signed() : Facts.FactEnvelope(() => true);

// An xunit test class doesn't need an interface.
public sealed class SignedTests
{
    [Xunit.Fact]
    public void Signed_Holds() => Xunit.Assert.True(new Signed().Holds());
}

// A using statement ends the period that this class stands for.
public sealed class Lease : System.IDisposable
{
    public void Dispose() { }
}

// .NET knows the class by its abstract base class.
public sealed class Renamer : System.Linq.Expressions.ExpressionVisitor;

public sealed class CentsConverter : System.Text.Json.Serialization.JsonConverter<int>
{
    public override int Read(ref System.Text.Json.Utf8JsonReader reader, System.Type type, System.Text.Json.JsonSerializerOptions options) =>
        reader.GetInt32();

    public override void Write(System.Text.Json.Utf8JsonWriter writer, int value, System.Text.Json.JsonSerializerOptions options) =>
        writer.WriteNumberValue(value);
}
