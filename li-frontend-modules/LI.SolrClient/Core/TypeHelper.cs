using System;
using System.ComponentModel;

namespace LI.SolrClient.Core
{
    /// <summary>
    /// Type helper class
    /// </summary>
    public static class TypeHelper
    {
        /// <summary>
        /// Gets the type of the underlying nullable.
        /// </summary>
        /// <param name="variableType">The type.</param>
        /// <returns>Returns type of the underlying nullable</returns>
        public static Type GetUnderlyingNullableType(Type variableType)
        {
            if (!IsNullableType(variableType))
                return variableType;
            var nc = new NullableConverter(variableType);
            return nc.UnderlyingType;
        }

        /// <summary>
        /// Determines whether the specified the type is nullable type.
        /// </summary>
        /// <param name="theType">The type.</param>
        /// <returns>Returns true is nullable type; otherwise false</returns>
        public static bool IsNullableType(Type theType)
        {
            return theType != null && theType.IsGenericType && theType.GetGenericTypeDefinition() == typeof(Nullable<>);
        }

        /// <summary>
        /// Determines whether the specified type is generic assignable.
        /// </summary>
        /// <param name="variableType">The type.</param>
        /// <param name="other">The other.</param>
        /// <returns>Returns true if generic assignable from the specified type</returns>
        public static bool IsGenericAssignableFrom(Type variableType, Type other)
        {
            if (variableType == null || other == null || other.GetGenericArguments().Length != variableType.GetGenericArguments().Length)
                return false;
            var genericT = variableType.MakeGenericType(other.GetGenericArguments());
            return genericT.IsAssignableFrom(other);
        }

        /// <summary>
        /// Determines whether the specified the type supports null .
        /// </summary>
        /// <param name="theType">The type.</param>
        /// <returns>Returns true if supported; otherwise false</returns>
        public static bool IsNullSupportedByType(Type theType)
        {
            return theType != null && (!theType.IsValueType || IsNullableType(theType));
        }
    }
}
