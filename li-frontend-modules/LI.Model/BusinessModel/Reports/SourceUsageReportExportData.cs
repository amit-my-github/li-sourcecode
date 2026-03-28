using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Source usage report export data class.
    /// </summary>
    public class SourceUsageReportExportData
    {
        /// <summary>
        /// Gets or sets the source usage export data.
        /// </summary>
        /// <value>
        /// The source usage export data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SourceUsageExportData { get; set; }

        /// <summary>
        /// Gets or sets the view header.
        /// </summary>
        /// <value>
        /// The view header.
        /// </value>
        public Dictionary<string, string> ViewHeader { get; set; }

        /// <summary>
        /// Gets or sets the export view data.
        /// </summary>
        /// <value>
        /// The export view data.
        /// </value>
        public ICollection<SourceUsageExportData> ExportViewData { get; set; }

        /// <summary>
        /// Gets or sets the export user usage data.
        /// </summary>
        /// <value>
        /// The export user usage data.
        /// </value>
        public ICollection<SourceUsageExportData> ExportUserData { get; set; }
    }
}
