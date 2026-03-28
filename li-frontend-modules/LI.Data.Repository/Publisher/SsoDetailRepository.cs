using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Sso detail repository class
    /// </summary>
    public class SsoDetailRepository : ISsoDetailRepository
    {
        #region Methods

        /// <summary>
        /// Gets the publisher sso list.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns the publisher sso list
        /// </returns>
        public ICollection<SSODetail> GetPublisherSsoList(int startOffset, int pageSize)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SSODetails.OrderBy(c => c.Name).Skip(startOffset).Take(pageSize).ToList();
            }
        }

        /// <summary>
        /// Gets the total publisher sso.
        /// </summary>
        /// <returns>
        /// Returns total publisher sso count
        /// </returns>
        public int GetTotalPublisherSso()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SSODetails.Count();
            }
        }

        /// <summary>
        /// Deletes the specified sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        public void Delete(long ssoId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var ssoDetail = ctx.SSODetails.FirstOrDefault(item => item.ID == ssoId);
                if (ssoDetail != null)
                {
                    ctx.SSODetails.Remove(ssoDetail);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the publisher sso by identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns Sso detail
        /// </returns>
        public SSODetail GetPublisherSsoById(long ssoId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from sso in ctx.SSODetails
                        where sso.ID == ssoId
                        select sso).FirstOrDefault();
            }
        }

        /// <summary>
        /// Adds the publisher sso detail.
        /// </summary>
        /// <param name="requestData">The sso detail.</param>
        /// <returns>
        /// Returns Nullable
        /// </returns>
        public void Edit(SSODetail requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (requestData.ID <= 0) return;
                var sso = ctx.SSODetails.FirstOrDefault(s => s.ID == requestData.ID);
                if (sso == null) return;
                sso.Name = requestData.Name;
                sso.Enabled = requestData.Enabled;
                sso.SessionRequestSessionID = requestData.SessionRequestSessionID;
                sso.SessionRequestURL = requestData.SessionRequestURL;
                sso.Protocol = requestData.Protocol;
                sso.ExtraUrlParameters = requestData.ExtraUrlParameters;
                sso.SOAPFunctionParams = requestData.SOAPFunctionParams;
                sso.SOAPProxyClassFilePath = requestData.SOAPProxyClassFilePath;
                sso.SOAPProxyClassType = requestData.SOAPProxyClassType;
                sso.SOAPFunctionName = requestData.SOAPFunctionName;
                sso.SOAPFunctionValue = requestData.SOAPFunctionValue;
                sso.URLParameters = requestData.URLParameters;
                sso.AgentConfigFilePath = requestData.AgentConfigFilePath;
                sso.SOAPUseMTOM = requestData.SOAPUseMTOM;
                sso.OAuthScope = requestData.OAuthScope;
                sso.OAuthUserName = requestData.OAuthUserName;
                sso.OAuthPassword = requestData.OAuthPassword;
                sso.JWTSecret = requestData.JWTSecret;
                sso.JWTIssuer = requestData.JWTIssuer;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void Add(SSODetail requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.SSODetails.Add(requestData);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Determines whether publisher sso exist.
        /// </summary>
        /// <param name="ssoName">Name of the sso.</param>
        /// <returns>
        /// returns true if sso name is exists
        /// </returns>
        public bool IsPublisherSsoExist(string ssoName)
        {
            bool isExist;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                int count = ctx.SSODetails.Count(c => c.Name.Equals(ssoName));
                isExist = count >= 1;
            }
            return isExist;
        }

        /// <summary>
        /// Gets the publisher sso information.
        /// </summary>
        /// <returns>Return sso details</returns>
        public ICollection<SsoDetailDTO> GetPublisherSsoInformation()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SSODetails
                    .Join(ctx.PublisherSSOURLPrefixes, ssoDetail => ssoDetail.ID, publisherSsoPrefix => publisherSsoPrefix.SSOID, (ssoDetail, publisherSsoPrefix) => new { SsoDetail = ssoDetail, PublisherSsoPrefix = publisherSsoPrefix })
                    .Where(item => item.SsoDetail.Enabled)
                    .Select(item => new SsoDetailDTO { 
                        ID = item.SsoDetail.ID, SessionRequestURL = item.SsoDetail.SessionRequestURL,
                        Protocol = item.SsoDetail.Protocol,
                        SessionRequestSessionID = item.SsoDetail.SessionRequestSessionID,
                        SOAPFunctionName = item.SsoDetail.SOAPFunctionName,
                        SOAPFunctionParams = item.SsoDetail.SOAPFunctionParams,
                        SOAPProxyClassFilePath = item.SsoDetail.SOAPProxyClassFilePath,
                        SOAPProxyClassType = item.SsoDetail.SOAPProxyClassType,
                        SOAPUseMTOM= item.SsoDetail.SOAPUseMTOM,
                        SOAPFunctionValue = item.SsoDetail.SOAPFunctionValue,
                        URLParameters = item.SsoDetail.URLParameters,
                        AgentConfigFilePath = item.SsoDetail.AgentConfigFilePath,
                        DocumentUrlPrefix = item.PublisherSsoPrefix.DocURLPrefix,
                        ExtraUrlParameters = item.SsoDetail.ExtraUrlParameters,
                        OAuthScope = item.SsoDetail.OAuthScope,
                        OAuthUserName = item.SsoDetail.OAuthUserName,
                        OAuthPassword = item.SsoDetail.OAuthPassword,
                        JWTSecret = item.SsoDetail.JWTSecret,
                        JWTIssuer = item.SsoDetail.JWTIssuer,
                    }).ToList();
            }
        }

        /// <summary>
        /// Gets the publisher sso URL details.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns the publisher sso URL details
        /// </returns>
        public ICollection<SsoDetailDTO> GetPublisherSsoUrlDetails(long ssoId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SSODetails
                    .Join(ctx.PublisherSSOURLPrefixes, ssoDetail => ssoDetail.ID, publisherSsoPrefix => publisherSsoPrefix.SSOID, (ssoDetail, publisherSsoPrefix) => new { SsoDetail = ssoDetail, PublisherSsoPrefix = publisherSsoPrefix })
                    .Where(item => item.SsoDetail.ID == ssoId && item.SsoDetail.Enabled)
                    .Select(item => new SsoDetailDTO
                    {
                        URLParameters = item.SsoDetail.URLParameters,
                        DocumentUrlPrefix = item.PublisherSsoPrefix.DocURLPrefix
                    }).ToList();
            }
        }

        #endregion
    }
}