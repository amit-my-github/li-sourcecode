using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier navigation class
    /// </summary>
    public class DossierNavigation
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DossierNavigation"/> class.
        /// </summary>
        public DossierNavigation()
        {
            DossierNavigationItems = new List<DossierNavigationItem>(); 
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
        
        /// <summary>
        /// Gets or sets the dossier navigation items.
        /// </summary>
        /// <value>
        /// The dossier navigation items.
        /// </value>
        public ICollection<DossierNavigationItem> DossierNavigationItems { get; private set; }
    }
}
