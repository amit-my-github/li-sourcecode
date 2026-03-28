using System.Collections.Generic;
using LI.Model.BusinessModel.Dossier;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Dossier ListView model class
    /// </summary>
    public class DossierListViewModel
    {

        /// <summary>
        /// Gets or sets the dossier request.
        /// </summary>
        /// <value>
        /// The dossier request.
        /// </value>
        public DossierListRequest DossierRequest { get; set; }
        
        /// <summary>
        /// Gets or sets the dossier list.
        /// </summary>
        /// <value>
        /// The dossier list.
        /// </value>
        public DossierResponse DossierList { get; set; }

        /// <summary>
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        public Dictionary<string, DossierNavigationItem> NavigationFilters { get; set; }


    }
}