using System;
using System.Collections.Generic;
using SearchModel = LI.Model.BusinessModel.Search;

namespace LI.BusinessLayer.Dossier.FileGenerator
{
    /// <summary>
    /// Dossier data class
    /// </summary>
    public class DossierData
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierData"/> class.
        /// </summary>
        public DossierData()
        {
            Documents= new List<Model.BusinessModel.SearchV2.Document>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the name of the owner.
        /// </summary>
        /// <value>
        /// The name of the owner.
        /// </value>
        public string OwnerName { get; set; }

        /// <summary>
        /// Gets or sets the dossier information.
        /// </summary>
        /// <value>
        /// The dossier information.
        /// </value>
        public SearchModel.DossierMetadata DossierInformation { get; set; }

        /// <summary>
        /// Gets or sets the documents v2.
        /// </summary>
        /// <value>
        /// The documents v2.
        /// </value>
        public ICollection<Model.BusinessModel.SearchV2.Document> Documents { get; private set; }

        /// <summary>
        /// Gets or sets the result count.
        /// </summary>
        /// <value>
        /// The result count.
        /// </value>
        public int ResultCount { get; set; }

        /// <summary>
        /// Gets or sets the current date.
        /// </summary>
        /// <value>
        /// The current date.
        /// </value>
        public DateTime CurrentDate { get; set; }

        /// <summary>
        /// Gets or sets the archive dossier identifier.
        /// </summary>
        /// <value>
        /// The archive dossier identifier.
        /// </value>
        public long? ArchiveDossierId { get; set; }

        #endregion
    }
}