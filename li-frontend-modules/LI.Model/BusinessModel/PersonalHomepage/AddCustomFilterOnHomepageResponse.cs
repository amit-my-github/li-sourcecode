using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Add custom filter on homepage response class
    /// </summary>
    public class AddCustomFilterOnHomepageResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddCustomFilterOnHomepageResponse"/> class.
        /// </summary>
        public AddCustomFilterOnHomepageResponse()
        {
            IsAddCustomFilterOnHomepages = new Collection<IsItemAddOnHomepageResponse>();
        }
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the is add item on homepages.
        /// </summary>
        /// <value>
        /// The is add item on homepages.
        /// </value>
        public ICollection<IsItemAddOnHomepageResponse> IsAddCustomFilterOnHomepages { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
        #endregion
    }
}
