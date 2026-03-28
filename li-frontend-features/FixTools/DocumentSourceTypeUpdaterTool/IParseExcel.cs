using DocumentSourceTypeUpdaterTool.Model;
using System.Collections.Generic;

namespace DocumentSourceTypeUpdaterTool
{
    /// <summary>
    /// Interface for the parse excel.
    /// </summary>
    public interface IParseExcel
    {
        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        /// <returns>Returns the list of source data.</returns>
        ICollection<SourceData> Process();

        #endregion
    }
}
