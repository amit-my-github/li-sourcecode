using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Add custom filter on personal homepage view model class
    /// </summary>
    public class AddCustomFilterOnPersonalHomepageViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddCustomFilterOnPersonalHomepageViewModel"/> class.
        /// </summary>
        public AddCustomFilterOnPersonalHomepageViewModel()
        {
            CustomFilterInfo = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the awareness identifier.
        /// </summary>
        /// <value>
        /// The awareness identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the awareness name.
        /// </summary>
        /// <value>
        /// The awareness name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the custom filter information.
        /// </summary>
        /// <value>
        /// The custom filter information.
        /// </value>
        public ICollection<string> CustomFilterInfo { get; private set; }

        #endregion
    }
}