using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Pre selection profile dto class
    /// </summary>
    /// <seealso cref="PreSelectionProfile" />
    [Serializable]
    public class PreSelectionProfileDTO : PreSelectionProfile
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the awareness identifier.
        /// </summary>
        /// <value>
        /// The awareness identifier.
        /// </value>
        public int AwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the full name of the user.
        /// </summary>
        /// <value>
        /// The full name of the user.
        /// </value>
        public string UserFullName { get; set; }

        /// <summary>
        /// Gets or sets the group sorting priority.
        /// </summary>
        /// <value>
        /// The group sorting priority.
        /// </value>
        public int GroupSortingPriority { get; set; }

    }
}
