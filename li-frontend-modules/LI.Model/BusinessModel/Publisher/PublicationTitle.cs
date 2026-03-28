using System.Collections.Generic;

namespace LI.Model.BusinessModel.Publisher
{
    /// <summary>
    /// Publication title class
    /// </summary>
    public class PublicationTitle
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicationTitle"/> class.
        /// </summary>
        public PublicationTitle()
        {
            PublisherCodes = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the publisher codes.
        /// </summary>
        /// <value>
        /// The publisher codes.
        /// </value>
        public ICollection<string> PublisherCodes { get; private set; }

        #endregion
    }
}
