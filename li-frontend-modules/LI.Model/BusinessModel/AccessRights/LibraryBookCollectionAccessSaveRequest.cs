using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Library Book Collection Access Save Request Class.
    /// </summary>
    public class LibraryBookCollectionAccessSaveRequest
    {
        /// <summary>
        /// Initializes a new instance of the LibraryBookCollectionAccessSaveRequest class.
        /// </summary>
        public LibraryBookCollectionAccessSaveRequest()
        {
            LibraryCollectionsAccess = new List<LibraryCollectionAccess>();
        }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the log on user identifier.
        /// </summary>
        /// <value>
        /// The log on user identifier.
        /// </value>
        public int LogOnUserId { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }
        
        /// <summary>
        /// Gets the library collections access.
        /// </summary>
        /// <value>
        /// The library collections access.
        /// </value>
        public ICollection<LibraryCollectionAccess> LibraryCollectionsAccess { get; private set; }
    }
}