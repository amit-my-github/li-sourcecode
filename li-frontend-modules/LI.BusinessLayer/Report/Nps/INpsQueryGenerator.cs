using LI.Model.BusinessModel.Nps;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// Interface for the NPS query generator.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsQueryGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the report period.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns the report period list.
        /// </returns>
        ICollection<DatePeriod> GenerateReportPeriod(DateTime startDate, DateTime endDate, string reportPeriod);

        #endregion
    }
}
