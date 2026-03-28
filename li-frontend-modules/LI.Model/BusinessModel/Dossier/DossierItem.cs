using LI.Core.Security;
using System.Runtime.Serialization;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier item class
    /// </summary>
    [DataContract]
    public class DossierItem
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [DataMember]
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        [DataMember]
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        [DataMember]
        public string DossierType { get; set; }

        /// <summary>
        /// Gets or sets the name of the type.
        /// </summary>
        /// <value>
        /// The name of the type.
        /// </value>
        [DataMember]
        public string TypeName { get; set; }

        /// <summary>
        /// Gets or sets the total shared document.
        /// </summary>
        /// <value>
        /// The total shared document.
        /// </value>
        [DataMember]
        public int TotalSharedDoc { get; set; }

        /// <summary>
        /// Gets or sets the dossier rights.
        /// </summary>
        /// <value>
        /// The dossier rights.
        /// </value>
        [DataMember]
        public string DossierRights { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
         [DataMember]
        public string Remarks { get; set; }

         /// <summary>
         /// Gets or sets the name.
         /// </summary>
         /// <value>
         /// The name.
         /// </value>
         [DataMember]
         public string Name { get; set; }

         /// <summary>
         /// Gets or sets the sharing information.
         /// </summary>
         /// <value>
         /// The sharing information.
         /// </value>
        [DataMember] 
        public string SharingInfo { get; set; }

        /// <summary>
        /// Gets or sets the name of the site.
        /// </summary>
        /// <value>
        /// The name of the site.
        /// </value>
        [DataMember] 
        public string SiteName { get; set; }

        /// <summary>
        /// Gets or sets the last changed date.
        /// </summary>
        /// <value>
        /// The last changed date.
        /// </value>
        [DataMember] 
        public string LastChangedDate { get; set; }

        /// <summary>
        /// Gets or sets the date created.
        /// </summary>
        /// <value>
        /// The date created.
        /// </value>
        [DataMember]
        public string DateCreated { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is public dossier.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is public dossier; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsPublicDossier { get; set; }

        /// <summary>
        /// Gets or sets the parent newsletter identifier.
        /// </summary>
        /// <value>
        /// The parent newsletter identifier.
        /// </value>
        [DataMember]
        public long? ParentNewsletterId { get; set; }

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
        /// Gets or sets the type of the internal dossier.
        /// </summary>
        /// <value>
        /// The type of the internal dossier.
        /// </value>
        [DataMember]
        public string InternalDossierType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use BCC to send newsletter.
        /// </summary>
        /// <value>
        ///   True if use BCC to send newsletter otherwise return false.
        /// </value>
        [DataMember]
        public bool UseBccToSendNewsletter { get; set; }
    }
}
