using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Library Book Collection Access Detail Class.
    /// </summary>
    public class LibraryBookCollectionAccessDetail
    {

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the LibraryBookCollectionAccessDetail class.
        /// </summary>
        public LibraryBookCollectionAccessDetail()
        {
            SubSiteAccesses = new List<SubSiteAccess>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the publication title identifier.
        /// </summary>
        /// <value>
        /// The publication title identifier.
        /// </value>
        public int PublicationTitleId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this publication title is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this publication title is active; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublicationTitleActive { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the access code.
        /// </summary>
        /// <value>
        /// The access code.
        /// </value>
        public string AccessCode { get; set; }

        /// <summary>
        /// Gets or sets the license.
        /// </summary>
        /// <value>
        /// The license.
        /// </value>
        public int License { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is access.
        /// </summary>
        /// <value>
        ///  true instance indicating access granted otherwise access denied. 
        /// </value>
        public bool IsAccess { get; set; }

        /// <summary>
        /// Gets or sets the sub site accesses.
        /// </summary>
        /// <value>
        /// The sub site accesses.
        /// </value>
        public ICollection<SubSiteAccess> SubSiteAccesses { get; private set; }

        #endregion
    }
}