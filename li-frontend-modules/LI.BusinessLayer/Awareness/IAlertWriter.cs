using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for Alert writer
    /// </summary>
    public interface IAlertWriter : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Processes the request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// response status
        /// </returns>
        string ProcessRequest(SaveAlertRequest request);

        #endregion
    }
}