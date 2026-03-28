using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.SearchV2;
using System;
using System.Collections.Generic;

namespace LI.AlertsSender.Common
{
    /// <summary>
    /// Non combined parameter class
    /// </summary>
    public class EmailBuilderParameters
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailBuilderParameters"/> class.
        /// </summary>
        public EmailBuilderParameters()
        {
            ResultDocuments = new List<Document>();
            Sources = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the result documents.
        /// </summary>
        /// <value>
        /// The result documents.
        /// </value>
        public ICollection<Document> ResultDocuments { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether [copy to exclusive].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [copy to exclusive]; otherwise, <c>false</c>.
        /// </value>
        public bool CopyToExclusive { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to send mail to owner.
        /// </summary>
        /// <value>
        ///   <c>true</c> if combined email summary set by owner and copy to has recipient(s) and alert not set for no alert to owner; otherwise, <c>false</c>.
        /// </value>
        public bool SendToOwnerExclusive { get; set; }

        /// <summary>
        /// Gets or sets the last check date.
        /// </summary>
        /// <value>
        /// The last check date.
        /// </value>
        public DateTime? LastCheckDate { get; set; }

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        public Alert AlertInfo { get; set; }

        /// <summary>
        /// Gets or sets the user information.
        /// </summary>
        /// <value>
        /// The user information.
        /// </value>
        public AppUserDTO UserInfo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [shared user].
        /// </summary>
        /// <value>
        ///  true indicate a shared user, otherwise not an shared user  
        /// </value>
        public bool SharedUser { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; }

        /// <summary>
        /// Gets or sets the header criteria.
        /// </summary>
        /// <value>
        /// The header criteria.
        /// </value>
        public string HeaderCriteria { get; set; }
        
        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is collection.
        /// </summary>
        /// <value>
        /// true instance indicate that dossier is collection type otherwise false.
        /// </value>
        public bool IsCollection { get; set; }

        #endregion
    }
}