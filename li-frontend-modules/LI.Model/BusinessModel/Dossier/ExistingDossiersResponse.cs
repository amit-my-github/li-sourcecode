using LI.Core.Security;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Existing dossiers response class
    /// </summary>
    public class ExistingDossiersResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExistingDossiersResponse"/> class.
        /// </summary>
        public ExistingDossiersResponse()
        {
            ExistingDossierList = new List<ExistingDossiersResponse>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long? DossierDocId { get; set; }
        
        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long SubDossierId { get; set; }
        
        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        public int Level { get; set; }

        /// <summary>
        /// Gets the existing dossier list.
        /// </summary>
        /// <value>
        /// The existing dossier list.
        /// </value>
        public ICollection<ExistingDossiersResponse> ExistingDossierList { get; private set; }

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash
        {
            get { return DataValidator.GetHash(DossierId.ToString(System.Globalization.CultureInfo.InvariantCulture)); }
        }

        #endregion
    }
}