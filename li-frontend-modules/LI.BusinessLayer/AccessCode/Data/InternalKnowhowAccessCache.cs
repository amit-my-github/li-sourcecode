using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Internal knowhow access class
    /// </summary>
    [Serializable]
    public class InternalKnowhowAccessCache
    {
        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<InternalKnowhowAccessCode> AccessCodes { get; set; }
        
        #endregion
    }
}
