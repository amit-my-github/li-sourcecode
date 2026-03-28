using LI.Model.BusinessModel.Source;
using System.Collections.Generic;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Public source management service proxy class.
    /// </summary>
    public class PublicSourceManagementServiceProxy : ServiceProxyBase, IPublicSourceManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicSourceManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public PublicSourceManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Source/PublicSourceManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the public source details.
        /// </summary>
        /// <returns>
        /// Returns public source deatils.
        /// </returns>
        public ICollection<PublicSourceDetails> GetPublicSourceDetails()
        {
            return GetRequest<List<PublicSourceDetails>>("GetPublicSourceDetails", null);
        }

        /// <summary>
        /// Saves the public source mapping.
        /// </summary>
        /// <param name="publicSourceDetails">The public source details.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string SavePublicSourceMapping(ICollection<PublicSourceDetails> publicSourceDetails)
        {
            return MakeRequest<string, ICollection<PublicSourceDetails>>("SavePublicSourceMapping", ServiceRequestType.Post, publicSourceDetails);
        }

        #endregion


    }
}
