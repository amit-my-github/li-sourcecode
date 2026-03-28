using LI.Core.Common.Constants;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using StructureMap;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.Web.Core.Validators
{
    /// <summary>
    /// Publisher sso validations class
    /// </summary>
    public class PublisherSsoValidator : IPublisherSsoValidator
    {
        #region Member variables

        /// <summary>
        /// The saml management service proxy
        /// </summary>
        private ISsoSamlManagementServiceProxy _samlManagementServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the saml management service proxy.
        /// </summary>
        /// <value>
        /// The saml management service proxy.
        /// </value>
        public ISsoSamlManagementServiceProxy SamlManagementServiceProxy
        {
            get
            {
                return _samlManagementServiceProxy ?? (_samlManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ISsoSamlManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            }
            set { _samlManagementServiceProxy = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified model is valid.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Returns true if model data is valid; otherwise false.
        /// </returns>
        public bool IsValid(SavePublisherSsoViewModel model)
        {
            return IsValidSavePublisherSsoForHttpGetPost(model) || IsValidSavePublisherSsoForSoap(model) || IsValidSavePublisherSsoForSaml(model) || IsValidSavePublisherSsoForOAuthClientCredential(model) || IsValidSavePublisherSsoForOAuthPasswordGrant(model) || IsValidSavePublisherSsoForJwtBju(model) || IsValidSavePublisherSsoForAes(model);
        }

        /// <summary>
        ///  Determines whether is valid save publisher sso for http get and http post.
        /// </summary>
        /// <param name="model">The save publisher sso view model.</param>
        /// <returns>
        /// Returns true if model is not empty and protocol is http get or http post otherwise false.
        /// </returns>
        private static bool IsValidSavePublisherSsoForHttpGetPost(SavePublisherSsoViewModel model)
        {
            var isValid = false;
            if (model != null && (model.Protocol.Equals(PublisherSsoRequestProtocol.HttpGet) || model.Protocol.Equals(PublisherSsoRequestProtocol.HttpPost)))
            {
                isValid = (!string.IsNullOrWhiteSpace(model.SessionRequestUrl) && !string.IsNullOrWhiteSpace(model.SessionRequestId));
            }
            return isValid;
        }

        /// <summary>
        /// Determines whether is valid save publisher sso for SOAP.
        /// </summary>
        /// <param name="model">The save publisher sso view model.</param>
        /// <returns>
        /// Returns true if model is not empty and protocol is soap otherwise false.
        /// </returns>
        private static bool IsValidSavePublisherSsoForSoap(SavePublisherSsoViewModel model)
        {
            var isValid = false;
            if (model != null && model.Protocol.Equals(PublisherSsoRequestProtocol.Soap))
            {
                isValid = (!string.IsNullOrWhiteSpace(model.SessionRequestUrl) && !string.IsNullOrWhiteSpace(model.SoapFunctionName) && !string.IsNullOrWhiteSpace(model.SoapFunctionParameters) && !string.IsNullOrWhiteSpace(model.SoapProxyClassType) && !string.IsNullOrWhiteSpace(model.SessionRequestId));
            }
            return isValid;
        }

        /// <summary>
        /// Determines whether is valid save publisher sso for saml.
        /// </summary>
        /// <param name="model">The save publisher sso view model.</param>
        /// <returns>
        /// Returns true if model is not empty and protocol is saml otherwise false.
        /// </returns>
        private static bool IsValidSavePublisherSsoForSaml(SavePublisherSsoViewModel model)
        {
            var isValid = false;
            if (model != null && model.Protocol.Equals(PublisherSsoRequestProtocol.Saml))
            {
                isValid = (!string.IsNullOrWhiteSpace(model.UrlParameters) && !string.IsNullOrWhiteSpace(model.AgentConfigFilePath) && model.SsoSamlDetail.Count > 0);
            }
            return isValid;
        }

        /// <summary>
        /// Determines whether is valid saml parameter value or not.
        /// </summary>
        /// <param name="samlParameterValue">The saml parameter value.</param>
        /// <returns>
        /// Return true if saml value is valid otherwise false.
        /// </returns>
        public bool IsValidSamlParameterValue(string samlParameterValue)
        {
            var trueValuesCount = 0;
            var isValidSamlValue = false;
            if (samlParameterValue != null)
            {
                var matchedValues = Regex.Matches(samlParameterValue, SamlData.SingleValueRegexPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                {
                    var totalCount = matchedValues.Count;
                    foreach (var dataFormat in from Match matchValue in matchedValues select matchValue.Value.Trim())
                    {
                        if (string.Equals(dataFormat, SamlData.UserEmailDomain, StringComparison.OrdinalIgnoreCase))
                        {
                            trueValuesCount = trueValuesCount + 1;
                        }
                        else if (string.Equals(dataFormat, SamlData.CompanySsoId, StringComparison.OrdinalIgnoreCase))
                        {
                            trueValuesCount = trueValuesCount + 1;
                        }
                        else if (string.Equals(dataFormat, SamlData.UserGuid, StringComparison.OrdinalIgnoreCase))
                        {
                            trueValuesCount = trueValuesCount + 1;
                        }
                        else if (dataFormat.StartsWith("{$dbfield.", StringComparison.OrdinalIgnoreCase))
                        {
                            var mtchValue = Regex.Match(dataFormat, SamlData.DbFieldRegexPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                            if (mtchValue.Length > 0)
                            {
                                var tableName = mtchValue.Groups["TableName"].Value;
                                var fieldName = mtchValue.Groups["FieldName"].Value;
                                var isValid = SamlManagementServiceProxy.ValidateSamlValue(tableName, fieldName);
                                if (isValid)
                                {
                                    trueValuesCount = trueValuesCount + 1;
                                }
                            }
                        }
                        else if (Regex.IsMatch(dataFormat, SamlData.LiteralRegexPattern, RegexOptions.None, TimeSpan.FromSeconds(60)))
                        {
                            trueValuesCount = trueValuesCount + 1;
                        }
                    }
                    isValidSamlValue = totalCount == trueValuesCount;
                }
                if (trueValuesCount == 0)
                {
                    isValidSamlValue = false;
                }
            }
            return isValidSamlValue;
        }

        /// <summary>
        /// Determines whether is valid save publisher sso for o authentication password grant the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        ///   true ,if is valid save publisher sso for o authentication password grant the specified model, otherwise, false.
        /// </returns>
        private static bool IsValidSavePublisherSsoForOAuthPasswordGrant(SavePublisherSsoViewModel model)
        {
            var isValid = false;
            if (model != null && (string.Equals(model.Protocol, PublisherSsoRequestProtocol.OAuthPasswordGrantSdu, StringComparison.OrdinalIgnoreCase) || string.Equals(model.Protocol, PublisherSsoRequestProtocol.OAuthPasswordGrantBju, StringComparison.OrdinalIgnoreCase)))
            {
                isValid = (!string.IsNullOrWhiteSpace(model.SessionRequestUrl) && !string.IsNullOrWhiteSpace(model.OAuthScope) && !string.IsNullOrWhiteSpace(model.OAuthUserName) && !string.IsNullOrWhiteSpace(model.OAuthPassword));
            }
            return isValid;
        }

        /// <summary>
        /// Determines whether is valid save publisher sso for o authentication client credential the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        ///   true, if is valid save publisher sso for o authentication client credential the specified model, otherwise,false .
        /// </returns>
        private static bool IsValidSavePublisherSsoForOAuthClientCredential(SavePublisherSsoViewModel model)
        {
            var isValid = false;
            if (model != null && string.Equals(model.Protocol, PublisherSsoRequestProtocol.OAuthClientCredential, StringComparison.OrdinalIgnoreCase))
            {
                isValid = !string.IsNullOrWhiteSpace(model.SessionRequestUrl) && !string.IsNullOrWhiteSpace(model.OAuthUserName) && !string.IsNullOrWhiteSpace(model.OAuthPassword) && !string.IsNullOrWhiteSpace(model.SessionRequestId);
            }
            return isValid;
        }

        /// <summary>
        /// Determines whether is valid save publisher sso for JwtBju the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        ///   Returns true  if is valid save publisher sso for JwtBju the specified model otherwise false.
        /// </returns>
        private static bool IsValidSavePublisherSsoForJwtBju(SavePublisherSsoViewModel model)
        {
            var isValid = false;
            if (model != null && string.Equals(model.Protocol, PublisherSsoRequestProtocol.JwtBju, StringComparison.OrdinalIgnoreCase))
            {
                isValid = (!string.IsNullOrWhiteSpace(model.JwtSecret) && !string.IsNullOrWhiteSpace(model.JwtIssuer));
            }
            return isValid;
        }

        /// <summary>
        /// Determines whether is valid save publisher sso for aes the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        ///  Return true if is valid save publisher sso for aes for the specified model otherwise,false.
        /// </returns>
        private static bool IsValidSavePublisherSsoForAes(SavePublisherSsoViewModel model)
        {
            var isValid = false;
            if (model != null && string.Equals(model.Protocol, PublisherSsoRequestProtocol.Aes, StringComparison.OrdinalIgnoreCase))
            {
                isValid = !string.IsNullOrWhiteSpace(model.JwtSecret) && !string.IsNullOrWhiteSpace(model.JwtIssuer);
            }
            return isValid;
        }

        #endregion
    }
}
