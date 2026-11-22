using System.Collections.Generic;
using System.Reflection;

namespace Unity.VisualScripting
{
    public abstract class AccessorInfoStubWriter<TAccessor> : MemberInfoStubWriter<TAccessor> where TAccessor : MemberInfo
    {
        protected AccessorInfoStubWriter(TAccessor accessorInfo) : base(accessorInfo) { }

        protected abstract IOptimizedAccessor GetOptimizedAccessor(TAccessor accessorInfo);

        /// <summary>
        /// Returns the C# statements of the stub method body, one statement per element.
        /// </summary>
        /// <returns>The C# statements of the stub method body.</returns>
        public override IEnumerable<string> GetStubStatementsCode()
        {
            /*
             * Required output:
             * 1. Create a target variable
             * 2. Call its getter to prevent stripping
             * 3. Call its setter to prevent stripping
             * 4. Create its optimized accessor to explicitly compile generic type
             * 5. Call its optimized getter to explicitly compile generic method
             * 6. Call its optimized setter to explicitly compile generic method
            */

            string targetType = GeneratedCSharp.TypeName(manipulator.targetType);
            string accessorType = GeneratedCSharp.TypeName(manipulator.type);

            string property;

            if (manipulator.requiresTarget)
            {
                // 1. Material target = default(Material);
                yield return $"{targetType} target = default({targetType});";

                property = "target";
            }
            else
            {
                property = targetType;
            }

            // target.color
            string propertyReference = property + "." + GeneratedCSharp.Identifier(manipulator.name);

            if (manipulator.isPubliclyGettable)
            {
                // 2. Color accessor = target.color;
                yield return $"{accessorType} accessor = {propertyReference};";
            }

            if (manipulator.isPubliclySettable)
            {
                // 3. target.color = default(Color);
                yield return $"{propertyReference} = default({accessorType});";
            }

            string optimizedAccessorType = GeneratedCSharp.TypeName(GetOptimizedAccessor(stub).GetType());

            // 4. var accessor = new PropertyAccessor<Material, Color>(default(PropertyInfo));
            yield return $"{optimizedAccessorType} optimized = new {optimizedAccessorType}({GeneratedCSharp.Default(typeof(TAccessor))});";

            // default(Material), or null for static types
            string target = manipulator.requiresTarget ? $"default({targetType})" : "null";

            if (manipulator.isGettable)
            {
                // 5. accessor.GetValue(default(Material));
                yield return $"optimized.{nameof(IOptimizedAccessor.GetValue)}({target});";
            }

            if (manipulator.isSettable)
            {
                // 6. accessor.SetValue(default(Material), default(Color));
                yield return $"optimized.{nameof(IOptimizedAccessor.SetValue)}({target}, default({accessorType}));";
            }
        }
    }
}
