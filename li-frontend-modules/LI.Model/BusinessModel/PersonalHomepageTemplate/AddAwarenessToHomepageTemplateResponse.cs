using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Add awareness to homepage template response class
    /// </summary>
    public class AddAwarenessToHomepageTemplateResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddAwarenessToHomepageTemplateResponse"/> class.
        /// </summary>
        public AddAwarenessToHomepageTemplateResponse()
        {
            AddToHomepageTemplateAwarenessListResponse = new List<AddToHomepageTemplateAwarenessListResponse>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the add to homepage template awareness list response.
        /// </summary>
        /// <value>
        /// The add to homepage template awareness list response.
        /// </value>
        public ICollection<AddToHomepageTemplateAwarenessListResponse> AddToHomepageTemplateAwarenessListResponse { get; private set; }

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
