using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Auto complete user request class
    /// </summary>
    public class AutoCompleteUserRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteUserRequest"/> class.
        /// </summary>
        public AutoCompleteUserRequest()
        {
            UserIds = new Collection<int>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        public ICollection<int> UserIds { get; private set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the prefix.
        /// </summary>
        /// <value>
        /// The prefix.
        /// </value>
        public string Prefix { get; set; }

        #endregion
    }
}
