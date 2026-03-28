using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Save Content Api Publisher Access Request Class.
    /// </summary>
    public class SaveContentApiPublisherAccessRequest
    {
        /// <summary>
        /// Initializes a new instance of the Save Content Api Access Rights Request class.
        /// </summary>
        public SaveContentApiPublisherAccessRequest()
        {
            Publishers = new List<string>();
        }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
        
        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get; private set; }
        
    }
}