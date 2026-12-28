namespace Breaches.SNIP1028_Inheritance;

public abstract record Drink(string Name);

public sealed record Coffee(string Name, int Shots) : Drink(Name);
