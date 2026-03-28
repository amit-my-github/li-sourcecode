using AutoMapper;
using System;
using System.Xml.Linq;
using System.Globalization;

namespace LI.BusinessLayer.Mapping
{
    /// <summary>
    /// X element custom resolver class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class XElementCustomResolver<T> : ValueResolver<XElement, T>
    {
        #region Methods

        /// <summary>
        /// Resolves the core.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns converted data type of xml element
        /// </returns>
        protected override T ResolveCore(XElement source)
        {
            if (source == null || string.IsNullOrWhiteSpace(source.Value))
                return default(T);

            var theType = typeof(T);
            if (theType.IsGenericType && theType.GetGenericTypeDefinition() == typeof (Nullable<>))
            {
                var underlyingType = Nullable.GetUnderlyingType(theType);
                if (underlyingType != null)
                {
                    return (T)Convert.ChangeType(source.Value, underlyingType, CultureInfo.InvariantCulture);
                }
            }
            return (T)Convert.ChangeType(source.Value, typeof(T), CultureInfo.InvariantCulture);
        }

        #endregion
    }
}
