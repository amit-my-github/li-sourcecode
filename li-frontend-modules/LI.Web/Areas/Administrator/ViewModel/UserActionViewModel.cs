using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// User action view model class
    /// </summary>
    public class UserActionViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserActionViewModel"/> class.
        /// </summary>
        public UserActionViewModel()
        {
            UserIds = new List<int>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        public ICollection<int> UserIds { get; private set; }

        /// <summary>
        /// Gets or sets the display text.
        /// </summary>
        /// <value>
        /// The display text.
        /// </value>
        public string DisplayText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is load from user edit.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is load from user edit; otherwise, <c>false</c>.
        /// </value>
        public bool IsLoadFromUserEdit { get; set; }

        #endregion
    }
}