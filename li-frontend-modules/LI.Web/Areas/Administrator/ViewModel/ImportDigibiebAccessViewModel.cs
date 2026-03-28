using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Import digibieb access view model class
    /// </summary>
    public class ImportDigibiebAccessViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportDigibiebAccessViewModel"/> class.
        /// </summary>
        public ImportDigibiebAccessViewModel()
        {
            DigibiebImportItems = new List<ImportDigibiebAccessCodesViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the digibieb import items.
        /// </summary>
        /// <value>
        /// The digibieb import items.
        /// </value>
        public ICollection<ImportDigibiebAccessCodesViewModel> DigibiebImportItems { get; private set; }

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