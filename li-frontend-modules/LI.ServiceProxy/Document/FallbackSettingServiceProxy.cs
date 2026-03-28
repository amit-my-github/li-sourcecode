using System.Collections.Generic;
using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Fallback setting service proxy class
    /// </summary>
    public class FallbackSettingServiceProxy : ServiceProxyBase, IFallbackSettingServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FallbackSettingServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public FallbackSettingServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/FallbackSetting";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document fallback list.
        /// </summary>
        /// <returns>
        /// Returns List
        /// </returns>
        public ICollection<FallbackSetting> GetDocumentFallbacks()
        {
            return GetRequest<ICollection<FallbackSetting>>("GetDocumentFallbacks", null);
        }

        /// <summary>
        /// Deletes the document fallback.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public string RemoveDocumentFallback(long id, int userId)
        {
            return MakeRequest<string, DeleteFallbackRequest>("RemoveDocumentFallback", ServiceRequestType.Post,new DeleteFallbackRequest { Id = id, UserId = userId });
        }

        /// <summary>
        /// Saves the specified fallback settings.
        /// </summary>
        /// <param name="fallbackSetting">The fallback setting.</param>
        /// <returns></returns>
        public string Save(FallbackSetting fallbackSetting)
        {
            return MakeRequest<string, FallbackSetting>("Save", ServiceRequestType.Post, fallbackSetting);
        }

        #endregion
        
    }
}
