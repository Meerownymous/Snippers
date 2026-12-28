namespace Breaches.SNIP4005_FunctionName;

public sealed class Billing(System.Func<int, string> convert)
{
    public string Invoice() => convert(1);
}
