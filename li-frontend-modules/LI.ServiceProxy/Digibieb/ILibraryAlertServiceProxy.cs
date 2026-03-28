using LI.Model.BusinessModel.Digibieb;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.ServiceProxy.Digibieb
{

    /// <summary>
    /// Interface for the library alert service proxy.
    /// </summary>
    public interface ILibraryAlertServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Replays the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns search response</returns>
        DigibiebBookshopResponse ReplayAlert(SearchRequest request);

        /// <summary>
        /// Executes the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        DigibiebBookshopResponse ExecuteAlert(SearchRequest request);

        #endregion
    }
}