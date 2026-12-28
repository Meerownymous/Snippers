using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>A value ahead of the conversions that the compiler adds.</summary>
public sealed class Unconverted(IOperation value) : ScalarEnvelope<IOperation>(() => Origin(value))
{
    private static IOperation Origin(IOperation value) =>
        value is IConversionOperation { IsImplicit: true } conversion ? Origin(conversion.Operand) : value;
}
