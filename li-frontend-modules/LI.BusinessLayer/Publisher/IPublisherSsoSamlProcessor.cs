using LI.Data.Entity;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the publisher sso saml processor.
    /// </summary>
    public interface IPublisherSsoSamlProcessor : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Deletes the specified sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        void Delete(long ssoId);

        /// <summary>
        /// Adds the publisher sso smal data.
        /// </summary>
        /// <param name="ssoSamlDataList">The sso saml datas.</param>
        void Save(ICollection<SsoSamlData> ssoSamlDataList);

        /// <summary>
        /// Gets the affected companies list.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        ICollection<string> GetAffectedCompaniesList(long ssoId);

        /// <summary>
        /// Gets the sso saml by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml by ssoid
        /// </returns>
        ICollection<SSOSAMLData> GetSsoSamlBySsoId(long ssoId);
        
        #endregion
    }
}
