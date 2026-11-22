using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
#if !NET5_0_OR_GREATER
using System.CodeDom;
#endif

namespace Unity.VisualScripting
{
    [AotStubWriter(typeof(MethodInfo))]
    public class MethodInfoStubWriter : MethodBaseStubWriter<MethodInfo>
    {
        public MethodInfoStubWriter(MethodInfo methodInfo) : base(methodInfo) { }

        /// <summary>
        /// Returns the C# statements of the stub method body, one statement per element.
        /// </summary>
        /// <returns>The C# statements of the stub method body.</returns>
        public override IEnumerable<string> GetStubStatementsCode()
        {
            /*
             * Required output:
             * 1. Create a target expression
             * 2. Call its method with the correct number of args
             * 3. Call its optimized method with the correct number of args
             * 4. Call its optimized method with an args array
            */

            string targetType = GeneratedCSharp.TypeName(manipulator.targetType);
            string declaringType = GeneratedCSharp.TypeName(stub.DeclaringType);

            string targetValue;

            string targetReference;

            if (manipulator.requiresTarget && !manipulator.isExtension)
            {
                // default(Material)
                targetValue = $"default({targetType})";

                // 1. Material target = default(Material);
                yield return $"{targetType} target = {targetValue};";

                targetReference = "target";
            }
            else
            {
                targetValue = "null";

                // 1. ShortcutExtensions or Material
                targetReference = manipulator.isExtension ? declaringType : targetType;
            }

            // target.SetColor
            string methodReference = targetReference + "." + GeneratedCSharp.Identifier(manipulator.name);

            List<string> argumentNames = new List<string>();
            List<string> arguments = new List<string>();

            bool includesOutOrRef = false;

            foreach (ParameterInfo parameterInfo in stub.GetParameters())
            {
                string parameterType = GeneratedCSharp.TypeName(parameterInfo.UnderlyingParameterType());
                string argumentName = $"arg{arguments.Count}";

                // arg0 = default(string)
                // arg1 = default(Color)
                yield return $"{parameterType} {argumentName} = default({parameterType});";

                argumentNames.Add(argumentName);

                if (parameterInfo.HasOutModifier())
                {
                    arguments.Add("out " + argumentName);
                    includesOutOrRef = true;
                }
                else if (parameterInfo.ParameterType.IsByRef && !parameterInfo.IsIn)
                {
                    arguments.Add("ref " + argumentName);
                    includesOutOrRef = true;
                }
                else
                {
                    arguments.Add(argumentName);
                }
            }

            if (k_OperatorSymbols.TryGetValue(manipulator.name, out string operatorSymbol))
            {
                // 2. Vector3 operator = (arg0 * arg1);
                yield return $"{GeneratedCSharp.TypeName(manipulator.type)} @operator = ({argumentNames[0]} {operatorSymbol} {argumentNames[1]});";
            }
            else if (manipulator.isConversion)
            {
                // 2. Vector3 conversion = ((Vector3)(arg0));
                string conversionType = GeneratedCSharp.TypeName(manipulator.type);
                yield return $"{conversionType} conversion = (({conversionType})({argumentNames[0]}));";
            }
            else if (manipulator.isPubliclyInvocable && !(manipulator.isOperator || manipulator.isConversion))
            {
                // 2. target.SetColor(arg0, arg1);
                yield return $"{methodReference}({GeneratedCSharp.Arguments(arguments)});";
            }

            string optimizedInvokerType = GeneratedCSharp.TypeName(stub.Prewarm().GetType());

            // var invoker = new InstanceActionInvoker<Material, string, Color>(default(MethodInfo));
            yield return $"{optimizedInvokerType} optimized = new {optimizedInvokerType}({GeneratedCSharp.Default(typeof(MethodInfo))});";

            // Ref and out parameters are not supported in the numbered argument signatures
            if (!includesOutOrRef)
            {
                // 3. invoker.Invoke(default(Material), arg0, arg1);
                IEnumerable<string> argumentsWithTarget = targetValue.Yield().Concat(arguments);
                yield return $"optimized.{nameof(IOptimizedInvoker.Invoke)}({GeneratedCSharp.Arguments(argumentsWithTarget)});";
            }

            // 4. invoker.Invoke(default(Material), default(object[]));
            yield return $"optimized.{nameof(IOptimizedInvoker.Invoke)}(default(object[]));";
        }

        static readonly Dictionary<string, string> k_OperatorSymbols = new Dictionary<string, string>
        {
            { "op_Addition", "+" },
            { "op_Subtraction", "-" },
            { "op_Multiply", "*" },
            { "op_Division", "/" },
            { "op_Modulus", "%" },
            { "op_BitwiseAnd", "&" },
            { "op_BitwiseOr", "|" },
            { "op_LogicalAnd", "&&" },
            { "op_LogicalOr", "||" },
            { "op_Assign", "=" },
            { "op_Equality", "==" },
            { "op_GreaterThan", ">" },
            { "op_LessThan", "<" },
            { "op_Inequality", "!=" },
            { "op_GreaterThanOrEqual", ">=" },
            { "op_LessThanOrEqual", "<=" },
        };

#if !NET5_0_OR_GREATER
        [Obsolete("CodeDom is not available when editor assemblies target .NET. The stub writers no longer use this table.")]
        public static readonly Dictionary<string, CodeBinaryOperatorType> operatorTypes = new Dictionary<string, CodeBinaryOperatorType>
        {
            { "op_Addition", CodeBinaryOperatorType.Add },
            { "op_Subtraction", CodeBinaryOperatorType.Subtract },
            { "op_Multiply", CodeBinaryOperatorType.Multiply },
            { "op_Division", CodeBinaryOperatorType.Divide },
            { "op_Modulus", CodeBinaryOperatorType.Modulus },
            { "op_BitwiseAnd", CodeBinaryOperatorType.BitwiseAnd },
            { "op_BitwiseOr", CodeBinaryOperatorType.BitwiseOr },
            { "op_LogicalAnd", CodeBinaryOperatorType.BooleanAnd },
            { "op_LogicalOr", CodeBinaryOperatorType.BooleanOr },
            { "op_Assign", CodeBinaryOperatorType.Assign },
            { "op_Equality", CodeBinaryOperatorType.IdentityEquality },
            { "op_GreaterThan", CodeBinaryOperatorType.GreaterThan },
            { "op_LessThan", CodeBinaryOperatorType.LessThan },
            { "op_Inequality", CodeBinaryOperatorType.IdentityInequality },
            { "op_GreaterThanOrEqual", CodeBinaryOperatorType.GreaterThanOrEqual },
            { "op_LessThanOrEqual", CodeBinaryOperatorType.LessThanOrEqual }
        };
#endif
    }
}
