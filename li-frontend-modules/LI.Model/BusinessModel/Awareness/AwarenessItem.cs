using LI.Core.Security;
using System;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Awareness item class
    /// </summary>
    public class AwarenessItem
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the type of the item.
        /// </summary>
        /// <value>
        /// The type of the item.
        /// </value>
        public string ItemType { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the search type code.
        /// </summary>
        /// <value>
        /// The search type code.
        /// </value>
        public string SearchTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the last update date.
        /// </summary>
        /// <value>
        /// The last update date.
        /// </value>
        public DateTime? LastUpdateDate { get; set; }
        
        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public string SharingType { get; set; }

        /// <summary>
        /// Gets or sets the share to.
        /// </summary>
        /// <value>
        /// The share to.
        /// </value>
        public string ShareTo { get; set; }
        
        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash
        {
            get { return DataValidator.GetHash(Id.ToString(System.Globalization.CultureInfo.InvariantCulture)); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether alert email sent.
        /// </summary>
        /// <value>
        /// true if send alert email otherwise false.
        /// </value>
        public bool SendAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is dossier collection type.
        /// </summary>
        /// <value>
        /// True, if dossier collection type; otherwise, false.
        /// </value>
        public bool IsDossierCollectionType { get; set; }
    }
}
