using System.Collections.Generic;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Access code detail class
    /// </summary>
    public class AccessCodeDetail
    {
        #region Properties

        /// <summary>
        /// Gets or sets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<string> AccessCodes { get; set; }

        #endregion
    }
}
