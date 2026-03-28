using LI.Web.Core.Annotations;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Tag Alert View Model class.
    /// </summary>
    public class TagAlertViewModel
    {
        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }


        /// <summary>
        /// Gets or sets the name of the alert.
        /// </summary>
        /// <value>
        /// The name of the alert.
        /// </value>
        public string AlertName { get; set; }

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
        public ICollection<int> SelectedTags { get; set; }

        /// <summary>
        /// Gets or sets the tag items view models.
        /// </summary>
        /// <value>
        /// The tag items view models.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "An ICollection can not be bind with html helpers")]
        public List<SelectionItemsViewModel> TagItemsViewModels { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

    }
}