namespace Passes.SNIP4006_EchoingMethod;

public interface IPosts { int Count(); }

// The .editorconfig lists the method.
public interface IModeration { IPosts Posts(IPosts posts); }
