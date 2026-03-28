using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Homepage recently opened documents response class
    /// </summary>
    public class HomepageRecentlyOpenedDocumentsResponse
    {

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowhowNavigationGroup"/> class.
        /// </summary>
        public HomepageRecentlyOpenedDocumentsResponse()
        {
            Documents = new List<RecentlyOpenedDocument>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<RecentlyOpenedDocument> Documents { get; private set; }

        #endregion

    }
}