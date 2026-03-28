using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Publication request class
    /// </summary>
    public class PublicationRequest
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicationRequest"/> class.
        /// </summary>
        public PublicationRequest()
        {
            CompanyIds = new List<int>();
            Publishers = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public ICollection<int> CompanyIds { get;}

        /// <summary>
        /// Gets or sets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get;} 

        #endregion
    }
}
