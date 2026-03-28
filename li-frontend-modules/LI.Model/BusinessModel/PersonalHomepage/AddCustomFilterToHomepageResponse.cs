using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Add custom filter to homepage response class
    /// </summary>
    public class AddCustomFilterToHomepageResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddCustomFilterToHomepageResponse"/> class.
        /// </summary>
        public AddCustomFilterToHomepageResponse()
        {
            AddToHomepageCustomFilters = new List<AddToHomepageCustomFilter>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the add to homepage custom filters.
        /// </summary>
        /// <value>
        /// The add to homepage custom filters.
        /// </value>
        public ICollection<AddToHomepageCustomFilter> AddToHomepageCustomFilters { get; private set; }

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
