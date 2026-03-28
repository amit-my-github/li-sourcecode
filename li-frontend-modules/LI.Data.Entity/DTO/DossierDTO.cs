using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Dossier dto class
    /// </summary>
    /// <seealso cref="Dossier" />
    [Serializable]
    public class DossierDTO : Dossier
    {
        /// <summary>
        /// Gets or sets the full name of the user.
        /// </summary>
        /// <value>
        /// The full name of the user.
        /// </value>
        public string UserFullName { get; set; }

        /// <summary>
        /// Gets or sets the user email.
        /// </summary>
        /// <value>
        /// The user email.
        /// </value>
        public string UserEmail { get; set; }
    }
}
