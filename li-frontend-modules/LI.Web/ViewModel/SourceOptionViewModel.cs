using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Source option view model class
    /// </summary>
    public class SourceOptionViewModel
    {
        #region Constructors & Finalizers        

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceOptionViewModel"/> class.
        /// </summary>
        public SourceOptionViewModel()
        {
            SourceOptionMetadata = new List<SourceOptionMetadata>();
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
        /// Gets the source option metadata.
        /// </summary>
        /// <value>
        /// The source option metadata.
        /// </value>
        public ICollection<SourceOptionMetadata> SourceOptionMetadata { get; private set; }

        #endregion
    }
}