using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Dossier option view model class
    /// </summary>
    public class DossierOptionViewModel
    {
        #region Constructors & Finalizers        

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierOptionViewModel"/> class.
        /// </summary>
        public DossierOptionViewModel()
        {
            DossierIds = new List<long>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        public ICollection<long> DossierIds { get; private set; }

        #endregion
    }
}