using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Snippers.Tests.Types;

/// <summary>Compiled project Shop with entities and one use case.</summary>
public sealed class ShopReferenceScalar() : ScalarEnvelope<MetadataReference>(() =>
    CSharpCompilation.Create(
        "Shop",
        [
            CSharpSyntaxTree.ParseText(
                """
                namespace Shop.Entities
                {
                    public sealed class Order(int id) { public int Id => id; }
                    public sealed class Box<T> { }
                    public sealed class StoredAttribute : System.Attribute { }
                }
                namespace Shop.Entities.Values { public sealed class Address { } public enum Mood { Glad } }
                namespace Shop.EntitiesOfAll { public sealed class Total(int value) { public int Value => value; } }
                namespace Shop.UseCases
                {
                    public static class Ordering
                    {
                        public static Shop.Entities.Order Newest() => new(1);
                        public static Shop.Entities.Order[] All() => [];
                        public static bool Save(Shop.Entities.Order order) => order.Id > 0;
                        public static string Text() => "";
                    }
                }
                """
            )
        ],
        new PlatformReferences(),
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
    ).ToMetadataReference()
);
