using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Import digibieb access request model class
    /// </summary>
    public class ImportDigibiebAccessRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportDigibiebAccessRequest"/> class.
        /// </summary>
        public ImportDigibiebAccessRequest()
        {
            DigibiebImportItems = new List<DigibiebImportItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the digibieb import items.
        /// </summary>
        /// <value>
        /// The digibieb import items.
        /// </value>
        public ICollection<DigibiebImportItem> DigibiebImportItems { get; private set; }

        /// <summary>
        /// Gets or sets the log on user identifier.
        /// </summary>
        /// <value>
        /// The log on user identifier.
        /// </value>
        public int LogOnUserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the import option.
        /// </summary>
        /// <value>
        /// The import option.
        /// </value>
        public string ImportOption { get; set; }

        #endregion
    }
}
