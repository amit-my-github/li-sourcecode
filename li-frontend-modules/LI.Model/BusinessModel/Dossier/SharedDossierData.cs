using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Shared dossier data class
    /// </summary>
    public class SharedDossierData
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send notification].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send notification]; otherwise, <c>false</c>.
        /// </value>
        public bool SendNotification { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is public.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is public; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublic { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods")]
        public int Type { get; set; }

        /// <summary>
        /// Gets or sets the company access rights.
        /// </summary>
        /// <value>
        /// The company access rights.
        /// </value>
        public string CompanyAccessRights { get; set; }
        
        /// <summary>
        /// Gets or sets the selected department list.
        /// </summary>
        /// <value>
        /// The selected department list.
        /// </value>
        public List<string> SelectedDepartmentList { get; set; }

        /// <summary>
        /// Gets or sets the access right list.
        /// </summary>
        /// <value>
        /// The access right list.
        /// </value>
        public List<string> AccessRightList { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }
    }
}
