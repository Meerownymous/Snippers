using System.Collections;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>The value that a pattern looks at, none where the code names none.</summary>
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
            // A pattern may stand in an or, an and or a not.
            { Parent: (INegatedPatternOperation or IBinaryPatternOperation) and { } combined } => Values(combined),
            _ => []
        };
}
