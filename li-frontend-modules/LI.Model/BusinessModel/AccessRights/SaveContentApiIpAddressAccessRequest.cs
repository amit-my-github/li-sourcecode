using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Save Content Api Access Rights Request
    /// </summary>
    public class SaveContentApiIpAddressAccessRequest
    {
        /// <summary>
        /// Initializes a new instance of the Save Content Api Access Rights Request class.
        /// </summary>
        public SaveContentApiIpAddressAccessRequest()
        {
            IpAddress = new List<string>();
        }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the book licenses.
        /// </summary>
        /// <value>
        /// The books licenses.
        /// </value>
        public ICollection<string> IpAddress { get; private set; }


    }
}