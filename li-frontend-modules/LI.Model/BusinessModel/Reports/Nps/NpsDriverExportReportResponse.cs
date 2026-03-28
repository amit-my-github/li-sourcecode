using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Nps
{
    /// <summary>
    /// NPS driver export report response class
    /// </summary>
    public class NpsDriverExportReportResponse
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsReportResponse"/> class.
        /// </summary>
        public NpsDriverExportReportResponse()
        {
            NpsDriverExportData = new List<NpsDriverExportData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the NPS driver export data.
        /// </summary>
        /// <value>
        /// The NPS driver export data.
        /// </value>
        public ICollection<NpsDriverExportData> NpsDriverExportData { get; private set; }

        #endregion
    }
}
