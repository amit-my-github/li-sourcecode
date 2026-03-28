using LI.Model.BusinessModel.SearchV2.Profile;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Search.Profile
{
    /// <summary>
    /// Interface for the profile parser.
    /// </summary>
    public interface IParser :IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns profile data</returns>
        ProfileData Parse(ExtendedResult request);

        #endregion
    }
}
