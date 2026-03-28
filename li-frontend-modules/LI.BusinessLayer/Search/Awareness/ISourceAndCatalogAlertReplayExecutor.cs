using LI.Model.BusinessModel.Search;

namespace LI.BusinessLayer.Search.Awareness
{
    /// <summary>
    /// Interface for the source and catalog alert replay executor.
    /// </summary>
    public interface ISourceAndCatalogAlertReplayExecutor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns result of replay</returns>
        SourceAndCatalogAlertReplayResponse Execute(SourceAndCatalogAlertReplayRequest request);

        #endregion
    }
}
