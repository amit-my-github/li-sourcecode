using System.Collections.Generic;

namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// The website tour list response class.
    /// </summary>
    public class WebsiteTourListResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WebsiteTourListResponse"/> class.
        /// </summary>
        public WebsiteTourListResponse()
        {
            WebsiteTours = new List<WebsiteTour>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the website tours.
        /// </summary>
        /// <value>
        /// The website tours.
        /// </value>
        public ICollection<WebsiteTour> WebsiteTours { get; private set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        #endregion
    }
}
