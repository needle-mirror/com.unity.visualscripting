using System;
using System.Collections.Generic;
#if !NET5_0_OR_GREATER
using System.CodeDom;
#endif

namespace Unity.VisualScripting
{
    public abstract class AotStubWriter
    {
        protected AotStubWriter(object stub)
        {
            this.stub = stub;
        }

        public object stub { get; }

        public virtual bool skip => false;
        public abstract string stubMethodComment { get; }
        public abstract string stubMethodName { get; }

        /// <summary>
        /// Returns the C# statements of the stub method body, one statement per element.
        /// </summary>
        /// <returns>The C# statements of the stub method body.</returns>
        public virtual IEnumerable<string> GetStubStatementsCode()
        {
            throw new NotImplementedException($"{GetType()} must override {nameof(GetStubStatementsCode)}.");
        }

        // A legacy GetStubStatements override wins over built-in GetStubStatementsCode overrides in base classes.
        internal IEnumerable<string> GetStubStatementsForBuild()
        {
#if !NET5_0_OR_GREATER
            if (OverridesCodeDomStubStatements())
            {
#pragma warning disable 618
                return GeneratedCSharp.FromCodeDom(GetStubStatements());
#pragma warning restore 618
            }
#endif
            return GetStubStatementsCode();
        }

#if !NET5_0_OR_GREATER
        [Obsolete("Override GetStubStatementsCode instead. CodeDom is not available when editor assemblies target .NET.")]
        public virtual IEnumerable<CodeStatement> GetStubStatements()
        {
            foreach (string statement in GetStubStatementsCode())
                yield return new CodeSnippetStatement(statement);
        }

        bool OverridesCodeDomStubStatements()
        {
            return GetType().GetMethod(nameof(GetStubStatements), Type.EmptyTypes).DeclaringType != typeof(AotStubWriter);
        }

#endif
    }
}
