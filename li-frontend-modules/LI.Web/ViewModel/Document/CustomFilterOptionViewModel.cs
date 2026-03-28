using System.Collections.Generic;

namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// Custom filter document option view model class
    /// </summary>
    public class CustomFilterOptionViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterOptionViewModel"/> class.
        /// </summary>
        public CustomFilterOptionViewModel()
        {
            PreviewIds = new List<int>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets the preview ids.
        /// </summary>
        /// <value>
        /// The preview ids.
        /// </value>
        public ICollection<int> PreviewIds { get; private set; }

        #endregion
    }
}