using LI.BusinessLayer.Search.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature client class
    /// </summary>
    /// <seealso cref="ISpecialFeatureClient" />
    public class SpecialFeatureClient : BusinessBase, ISpecialFeatureClient
    {

        #region Member variables

        private readonly ISpecialFeatureReader _specialFeatureReader;

        /// <summary>
        /// The special feature empty response
        /// </summary>
        private const string SpecialFeatureEmptyResponse = "{}";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureClient" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="specialFeatureReader">The special feature reader.</param>
        public SpecialFeatureClient(string subSiteCode, ISpecialFeatureReader specialFeatureReader)
        {
            _specialFeatureReader = specialFeatureReader;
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
            _specialFeatureReader.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _specialFeatureReader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="postContent">Content of the post.</param>
        /// <returns>Returns new special features.</returns>
        public Dictionary<string, ICollection<SpecialFeatureReferenceResponse>> GetSpecialFeatures(string requestUrl, SpecialFeatureLookupContent postContent)
        {
            var specialFeatures = new Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>();
            if (!string.IsNullOrWhiteSpace(requestUrl) && postContent != null)
            {
                var response = _specialFeatureReader.DownloadData(requestUrl, postContent);
                if (!string.IsNullOrWhiteSpace(response) && !string.Equals(SpecialFeatureEmptyResponse, response, StringComparison.OrdinalIgnoreCase))
                {
                    specialFeatures = ParseJson(response);
                }
            }
            return specialFeatures;
        }

        /// <summary>
        /// Parses the json.
        /// </summary>
        /// <param name="jsonString">The json string.</param>
        /// <returns>Returns special feature reference response object.</returns>
        private static Dictionary<string, ICollection<SpecialFeatureReferenceResponse>> ParseJson(string jsonString)
        {
            return JsonConvert.DeserializeObject<Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>>(jsonString);
        }

        #endregion
    }
}