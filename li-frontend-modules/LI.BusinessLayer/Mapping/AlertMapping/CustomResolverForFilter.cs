using AutoMapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Xml;

namespace LI.BusinessLayer.Mapping.AlertMapping
{

    /// <summary>
    /// Custom resolver for filter class
    /// </summary>
    public class CustomResolverForFilter : IValueResolver
    {
        #region Member variables

        /// <summary>
        /// The column name
        /// </summary>
        private readonly string _columnName;

        /// <summary>
        /// The filter type
        /// </summary>
        private readonly string _filterType;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomResolverForFilter" /> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="filterType">Type of the filter.</param>
        public CustomResolverForFilter(string name, string filterType)
        {
            _columnName = name;
            _filterType = filterType;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Implementors use source resolution result to provide a destination resolution result.
        /// Use the <see cref="T:AutoMapper.ValueResolver`2" /> class for a type-safe version.
        /// </summary>
        /// <param name="source">Source resolution result</param>
        /// <returns>
        /// Result, typically build from the source resolution result
        /// </returns>
        public ResolutionResult Resolve(ResolutionResult source)
        {
            if (source == null) return null;
            var dataRow = source.Context.SourceValue as DataRow;
            if (dataRow != null && dataRow.Table.Columns.Contains(_columnName) && dataRow[_columnName] != DBNull.Value)
            {
                return source.New(GetList(dataRow[_columnName].ToString()));
            }
            return source.New(null);
        }

        /// <summary>
        /// Gets the list.
        /// </summary>
        /// <param name="xmlValue">The XML value.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private List<string> GetList(string xmlValue)
        {
            var list = new List<string>();
            if (!string.IsNullOrWhiteSpace(xmlValue))
            {
                using (var dsXml = new DataSet { Locale = CultureInfo.InvariantCulture })
                {
                    var xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(xmlValue.Trim());
                    using (var xmlReader = new XmlNodeReader(xmlDoc))
                    {
                        dsXml.ReadXml(xmlReader);
                    }
                    if (dsXml.Tables.Count > 0 && dsXml.Tables[0].Columns.Contains(_filterType) && dsXml.Tables[0].Rows.Count > 0)
                    {
                        list.AddRange(dsXml.Tables[0].Rows.Cast<DataRow>().Where(dr => !string.IsNullOrWhiteSpace(dr[_filterType].ToString())).Select(dr => dr[_filterType].ToString()));
                    }
                }
            }
            return list;
        }

        #endregion
    }
}
