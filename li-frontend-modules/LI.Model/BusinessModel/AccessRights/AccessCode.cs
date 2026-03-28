using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Access code class
    /// </summary>
    public class AccessCode
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }
        
        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string Code { get; set; }
        
        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<AccessRightSource> Sources { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has access.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is assign to company/user level or not.  
        /// </value>
        public bool HasAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has access to all.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is assign to all user or not.  
        /// </value>
        public bool HasAccessToAll { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is excluded.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is exclude for a particular user or not.
        /// </value>
        public bool IsExcluded { get; set; }

        /// <summary>
        /// Gets or sets the contract start date.
        /// </summary>
        /// <value>
        /// The contract start date.
        /// </value>
        public DateTime? ContractStartDate { get; set; }

        /// <summary>
        /// Gets or sets the contract end date.
        /// </summary>
        /// <value>
        /// The contract end date.
        /// </value>
        public DateTime? ContractEndDate { get; set; }

        /// <summary>
        /// Gets or sets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public ICollection<SubSiteAccess> SubSites { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether internal knowhow access code or not.
        /// </summary>
        /// <value>
        /// true if internal knowhow access code otherwise, false
        /// </value>
        public bool InternalKnowhowAccessCode { get; set; }

        /// <summary>
        /// Gets or sets the added from.
        /// </summary>
        /// <value>
        /// The added from.
        /// </value>
        public string AddedFrom { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether this instance is collection code.
        /// </summary>
        /// <value>
        /// The is collection code.
        /// </value>
        public bool IsCollectionCode { get; set; }

    }
}