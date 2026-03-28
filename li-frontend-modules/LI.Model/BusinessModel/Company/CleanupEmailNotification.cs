using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    ///  CleanupNotification class.
    /// </summary>
    public class CleanupEmailNotification
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CleanupEmailNotification"/> class.
        /// </summary>
        public CleanupEmailNotification()
        {
            DossierNotes = new List<CompanyCleanupDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets dossier.
        /// </summary>
        /// <value>
        /// The type of dossier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<CompanyCleanupDetail> Dossiers { get; set; }

        /// <summary>
        /// Gets or sets alert.
        /// </summary>
        /// <value>
        /// The type of alert.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<CompanyCleanupDetail> Alerts { get; set; }

        /// <summary>
        /// Gets or sets custom filter.
        /// </summary>
        /// <value>
        /// The type of custom filter.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<CompanyCleanupDetail> CustomFilters { get; set; }

        /// <summary>
        /// Gets or sets users.
        /// </summary>
        /// <value>
        /// The type of users.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<CleanupDetails> Users { get; set; }

        /// <summary>
        /// Gets or sets company.
        /// </summary>
        /// <value>
        /// The type of company.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<CleanupDetails> Company { get; set; }

        /// <summary>
        /// Gets or sets the dossier notes.
        /// </summary>
        /// <value>
        /// The dossier notes.
        /// </value>
        public ICollection<CompanyCleanupDetail> DossierNotes { get; private set; }

        #endregion
    }
}
