using System.Data;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Data set extensions class
    /// </summary>
    public static class DataSetExtensions
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified data has data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>Returns true if the specified dataset has data; otherwise false.</returns>
        public static bool HasData(this DataSet data)
        {
            return data.HasData(0);
        }

        /// <summary>
        /// Determines whether the specified data has data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="index">The index.</param>
        /// <returns>Returns true if the specified dataset has data; otherwise false.</returns>
        public static bool HasData(this DataSet data, int index)
        {
            return data != null && data.Tables.Count > 0 && data.Tables.Count > index && data.Tables[index].HasRow();
        }

        /// <summary>
        /// Determines whether the specified data has data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="name">The name.</param>
        /// <returns>Returns true if the specified dataset has data; otherwise false.</returns>
        public static bool HasData(this DataSet data, string name)
        {
            return data != null && data.Tables.Count > 0 && data.Tables.Contains(name) && data.Tables[name].HasRow();
        }

        #endregion
    }
}
