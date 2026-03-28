using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Homepage dossier dto class
    /// </summary>
    /// <seealso cref="HomepageDossier" />
    [Serializable]
    public class HomepageDossierDTO : HomepageDossier
    {
        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }
    }
}