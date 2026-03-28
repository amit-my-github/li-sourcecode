using LI.Web.ViewModel;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Public source sub site mapping view model class.
    /// </summary>
    public class PublicSourceSubSiteMappingViewModel
    {
        /// <summary>
        /// Gets or sets the public source details view models.
        /// </summary>
        /// <value>
        /// The public source details view models.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists")]
        public List<PublicSourceDetailsViewModel> PublicSourceDetailsViewModels { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }
    }
}