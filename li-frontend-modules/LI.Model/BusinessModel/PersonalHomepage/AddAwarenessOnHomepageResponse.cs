using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Add awareness on homepage response class
    /// </summary>
    public class AddAwarenessOnHomepageResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddAwarenessOnHomepageResponse"/> class.
        /// </summary>
        public AddAwarenessOnHomepageResponse()
        {
            IsAddAwarenessOnHomepage = new List<IsItemAddOnHomepageResponse>();
        }
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the is add awareness on homepage.
        /// </summary>
        /// <value>
        /// The is add awareness on homepage.
        /// </value>
        public ICollection<IsItemAddOnHomepageResponse> IsAddAwarenessOnHomepage { get; set; }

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
