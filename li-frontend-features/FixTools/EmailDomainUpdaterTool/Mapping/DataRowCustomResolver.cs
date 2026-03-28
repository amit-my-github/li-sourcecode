using AutoMapper;
using System;
using System.Data;
using System.Globalization;

namespace EmailDomainUpdaterTool.Mapping
{
    /// <summary>
    /// Data row custom resolver class
    /// </summary>
    public class DataRowCustomResolver : IValueResolver
    {
        #region Member variables

        /// <summary>
        /// The column name
        /// </summary>
        private string _columnName;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DataRowCustomResolver"/> class.
        /// </summary>
        public DataRowCustomResolver()
        {
            _columnName = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataRowCustomResolver"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        public DataRowCustomResolver(string name)
        {
            _columnName = name;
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
            if (source == null)
            {
                return null;
            }
            var dataRow = source.Context.SourceValue as DataRow;
            if (dataRow != null)
            {
                if (string.IsNullOrWhiteSpace(_columnName))
                {
                    _columnName = source.Context.MemberName;
                }
                if (dataRow.Table.Columns.Contains(_columnName) && dataRow[_columnName] != DBNull.Value)
                {
                    var nullableType = Nullable.GetUnderlyingType(source.Context.DestinationType);
                    return source.New(nullableType != null
                        ? Convert.ChangeType(dataRow[_columnName], nullableType, CultureInfo.InvariantCulture)
                        : Convert.ChangeType(dataRow[_columnName], source.Context.DestinationType,
                            CultureInfo.InvariantCulture));
                }
            }
            return source.New(null);
        }

        #endregion
    }
}
