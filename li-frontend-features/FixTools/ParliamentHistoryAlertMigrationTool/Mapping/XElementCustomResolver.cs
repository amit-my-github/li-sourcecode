using AutoMapper;
using System;
using System.Globalization;
using System.Xml.Linq;

namespace ParliamentHistoryAlertMigrationTool.Mapping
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

            return (T)Convert.ChangeType(source.Value, typeof(T), CultureInfo.InvariantCulture);
        }

        #endregion
    }
}
