using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for the open access book management.
    /// </summary>
    public interface IOpenAccessBookManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status as success if open access book deleted otherwise not found.
        /// </returns>
        string Delete(OpenAccessBookDeleteRequest request);

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        string Save(SaveOpenAccessBookRequest request);

        #endregion
    }
}
