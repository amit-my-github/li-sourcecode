using System.Data;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Data table extensions class
    /// </summary>
    public static class DataTableExtensions
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified table has row.
        /// </summary>
        /// <param name="table">The table.</param>
        /// <returns>Returns true if table has row; otherwise false.</returns>
        public static bool HasRow(this DataTable table)
        {
            return table != null && table.Rows.Count > 0;
        }

        #endregion
    }
}
