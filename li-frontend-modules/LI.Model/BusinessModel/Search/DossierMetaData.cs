using LI.Core.Security;
using System.Runtime.Serialization;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Dossier meta data class
    /// </summary>
    public class DossierMetadata
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the note.
        /// </summary>
        /// <value>
        /// The note.
        /// </value>
        public string Note { get; set; }
        
        /// <summary>
        /// Gets or sets the access.
        /// </summary>
        /// <value>
        /// The access.
        /// </value>
        public string Access { get; set; }

        /// <summary>
        /// Gets or sets the is public dossier.
        /// </summary>
        /// <value>
        /// The is public dossier.
        /// </value>
        public bool IsPublicDossier { get; set; }

        /// <summary>
        /// Gets or sets the last changed date.
        /// </summary>
        /// <value>
        /// The last changed date.
        /// </value>
        public string LastChangedDate { get; set; }

        /// <summary>
        /// Gets or sets the date created.
        /// </summary>
        /// <value>
        /// The date created.
        /// </value>
        public string DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the sharing information.
        /// </summary>
        /// <value>
        /// The sharing information.
        /// </value>
        public string SharingInfo { get; set; }

        /// <summary>
        /// Gets or sets the type of the share.
        /// </summary>
        /// <value>
        /// The type of the share.
        /// </value>
        public string ShareType { get; set; }

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        [DataMember]
        public string Hash
        {
            get { return DataValidator.GetHash(Id.ToString(System.Globalization.CultureInfo.InvariantCulture)); }
        }

        /// <summary>
        /// Gets or sets the parent newsletter identifier.
        /// </summary>
        /// <value>
        /// The parent newsletter identifier.
        /// </value>
        public long? ParentNewsletterId { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether max document count reach.
        /// </summary>
        /// <value>
        /// true when dossier capacity is full otherwise false.
        /// </value>
        public bool IsDossierCapacityFull { get; set; }
        
    }
}
