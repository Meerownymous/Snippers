using System.Collections;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>Value that a pattern checks, or none if the code doesn't name one.</summary>
public sealed class MatchedValues(IOperation pattern) : IEnumerable<IOperation>
{
    public IEnumerator<IOperation> GetEnumerator() =>
        Values(pattern)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static IEnumerable<IOperation> Values(IOperation pattern) =>
        pattern switch
        {
            { Parent: IPropertySubpatternOperation property } => [property.Member],
            { Parent: IIsPatternOperation check } => [check.Value],
            { Parent: ISwitchExpressionArmOperation { Parent: ISwitchExpressionOperation choice } } => [choice.Value],
            { Parent: ICaseClauseOperation { Parent: ISwitchCaseOperation { Parent: ISwitchOperation choice } } } => [choice.Value],
            { Parent: (INegatedPatternOperation or IBinaryPatternOperation) and { } combined } => Values(combined),
            _ => []
        };
}
