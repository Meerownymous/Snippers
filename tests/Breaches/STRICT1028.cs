namespace Breaches.STRICT1028;

public abstract record Drink(string Name);

public sealed record Coffee(string Name, int Shots) : Drink(Name);
