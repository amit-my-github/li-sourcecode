using System;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Law detail response class
    /// </summary>
    public class LawDetailResponse
    {
        /// <summary>
        /// Gets or sets the law identifier.
        /// </summary>
        /// <value>
        /// The law identifier.
        /// </value>
        public string LawId { get; set; }

        /// <summary>
        /// Gets or sets the name of the law.
        /// </summary>
        /// <value>
        /// The name of the law.
        /// </value>
        public string LawName { get; set; }

        /// <summary>
        /// Gets or sets the enactment date.
        /// </summary>
        /// <value>
        /// The enactment date.
        /// </value>
        public DateTime? EnactmentDate { get; set; }

        /// <summary>
        /// Gets or sets the withdrawal date.
        /// </summary>
        /// <value>
        /// The withdrawal date.
        /// </value>
        public DateTime? WithdrawalDate { get; set; }

        /// <summary>
        /// Gets or sets the law document identifier.
        /// </summary>
        /// <value>
        /// The law document identifier.
        /// </value>
        public string LawDocumentId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is law.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is law; otherwise, <c>false</c>.
        /// </value>
        public bool IsLaw { get; set; }
        
    }
}
