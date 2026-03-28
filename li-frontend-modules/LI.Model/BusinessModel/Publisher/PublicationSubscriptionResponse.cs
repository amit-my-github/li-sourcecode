using System.Collections.Generic;

namespace LI.Model.BusinessModel.Publisher
{
    /// <summary>
    /// Publication subscription response class
    /// </summary>
    public class PublicationSubscriptionResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicationSubscriptionResponse"/> class.
        /// </summary>
        public PublicationSubscriptionResponse()
        {
            PublicationTitles = new List<PublicationTitle>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the publication titles.
        /// </summary>
        /// <value>
        /// The publication titles.
        /// </value>
        public ICollection<PublicationTitle> PublicationTitles { get; private set; }

        #endregion
    }
}
