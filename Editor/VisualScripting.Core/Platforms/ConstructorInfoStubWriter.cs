using System.Collections.Generic;
using System.Reflection;

namespace Unity.VisualScripting
{
    [AotStubWriter(typeof(ConstructorInfo))]
    public class ConstructorInfoStubWriter : MethodBaseStubWriter<ConstructorInfo>
    {
        public ConstructorInfoStubWriter(ConstructorInfo constructorInfo) : base(constructorInfo) { }

        /// <summary>
        /// Returns the C# statements of the stub method body, one statement per element.
        /// </summary>
        /// <returns>The C# statements of the stub method body.</returns>
        public override IEnumerable<string> GetStubStatementsCode()
        {
            /*
             * Required output:
             * 1. Call the constructor with the correct number of args
             * (No optimization available for constructors)
            */

            List<string> arguments = new List<string>();

            foreach (ParameterInfo parameterInfo in stub.GetParameters())
            {
                string parameterType = GeneratedCSharp.TypeName(parameterInfo.UnderlyingParameterType());
                string argumentName = $"arg{arguments.Count}";

                yield return $"{parameterType} {argumentName} = default({parameterType});";

                if (parameterInfo.HasOutModifier())
                    arguments.Add("out " + argumentName);
                else if (parameterInfo.ParameterType.IsByRef)
                    arguments.Add("ref " + argumentName);
                else
                    arguments.Add(argumentName);
            }

            if (manipulator.isPubliclyInvocable)
                yield return $"new {GeneratedCSharp.TypeName(stub.DeclaringType)}({GeneratedCSharp.Arguments(arguments)});";
        }
    }
}
