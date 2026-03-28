using LI.BusinessLayer.Search.Data;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature client interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISpecialFeatureClient : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets new special features.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="postContent">Content of the post.</param>
        /// <returns>Returns new special features.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        Dictionary<string, ICollection<SpecialFeatureReferenceResponse>> GetSpecialFeatures(string requestUrl, SpecialFeatureLookupContent postContent);

        #endregion
    }
}