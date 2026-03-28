using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Sso;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Publisher sso provider class
    /// </summary>
    public class PublisherSsoProvider : BusinessBase, IPublisherSsoProvider
    {
        #region Member variables

        /// <summary>
        /// The company sso repository
        /// </summary>
        private readonly ICompanySsoRepository _companySsoRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companySsoRepository">The company sso repository.</param>
        public PublisherSsoProvider(string subSiteCode, ICompanySsoRepository companySsoRepository)
        {
            _companySsoRepository = companySsoRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns publisher sso details
        /// </returns>
        public ICollection<PublisherSsoResponse> GetSso(int companyId)
        {
            _companySsoRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var kluwerSsoDetailsId = Configuration.ApplicationConfigurationManager.GetKey<long>(ConfigKeys.KluwerSsoDetailsId, SubSiteCode);
            var publisherSsoDetails = _companySsoRepository.GetSso(companyId);
            var publisherSso = ParsePublisherSsoData(publisherSsoDetails);
            foreach (var publisherSsoResponse in publisherSso)
            {
                publisherSsoResponse.IsVisibleSamlAddOption = string.Equals(publisherSsoResponse.Protocol, PublisherSsoRequestProtocol.Saml, StringComparison.Ordinal) && publisherSsoResponse.IsEnableForCompany;
                publisherSsoResponse.IsVisibleSubscriptionOption = !string.IsNullOrWhiteSpace(publisherSsoResponse.SessionRequestVariable) && publisherSsoResponse.SsoId == kluwerSsoDetailsId;
                if (!string.IsNullOrWhiteSpace(publisherSsoResponse.SessionRequestUrl) && (string.Equals(publisherSsoResponse.Protocol, PublisherSsoRequestProtocol.HttpGet, StringComparison.Ordinal) || string.Equals(publisherSsoResponse.Protocol, PublisherSsoRequestProtocol.HttpPost, StringComparison.Ordinal)))
                {
                    var ssoCompanyIdParameterRegex = new Regex(PublisherSsoParameter.CompanyIdRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                    publisherSsoResponse.IsShowMessage = ssoCompanyIdParameterRegex.IsMatch(publisherSsoResponse.SessionRequestUrl);
                }
            }
            return publisherSso;
        }

        /// <summary>
        /// Gets the IsSessionVariableExits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="requestVariable">The company identifier.</param>
        /// <returns>
        /// Returns publisher sso details
        /// </returns>
        public bool IsSessionVariableExits(int companyId, string requestVariable)
        {
            _companySsoRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var sessionVariableDetails = _companySsoRepository.GetSessionRequestVariableByCompanyId(companyId);
            var variableDetails = ParseVariableData(sessionVariableDetails);
            foreach (var publisherSsoResponse in variableDetails)
            {
                if (string.Compare(requestVariable, publisherSsoResponse.SessionRequestVariable, StringComparison.Ordinal) == 0)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Parses the publisher sso data.
        /// </summary>
        /// <param name="publisherSsoDetails">The publisher sso details.</param>
        /// <returns>
        /// Returns publisher sso details
        /// </returns>
        private static List<PublisherSsoResponse> ParsePublisherSsoData(DataSet publisherSsoDetails)
        {
            var publisherSsoResponse = new List<PublisherSsoResponse>();
            if (publisherSsoDetails.Tables.Count > 0 && publisherSsoDetails.Tables[0].Rows.Count > 0)
            {
                publisherSsoResponse.AddRange(publisherSsoDetails.Tables[0].Rows.Cast<DataRow>().Select(dataRow => new PublisherSsoResponse
                {
                    SsoId = dataRow.Field<long>("Id"),
                    Name = dataRow.Field<string>("Name"),
                    Protocol = dataRow.Field<string>("Protocol"),
                    IsEnableForCompany = dataRow["CompanyId"] != DBNull.Value,
                    SessionRequestUrl = dataRow.Field<string>("SessionRequestURL"),
                    IsEnable = dataRow.Field<bool>("Enabled"),
                    SessionRequestVariable = dataRow.Field<string>("SessionRequestVariable"),
                }));
            }
            return publisherSsoResponse;
        }
        /// <summary>
        /// Parses the publisher sso data.
        /// </summary>
        /// <param name="variableSsoDetails">The publisher sso details.</param>
        /// <returns>
        /// Returns publisher sso details
        /// </returns>
        private static List<PublisherSsoResponse> ParseVariableData(DataSet variableSsoDetails)
        {
            var publisherSsoResponse = new List<PublisherSsoResponse>();
            if (variableSsoDetails.Tables.Count > 0 && variableSsoDetails.Tables[0].Rows.Count > 0)
            {
                publisherSsoResponse.AddRange(variableSsoDetails.Tables[0].Rows.Cast<DataRow>().Select(dataRow => new PublisherSsoResponse
                {
                    SessionRequestVariable = dataRow.Field<string>("SessionRequestVariable"),
                }));
            }
            return publisherSsoResponse;
        }

        #endregion

    }
}
