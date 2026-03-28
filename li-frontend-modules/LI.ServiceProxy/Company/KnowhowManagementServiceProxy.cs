using System.Collections.Generic;
using System.Globalization;
using LI.Model.BusinessModel.Company;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Knowhow management service proxy class
    /// </summary>
    public class KnowhowManagementServiceProxy : ServiceProxyBase, IKnowhowManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowhowManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public KnowhowManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Company/KnowhowManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the registration data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of registration data
        /// </returns>
        public List<SyncProgramRegistrationData> GetRegistrationData(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<List<SyncProgramRegistrationData>>("GetRegistrationData", queryParam);
        }

        /// <summary>
        /// Deletes the knowhow by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string DeleteKnowhowByCompanyId(int companyId)
        {
            return MakeRequest<string, int>("DeleteKnowhowByCompanyId", ServiceRequestType.Post, companyId);
        }

        /// <summary>
        /// Saves the knowhow details.
        /// </summary>
        /// <param name="knowhowData">The knowhow data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string Save(KnowhowRequest knowhowData)
        {
            return MakeRequest<string, KnowhowRequest>("Save", ServiceRequestType.Post, knowhowData);
        }

        /// <summary>
        /// Gets the knowhow details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns knowhow details response
        /// </returns>
        public KnowhowResponse GetKnowhowDetailsByCompanyId(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<KnowhowResponse>("GetKnowhowDetailsByCompanyId", queryParam);
        }

        /// <summary>
        /// Sends the knowhow mail.
        /// </summary>
        /// <param name="mailDetails">The mail details.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SendKnowhowMail(KnowhowMailDetails mailDetails)
        {
           return MakeRequest<string, KnowhowMailDetails>("SendKnowhowMail", ServiceRequestType.Post, mailDetails);
        }

        #endregion
    }
}