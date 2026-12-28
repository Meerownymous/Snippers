using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>How many calls and constructions the chain that ends here takes, one after the other.</summary>
public sealed class Steps(ExpressionSyntax end) : ScalarEnvelope<int>(() =>
    end switch
    {
        AwaitExpressionSyntax wait => new Steps(wait.Expression)
            .Value(),
        ParenthesizedExpressionSyntax group => new Steps(group.Expression)
            .Value(),
        PostfixUnaryExpressionSyntax postfix => new Steps(postfix.Operand)
            .Value(),
        BaseObjectCreationExpressionSyntax => 1,
        InvocationExpressionSyntax call when new IsNameOf(call)
            .Holds() => 0,
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax or MemberBindingExpressionSyntax } call =>
            new Steps(call.Expression)
                .Value() + 1,
        InvocationExpressionSyntax => 1,
        _ => new IsLink(end)
            .Holds()
                ? new Steps(
                    new Receiver(end)
                        .Value()
                ).Value()
                : 0
    }
);
