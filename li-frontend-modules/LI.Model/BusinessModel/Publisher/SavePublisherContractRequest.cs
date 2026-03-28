using System.Collections.Generic;

namespace LI.Model.BusinessModel.Publisher
{

    /// <summary>
    /// Save publisher contract request class
    /// </summary>
    public class SavePublisherContractRequest
    {
        /// <summary>
        /// Gets or sets the publishers conract.
        /// </summary>
        /// <value>
        /// The publishers conract.
        /// </value>
        public ICollection<PublisherContract> PublishersContracts { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the publishers ids.
        /// </summary>
        /// <value>
        /// The publishers ids.
        /// </value>
        public ICollection<int> PublishersIds { get; set; }

        /// <summary>
        /// Gets or sets the admin company identifier.
        /// </summary>
        /// <value>
        /// The admin company identifier.
        /// </value>
        public int AdminCompanyId { get; set; }
        
        /// <summary>
        /// Gets or sets the admin identifier.
        /// </summary>
        /// <value>
        /// The admin identifier.
        /// </value>
        public int AdminId { get; set; }

        /// <summary>
        /// Gets or sets the changed publication.
        /// </summary>
        /// <value>
        /// The changed publication.
        /// </value>
        public ICollection<UpdatedPublisherContract> PublicationChanged { get; set; }

        /// <summary>
        /// Gets or sets the changed publiser.
        /// </summary>
        /// <value>
        /// The changed publiser.
        /// </value>
        public ICollection<UpdatedPublisherContract> PublisherChanged { get; set; }
    }
}