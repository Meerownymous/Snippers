namespace Breaches.SNIP4006_EchoingMethod;

public interface IPosts { int Count(); }

public interface IModeration { IPosts Posts(IPosts posts); }
