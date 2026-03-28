using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier response class
    /// </summary>
    public class DossierResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierResponse"/> class.
        /// </summary>
        public DossierResponse()
        {
            DossierItems = new List<DossierItem>();
            DossierNavigation = new List<DossierNavigation>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the dossier items.
        /// </summary>
        /// <value>
        /// The dossier items.
        /// </value>
        public ICollection<DossierItem> DossierItems { get; private set; }

        /// <summary>
        /// Gets or sets the dossier navigation.
        /// </summary>
        /// <value>
        /// The dossier navigation.
        /// </value>
        public ICollection<DossierNavigation> DossierNavigation { get; private set; }

        #endregion
    }
}
