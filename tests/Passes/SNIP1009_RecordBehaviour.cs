using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Passes.SNIP1009_RecordBehaviour;

// .NET calls the method on the record itself.
public sealed record Parcel(decimal Weight) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context) =>
        Weight > 0 ? [] : [new ValidationResult("The weight has to be above zero.")];
}

// An interface from a package declares the method.
public sealed record Seal(bool IsWhole) : Facts.IFact
{
    bool Facts.IFact.Holds() => IsWhole;
}
