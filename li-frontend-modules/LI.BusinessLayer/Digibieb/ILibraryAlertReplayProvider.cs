using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.SearchV2;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Library alert replay provider interface
    /// </summary>
    public interface ILibraryAlertReplayProvider : IBusinessBase
    {
        #region  Method

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns replay result 
        /// </returns>
        DigibiebBookshopResponse Execute(SearchRequest request);

        #endregion
    }
}
