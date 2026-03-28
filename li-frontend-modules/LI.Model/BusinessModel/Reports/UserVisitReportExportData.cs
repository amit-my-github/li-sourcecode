
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    ///  UserVisitReportExportData class.
    /// </summary>
    public class UserVisitReportExportData
    {
        /// <summary>
        /// Gets or sets the user visit export data.
        /// </summary>
        /// <value>
        /// The user visit export data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<Dictionary<string, List<VisitReportExportData>>> UserVisitExportData { get; set; }

        /// <summary>
        /// Gets or sets the export weekly view data.
        /// </summary>
        /// <value>
        /// The export weekly view data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<UserVisitExportData> ExportWeeklyViewData { get; set; }

        /// <summary>
        /// Gets or sets the export weekly user data.
        /// </summary>
        /// <value>
        /// The export weekly user data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<UserVisitExportData> ExportWeeklyUserData { get; set; }

        /// <summary>
        /// Gets or sets the export monthly view data.
        /// </summary>
        /// <value>
        /// The export monthly view data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<UserVisitExportData> ExportMonthlyViewData { get; set; }

        /// <summary>
        /// Gets or sets the export monthly user data.
        /// </summary>
        /// <value>
        /// The export monthly user data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<UserVisitExportData> ExportMonthlyUserData { get; set; }

        /// <summary>
        /// Gets or sets the export yearly view data.
        /// </summary>
        /// <value>
        /// The export yearly view data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<UserVisitExportData> ExportYearlyViewData { get; set; }

        /// <summary>
        /// Gets or sets the export yearly user data.
        /// </summary>
        /// <value>
        /// The export yearly user data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<UserVisitExportData> ExportYearlyUserData { get; set; }

        /// <summary>
        /// Gets or sets the year view header.
        /// </summary>
        /// <value>
        /// The year view header.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public Dictionary<string, string> YearViewHeader { get; set; }

        /// <summary>
        /// Gets or sets the month or week view header.
        /// </summary>
        /// <value>
        /// The month or week view header.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public Dictionary<string, string> MonthOrWeekViewHeader { get; set; }
    }
}
