using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Tour view model class.
    /// </summary>
    public class WebsiteTourPageViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WebsiteTourPageViewModel"/> class.
        /// </summary>
        public WebsiteTourPageViewModel()
        {
            Tours = new List<WebsiteTourViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content.
        /// </summary>
        /// <value>
        /// The content.
        /// </value>
        public string Content { get; set; }

        /// <summary>
        /// Gets or sets the tours.
        /// </summary>
        /// <value>
        /// The tours.
        /// </value>
        public ICollection<WebsiteTourViewModel> Tours { get; private set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the main category.
        /// </summary>
        /// <value>
        /// The main category.
        /// </value>
        public string MainCategory { get; set; }

        #endregion
    }
}

