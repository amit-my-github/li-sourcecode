using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Settings
{
    /// <summary>
    /// Law conversion service proxy class
    /// </summary>
    public class LawConversionServiceProxy : ServiceProxyBase, ILawConversionServiceProxy
    {
        #region Constructors & Finalizers        
        /// <summary>
        /// Initializes a new instance of the <see cref="LawConversionServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public LawConversionServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Settings/LawConversion/";
            SubSiteCode = siteCode;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Imports the specified law conversion excel data.
        /// </summary>
        /// <param name="lawConversionExcelData">The law conversion excel data.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public string Import(ICollection<LawConversionExcelData> lawConversionExcelData)
        {
            return MakeRequest<string, ICollection<LawConversionExcelData>>("Import", ServiceRequestType.Post, lawConversionExcelData);
        }

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the law conversions.
        /// </returns>
        public LawConversionResponse GetLawConversions(int pageNumber, string searchText)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"pageNumber", pageNumber.ToString(CultureInfo.InvariantCulture)},
                {"searchText", searchText}
            };
            return GetRequest<LawConversionResponse>("GetLawConversions", queryParam);
        }

        /// <summary>
        /// Gets the law conversion by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the law conversion by identifier.
        /// </returns>
        public LawConversion GetLawConversionById(int id)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"id", id.ToString(CultureInfo.InvariantCulture) }
            };
            return GetRequest<LawConversion>("GetLawConversionById", queryParam);
        }

        /// <summary>
        /// Updates the law conversion.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public string UpdateLawConversion(SaveLawConversionRequest request)
        {
            return MakeRequest<string, SaveLawConversionRequest>("UpdateLawConversion", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Deletes the law conversion.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public string DeleteLawConversion(int id)
        {
            return MakeRequest<string, int>("DeleteLawConversion", ServiceRequestType.Post, id);
        }

        /// <summary>
        /// Exports this instance.
        /// </summary>
        /// <returns>
        /// Returns the redirect url.
        /// </returns>
        public string Export()
        {
            return GetRequest<string>("Export", null);
        }

        #endregion
    }
}
