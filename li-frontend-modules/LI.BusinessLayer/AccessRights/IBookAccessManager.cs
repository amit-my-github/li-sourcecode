using LI.Model.BusinessModel.Settings;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the book Access Manager.
    /// </summary>
    public interface IBookAccessManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Applies the book access.
        /// </summary>
        /// <param name="batchJobRunData">The batch job run data.</param>
        /// <returns>
        /// Returns response
        /// </returns>
        string ApplyBookAccess(BatchJobRunData batchJobRunData);

        #endregion
    }
}