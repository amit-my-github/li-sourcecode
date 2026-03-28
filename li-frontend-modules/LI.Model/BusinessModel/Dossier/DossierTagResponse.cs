using System.Collections.Generic;
namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier tag response class
    /// </summary>
    public class DossierTagResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierTagResponse" /> class.
        /// </summary>
        public DossierTagResponse()
        {
            Tags = new List<DossierTags>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets the tags.
        /// </summary>
        /// <value>
        /// The tags.
        /// </value>
        public ICollection<DossierTags> Tags { get; private set; }

        #endregion
    }
}