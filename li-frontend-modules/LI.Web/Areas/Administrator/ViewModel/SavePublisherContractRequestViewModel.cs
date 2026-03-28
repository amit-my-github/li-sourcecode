using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Save publisher contract request view model class
    /// </summary>
    public class SavePublisherContractRequestViewModel
    {
        /// <summary>
        /// Gets or sets the publishers identifier.
        /// </summary>
        /// <value>
        /// The publishers identifier.
        /// </value>
        public ICollection<int> PublishersId { get; set; }

        /// <summary>
        /// Gets or sets the publisher contract.
        /// </summary>
        /// <value>
        /// The publisher contract.
        /// </value>
        public ICollection<SavePublisherContractViewModel> PublisherContract { get; set; }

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