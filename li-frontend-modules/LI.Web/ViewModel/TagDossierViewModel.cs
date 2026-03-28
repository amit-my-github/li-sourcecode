using LI.Web.Core.Annotations;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{

    /// <summary>
    /// Tad Dossier View Model class.
    /// </summary>
    public class TagDossierViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }


        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the add tags.
        /// </summary>
        /// <value>
        /// The add tags.
        /// </value>
        [InputValidation]
        public string AddTags { get; set; }

        /// <summary>
        /// Gets or sets the selected tags item.
        /// </summary>
        /// <value>
        /// The selected tags item.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<int> SelectedTagsItem { get; set; }

        /// <summary>
        /// Gets or sets the tag items view models.
        /// </summary>
        /// <value>
        /// The tag items view models.
        /// </value>
        public IEnumerable<SelectionItemsViewModel> TagItemsViewModels { get; set; }

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        #endregion
    }
}