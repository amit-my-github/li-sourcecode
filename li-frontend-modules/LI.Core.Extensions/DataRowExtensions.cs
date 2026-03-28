using System.Data;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Data row extensions class
    /// </summary>
    public static class DataRowExtensions
    {
        #region Methods

        /// <summary>
        /// To the table.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns Data table
        /// </returns>
        public static DataTable ToTable(this DataRow value)
        {
            if (value != null)
            {
                var table = value.Table.Clone();
                table.ImportRow(value);
                return table;
            }
            return null;
        }

        #endregion
    }
}
