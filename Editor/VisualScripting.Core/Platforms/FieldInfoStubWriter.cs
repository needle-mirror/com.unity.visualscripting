using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Unity.VisualScripting
{
    [AotStubWriter(typeof(FieldInfo))]
    public class FieldInfoStubWriter : AccessorInfoStubWriter<FieldInfo>
    {
        public FieldInfoStubWriter(FieldInfo fieldInfo) : base(fieldInfo) { }

        protected override IOptimizedAccessor GetOptimizedAccessor(FieldInfo fieldInfo)
        {
            return fieldInfo.Prewarm();
        }

        /// <summary>
        /// Returns the C# statements of the stub method body, one statement per element.
        /// </summary>
        /// <returns>The C# statements of the stub method body.</returns>
        public override IEnumerable<string> GetStubStatementsCode()
        {
            if (stub.IsPublic && stub.IsLiteral && !stub.IsInitOnly && stub.DeclaringType != null)
            {
                if (manipulator.isPubliclyGettable)
                {
                    string targetType = GeneratedCSharp.TypeName(manipulator.targetType);
                    string accessorType = GeneratedCSharp.TypeName(manipulator.type);
                    yield return $"{accessorType} accessor = {targetType}.{GeneratedCSharp.Identifier(manipulator.name)};";
                }

                const string variableName = "optimized";

                string optimizedAccessorType = GeneratedCSharp.TypeName(GetOptimizedAccessor(stub).GetType());
                string getField = $"typeof({GeneratedCSharp.TypeName(stub.DeclaringType)}).{nameof(Type.GetField)}" +
                    $"({GeneratedCSharp.Literal(stub.Name)}, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)";
                yield return $"{optimizedAccessorType} {variableName} = new {optimizedAccessorType}({getField});";

                if (manipulator.isGettable)
                    yield return $"{variableName}.{nameof(IOptimizedAccessor.GetValue)}(null);";

                yield break;
            }

            foreach (string statement in base.GetStubStatementsCode())
                yield return statement;
        }

        // RuntimeAccessModifiersILPP makes NetworkManager.__rpc_func_table and NetworkManager.__rpc_name_table public
        // which causes a problem when AotStubs are generated as it leads to a compilation error. There is no way to
        // identify that those fields have changed their accessors so we just deny those APIs.
        /// <summary>
        ///    Don't use this field. It is for Unity Visual Scripting internal usage only.
        /// </summary>
        public override bool skip =>
            stub.ReflectedType is { Name: "NetworkManager", Namespace: "Unity.Netcode" }
            && stub.Name is "__rpc_func_table" or "__rpc_name_table";
    }
}
