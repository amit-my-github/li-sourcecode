using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using Newtonsoft.Json;
using System.Globalization;
using System.Net;
using ResponseStatus = LI.Core.Common.Constants.ResponseStatus;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Law conversion service client class
    /// </summary>
    public class LawConversionServiceClient : BusinessBase, ILawConversionServiceClient
    {
        #region Member variables

        /// <summary>
        /// The law conversion reader
        /// </summary>
        private readonly ILawConversionReader _lawConversionReader;

        /// <summary>
        /// The law conversion URL
        /// </summary>
        private const string LawConversionUrl = "/content/laws/law-conversion";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LawConversionServiceClient"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="lawConversionReader">The law conversion reader.</param>
        public LawConversionServiceClient(string subSiteCode, ILawConversionReader lawConversionReader)
        {
            _lawConversionReader = lawConversionReader;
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
            _lawConversionReader.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _lawConversionReader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the data by search number.
        /// </summary>
        /// <param name="searchNumber">The search number.</param>
        /// <returns>
        /// Returns Law conversion API response
        /// </returns>
        public LawConversionApiResponse GetDataBySearchNumber(string searchNumber)
        {
            if (!string.IsNullOrWhiteSpace(searchNumber))
            {
                var requestUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.CrabServiceBaseUrl, SubSiteCode).TrimEnd('/') + LawConversionUrl + "?q=" + searchNumber.ToUrlEncode();
                var response = _lawConversionReader.Execute(requestUrl, WebRequestMethods.Http.Get);
                if (response != null && !string.IsNullOrWhiteSpace(response.Data) && response.Status == HttpStatusCode.OK)
                {
                    var data = JsonConvert.DeserializeObject<LawConversionApiResponse>(response.Data);
                    return data;
                }
            }
            return null;
        }

        /// <summary>
        /// Imports the specified law conversion import request.
        /// </summary>
        /// <param name="lawConversionImportJsonRequest">The law conversion import json request.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public string Import(string lawConversionImportJsonRequest)
        {
            if (!string.IsNullOrWhiteSpace(lawConversionImportJsonRequest))
            {
                var requestUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.CrabServiceBaseUrl, SubSiteCode).TrimEnd('/') + LawConversionUrl;
                return _lawConversionReader.Import(lawConversionImportJsonRequest, requestUrl);
            }
            return null;
        }

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the law conversions.
        /// </returns>
        public LawConversionApiResponse GetLawConversions(int pageNumber, string searchText)
        {
            const int rows = ConfigurationParameter.PageSizeForAdminModule;
            searchText = !string.IsNullOrWhiteSpace(searchText) ? searchText.Trim() : string.Empty;
            var requestUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.CrabServiceBaseUrl, SubSiteCode).TrimEnd('/') + LawConversionUrl + "?q="+ searchText.ToUrlEncode() +"&page=" + pageNumber.ToString(CultureInfo.InvariantCulture).ToUrlEncode() + "&rows=" + rows.ToString(CultureInfo.InvariantCulture).ToUrlEncode() + "&wildcard=true";
            var response = _lawConversionReader.Execute(requestUrl, WebRequestMethods.Http.Get);
            if (response != null && !string.IsNullOrWhiteSpace(response.Data) && response.Status == HttpStatusCode.OK)
            {
                var data = JsonConvert.DeserializeObject<LawConversionApiResponse>(response.Data);
                return data;
            }
            return null;
        }

        /// <summary>
        /// Gets the law conversion by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the law conversion by identifier.
        /// </returns>
        public LawConversionApiResponse GetLawConversionById(int id)
        {
            var requestUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.CrabServiceBaseUrl, SubSiteCode).TrimEnd('/') + LawConversionUrl + $"/{id.ToString(CultureInfo.InvariantCulture).ToUrlEncode()}";
            var response = _lawConversionReader.Execute(requestUrl, WebRequestMethods.Http.Get);
            if (response != null && !string.IsNullOrWhiteSpace(response.Data) && response.Status == HttpStatusCode.OK)
            {
                var data = JsonConvert.DeserializeObject<LawConversionApiResponse>(response.Data);
                return data;
            }
            return null;
        }

        /// <summary>
        /// Deletes the specified law conversion.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        public string DeleteLawConversion(int id)
        {
            var requestUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.CrabServiceBaseUrl, SubSiteCode).TrimEnd('/') + LawConversionUrl + $"/{id.ToString(CultureInfo.InvariantCulture).ToUrlEncode()}";
            var response = _lawConversionReader.Execute(requestUrl, "DELETE");
            var status = ResponseStatus.Failure;
            if (response != null && (response.Status == HttpStatusCode.OK || response.Status == HttpStatusCode.NoContent))
            {
                status = ResponseStatus.Success;
            }
            return status;
        }

        /// <summary>
        /// Exports the law conversions.
        /// </summary>
        /// <returns>
        /// Returns the redirect URL.
        /// </returns>
        public string Export()
        {
            var requestUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.CrabServiceBaseUrl, SubSiteCode).TrimEnd('/') + LawConversionUrl + "/export";
            var response = _lawConversionReader.Execute(requestUrl, WebRequestMethods.Http.Post);
            return response != null && !string.IsNullOrWhiteSpace(response.LocationHeader) ? response.LocationHeader : string.Empty;
        }

        #endregion
    }
}
