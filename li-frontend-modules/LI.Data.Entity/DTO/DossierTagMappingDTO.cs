using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Dossier tag mapping dto class
    /// </summary>
    /// <seealso cref="DossierTagMapping" />
    [Serializable]
    public class DossierTagMappingDTO : DossierTagMapping
    {
        /// <summary>
        /// Gets or sets the name of the tag.
        /// </summary>
        /// <value>
        /// The name of the tag.
        /// </value>
        public string TagName { get; set; }
    }
}
