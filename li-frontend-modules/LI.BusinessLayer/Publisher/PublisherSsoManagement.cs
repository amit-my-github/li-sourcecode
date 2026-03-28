using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.Data.Entity;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher sso management class
    /// </summary>
    public class PublisherSsoManagement : BusinessBase, IPublisherSsoManagement
    {
        #region Member variables

        /// <summary>
        /// The sso detail repository
        /// </summary>
        private readonly IPublisherSsoManagementUnitOfWork _publisherSsoManagementUnitOfWork;

        /// <summary>
        /// The publisher sso cache
        /// </summary>
        private readonly IPublisherSsoCache _publisherSsoCache;

        /// <summary>
        /// The publisher sso dependency remover
        /// </summary>
        private readonly IPublisherSsoDependencyRemover _publisherSsoDependencyRemover;

        /// <summary>
        /// The publisher sso saml processor
        /// </summary>
        private readonly IPublisherSsoSamlProcessor _publisherSsoSamlProcessor;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publisherSsoManagementUnitOfWork">The publisher sso management unit of work.</param>
        /// <param name="publisherSsoCache">The publisher sso cache.</param>
        /// <param name="publisherSsoDependencyRemover">The publisher sso dependency remover.</param>
        /// <param name="publisherSsoSamlProcessor">The publisher sso saml processor.</param>
        public PublisherSsoManagement(string subSiteCode, IPublisherSsoManagementUnitOfWork publisherSsoManagementUnitOfWork, IPublisherSsoCache publisherSsoCache, IPublisherSsoDependencyRemover publisherSsoDependencyRemover, IPublisherSsoSamlProcessor publisherSsoSamlProcessor)
        {
            _publisherSsoCache = publisherSsoCache;
            _publisherSsoManagementUnitOfWork = publisherSsoManagementUnitOfWork;
            _publisherSsoSamlProcessor = publisherSsoSamlProcessor;
            _publisherSsoDependencyRemover = publisherSsoDependencyRemover;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _publisherSsoCache.SubSiteCode = subSiteCode;
            _publisherSsoSamlProcessor.SubSiteCode = subSiteCode;
            _publisherSsoDependencyRemover.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _publisherSsoCache.UiCultureCode = uiCultureCode;
            _publisherSsoSamlProcessor.UiCultureCode = uiCultureCode;
            _publisherSsoDependencyRemover.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Deletes the specified sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>Returns status as success if sso deleted otherwise not found.</returns>
        public string Delete(long ssoId)
        {
            if (ssoId > 0)
            {
                _publisherSsoDependencyRemover.RemovePublisherSsoById(ssoId);
                _publisherSsoManagementUnitOfWork.SsoDetailRepository.Delete(ssoId);
                _publisherSsoCache.Expire();
                return ResponseStatus.Success;
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Gets the publisher sso.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Publisher sso
        /// </returns>
        public PublisherSso GetPublisherSso(long id)
        {
            PublisherSso publisherSso = null;
            var publisherSsoDetail = _publisherSsoManagementUnitOfWork.SsoDetailRepository.GetPublisherSsoById(id);
            if (publisherSsoDetail != null)
            {
                publisherSsoDetail.PublisherSSOURLPrefixes = _publisherSsoManagementUnitOfWork.PublisherSsoUrlPrefixRepository.GetSsoUrlPrefixBySsoId(id);
                publisherSsoDetail.SSOSAMLDatas = _publisherSsoSamlProcessor.GetSsoSamlBySsoId(id);
                publisherSsoDetail.JWTSecret = !string.IsNullOrWhiteSpace(publisherSsoDetail.JWTSecret) ? CryptoServiceProvider.DecryptAES(publisherSsoDetail.JWTSecret) : string.Empty;
                publisherSso = Mapper.Map<SSODetail, PublisherSso>(publisherSsoDetail);
            }
            return publisherSso;
        }

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>return response as success if data save in db.</returns>
        public SavePublisherSsoResponse Save(PublisherSso requestData)
        {
            var response = new SavePublisherSsoResponse();
            if (requestData != null)
            {
                var sso = Mapper.Map<PublisherSso, SSODetail>(requestData);
                response = !requestData.Id.HasValue ? Add(requestData, sso) : Update(requestData);
            }
            _publisherSsoCache.Expire();
            return response;
        }

        /// <summary>
        /// Assigns the sso detail for SOAP protocol.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Sso detail
        /// </returns>
        private static SSODetail AssignSsoDetailForSoapProtocol(PublisherSso requestData)
        {
            var sso = Mapper.Map<PublisherSso, SSODetail>(requestData);
            sso.SOAPFunctionParams = requestData.SoapFunctionParameters;
            sso.SOAPProxyClassFilePath = requestData.SoapProxyClassFilePath;
            sso.SOAPProxyClassType = requestData.SoapProxyClassType;
            sso.SOAPUseMTOM = requestData.UseMtom;
            sso.SOAPFunctionName = requestData.SoapFunctionName;
            sso.SOAPFunctionValue = requestData.SoapFunctionValue;
            sso.URLParameters = null;
            sso.AgentConfigFilePath = null;
            sso.OAuthScope = null;
            sso.OAuthUserName = null;
            sso.OAuthPassword = null;
            return sso;
        }

        /// <summary>
        /// Assigns the sso detail for saml protocol.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Sso detail
        /// </returns>
        private static SSODetail AssignSsoDetailForSamlProtocol(PublisherSso requestData)
        {
            var sso = Mapper.Map<PublisherSso, SSODetail>(requestData);
            sso.URLParameters = requestData.UrlParameters;
            sso.AgentConfigFilePath = requestData.AgentConfigFilePath;
            sso.SOAPFunctionName = null;
            sso.SOAPFunctionValue = null;
            sso.SOAPFunctionParams = null;
            sso.SOAPProxyClassFilePath = null;
            sso.SOAPProxyClassType = null;
            sso.SessionRequestSessionID = null;
            sso.ExtraUrlParameters = null;
            sso.SOAPUseMTOM = false;
            sso.OAuthScope = null;
            sso.OAuthUserName = null;
            sso.OAuthPassword = null;
            sso.JWTSecret = null;
            sso.JWTIssuer = null;
            return sso;
        }

        /// <summary>
        /// Assigns the sso detail for get and post protocol.
        /// </summary>
        /// <returns>
        /// Returns Sso detail
        /// </returns>
        private static SSODetail AssignSsoDetailForGetAndPostProtocol(PublisherSso requestData)
        {
            var sso = Mapper.Map<PublisherSso, SSODetail>(requestData);
            sso.URLParameters = null;
            sso.AgentConfigFilePath = null;
            sso.SOAPFunctionName = null;
            sso.SOAPFunctionValue = null;
            sso.SOAPFunctionParams = null;
            sso.SOAPProxyClassFilePath = null;
            sso.SOAPProxyClassType = null;
            sso.SOAPUseMTOM = false;
            sso.OAuthScope = null;
            sso.OAuthUserName = null;
            sso.OAuthPassword = null;
            sso.JWTSecret = null;
            sso.JWTIssuer = null;
            return sso;
        }

        /// <summary>
        /// Adds the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="ssoDetail">The sso detail.</param>
        /// <returns>Return response as success if data save in db.</returns>
        private SavePublisherSsoResponse Add(PublisherSso requestData, SSODetail ssoDetail)
        {

            var response = new SavePublisherSsoResponse { Status = string.Empty };
            {
                var urlPrefixes = Mapper.Map<List<PublisherSsoUrlPrefix>, List<PublisherSSOURLPrefix>>(requestData.UrlPrefixes);
                if (_publisherSsoManagementUnitOfWork.SsoDetailRepository.IsPublisherSsoExist(requestData.Name))
                {
                    response.Status = ResponseStatus.AlreadyExist;
                }
                if (string.IsNullOrWhiteSpace(response.Status) && _publisherSsoManagementUnitOfWork.PublisherSsoUrlPrefixRepository.IsUrlPrefixExist(urlPrefixes))
                {
                    response.Status = ResponseStatus.AlreadyExist;
                }
                if (string.IsNullOrWhiteSpace(response.Status))
                {
                    _publisherSsoManagementUnitOfWork.SsoDetailRepository.Add(ssoDetail);
                    response.Status = ResponseStatus.Success;
                }
            }
            return response;
        }

        /// <summary>
        /// Updates the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return response with updated value and response status as success after successfully update value in db.</returns>
        private SavePublisherSsoResponse Update(PublisherSso requestData)
        {
            SSODetail sso = null;
            var isCompanyExists = false;
            var response = new SavePublisherSsoResponse { Status = string.Empty };
            if (requestData.IsSamlUpdated)
            {
                if (requestData.Id != null) response.Companies = _publisherSsoSamlProcessor.GetAffectedCompaniesList(requestData.Id.Value);
                if (response.Companies != null && response.Companies.Count > 0)
                {
                    isCompanyExists = true;
                }
                else
                {
                    sso = AssignSsoDetailForSamlProtocol(requestData);
                }
            }
            if (string.Equals(requestData.Protocol, PublisherSsoRequestProtocol.Soap, StringComparison.OrdinalIgnoreCase))
            {
                sso = AssignSsoDetailForSoapProtocol(requestData);
            }
            else if (string.Equals(requestData.Protocol, PublisherSsoRequestProtocol.Saml, StringComparison.OrdinalIgnoreCase))
            {
                if (requestData.IsSamlUpdated)
                {
                    if (requestData.Id != null) response.Companies = _publisherSsoSamlProcessor.GetAffectedCompaniesList(requestData.Id.Value);
                    if (response.Companies != null && response.Companies.Count > 0)
                    {
                        response.Status = ResponseStatus.Success;
                    }
                    else
                    {
                        sso = AssignSsoDetailForSamlProtocol(requestData);
                    }
                }
                else
                {
                    sso = AssignSsoDetailForSamlProtocol(requestData);
                }
            }
            else if (string.Equals(requestData.Protocol, PublisherSsoRequestProtocol.OAuthPasswordGrantSdu, StringComparison.OrdinalIgnoreCase) || string.Equals(requestData.Protocol, PublisherSsoRequestProtocol.OAuthPasswordGrantBju, StringComparison.OrdinalIgnoreCase) || string.Equals(requestData.Protocol, PublisherSsoRequestProtocol.OAuthClientCredential, StringComparison.OrdinalIgnoreCase))
            {
                sso = AssignSsoDetailForOAuthPasswordGrantMethod(requestData);
            }
            else if (string.Equals(requestData.Protocol, PublisherSsoRequestProtocol.JwtBju, StringComparison.OrdinalIgnoreCase) || string.Equals(requestData.Protocol, PublisherSsoRequestProtocol.Aes, StringComparison.OrdinalIgnoreCase))
            {
                sso = AssignSsoDetailForJwtBjuProtocol(requestData);
            }
            else
            {
                sso = AssignSsoDetailForGetAndPostProtocol(requestData);
            }
            if (!isCompanyExists)
            {
                SavePublisherSsoPrefix(requestData, response);
                if (string.IsNullOrWhiteSpace(response.Status))
                {
                    if (requestData.Id.HasValue && requestData.Id.Value > 0 && requestData.IsSamlUpdated)
                    {
                        _publisherSsoSamlProcessor.Delete(requestData.Id.Value);
                        if (string.Equals(requestData.Protocol, PublisherSsoRequestProtocol.Saml, StringComparison.OrdinalIgnoreCase) && requestData.SsoSamlDetail != null && requestData.SsoSamlDetail.Count > 0)
                        {
                            requestData.SsoSamlDetail.ForEach(x => x.Id = requestData.Id.Value);
                            _publisherSsoSamlProcessor.Save(requestData.SsoSamlDetail);
                        }
                    }
                    _publisherSsoManagementUnitOfWork.SsoDetailRepository.Edit(sso);
                    response.Status = ResponseStatus.Success;
                }
            }
            return response;
        }

        /// <summary>
        /// Saves the publisher sso prefix.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="response">The response.</param>
        private void SavePublisherSsoPrefix(PublisherSso requestData, SavePublisherSsoResponse response)
        {
            if (requestData.UrlPrefixes != null && requestData.UrlPrefixes.Count > 0)
            {
                var urlPrefixes = Mapper.Map<List<PublisherSsoUrlPrefix>, List<PublisherSSOURLPrefix>>(requestData.UrlPrefixes);
                if (_publisherSsoManagementUnitOfWork.PublisherSsoUrlPrefixRepository.IsUrlPrefixExist(urlPrefixes))
                {
                    response.Status = ResponseStatus.AlreadyExist;
                }
                else
                {
                    if (requestData.Id != null) _publisherSsoManagementUnitOfWork.PublisherSsoUrlPrefixRepository.Delete(requestData.Id.Value);
                    _publisherSsoManagementUnitOfWork.PublisherSsoUrlPrefixRepository.Add(urlPrefixes);
                }
            }
        }

        /// <summary>
        /// Assigns the sso detail for o authentication password grant method.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Sso detail
        /// </returns>
        private static SSODetail AssignSsoDetailForOAuthPasswordGrantMethod(PublisherSso requestData)
        {
            var sso = Mapper.Map<PublisherSso, SSODetail>(requestData);
            sso.SOAPFunctionName = null;
            sso.SOAPFunctionValue = null;
            sso.SOAPFunctionParams = null;
            sso.SOAPProxyClassType = null;
            if (string.Equals(requestData.Protocol, PublisherSsoRequestProtocol.OAuthPasswordGrantSdu, StringComparison.OrdinalIgnoreCase))
            {
                sso.SessionRequestSessionID = null;
            }
            sso.SOAPUseMTOM = false;
            sso.URLParameters = null;
            sso.AgentConfigFilePath = null;
            sso.SOAPFunctionParams = null;
            sso.SOAPProxyClassFilePath = null;
            sso.JWTSecret = null;
            sso.JWTIssuer = null;
            return sso;
        }

        /// <summary>
        /// Assigns the sso detail for Jwt Bju protocol.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns Sso detail</returns>
        private static SSODetail AssignSsoDetailForJwtBjuProtocol(PublisherSso requestData)
        {
            var sso = Mapper.Map<PublisherSso, SSODetail>(requestData);
            sso.SOAPFunctionName = null;
            sso.SOAPFunctionValue = null;
            sso.SOAPFunctionParams = null;
            sso.SOAPProxyClassType = null;
            sso.SOAPUseMTOM = false;
            sso.URLParameters = null;
            sso.AgentConfigFilePath = null;
            sso.SOAPFunctionParams = null;
            sso.SOAPProxyClassFilePath = null;
            sso.OAuthScope = null;
            sso.OAuthUserName = null;
            sso.OAuthPassword = null;
            return sso;
        }
        
        #endregion
    }
}
