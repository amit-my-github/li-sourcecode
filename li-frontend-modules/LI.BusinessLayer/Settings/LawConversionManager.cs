using AutoMapper;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Settings;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Law conversion manager class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBatchJobManager" />
    public class LawConversionManager : BusinessBase, ILawConversionManager
    {
        #region Member variables

        /// <summary>
        /// The law conversion service client
        /// </summary>
        private readonly ILawConversionServiceClient _lawConversionServiceClient;

        #endregion

        #region Constructors & Finalizers    

        /// <summary>
        /// Initializes a new instance of the <see cref="LawConversionManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="lawConversionServiceClient">The law conversion service client.</param>
        public LawConversionManager(string subSiteCode, ILawConversionServiceClient lawConversionServiceClient)
        {
            _lawConversionServiceClient = lawConversionServiceClient;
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
            _lawConversionServiceClient.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _lawConversionServiceClient.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Imports the specified law conversion excel data.
        /// </summary>
        /// <param name="lawConversionExcelData">The law conversion excel data.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public string Import(ICollection<LawConversionExcelData> lawConversionExcelData)
        {
            var status = ResponseStatus.Failure;
            if (lawConversionExcelData.HasItem())
            {
                var lawConversionData = Mapper.Map<ICollection<LawConversionExcelData>, ICollection<LawConversionImportEntry>>(lawConversionExcelData);
                var data = new LawConversionImportData();
                data.Entries.AddRange(lawConversionData);
                var jsonObject = JsonConvert.SerializeObject(data);
                status = _lawConversionServiceClient.Import(jsonObject);
            }
            return status;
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
            var status = ResponseStatus.Failure;
            if (request != null)
            {
                var lawConversionData = Mapper.Map<SaveLawConversionRequest, LawConversionImportEntry>(request);
                var data = new LawConversionImportData();
                data.Entries.Add(lawConversionData);
                var jsonObject = JsonConvert.SerializeObject(data);
                status = _lawConversionServiceClient.Import(jsonObject);
            }
            return status;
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
            return _lawConversionServiceClient.DeleteLawConversion(id);
        }

        /// <summary>
        /// Exports this instance.
        /// </summary>
        /// <returns>
        /// Returns the redirect url.
        /// </returns>
        public string Export()
        {
            return _lawConversionServiceClient.Export();
        }

        #endregion
    }
}
