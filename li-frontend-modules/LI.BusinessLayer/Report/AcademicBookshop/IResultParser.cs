using LI.Model.BusinessModel.Reports.AcademicBookshop;
using System.Data;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Interface for result parser class.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IResultParser : IBusinessBase
    {

        /// <summary>
        /// Parses the specified bookshop purchase metadata.
        /// </summary>
        /// <param name="dataSet">The data set.</param>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <returns>
        /// Returns bookshop report response.
        /// </returns>
        BookshopReportResponse Parse(DataSet dataSet, BookshopReportDataRequest bookshopReportDataRequest);

    }
}
