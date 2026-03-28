using LI.Model.BusinessModel.Documents;
namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the fallback setting management.
    /// </summary>
    public interface IFallbackSettingManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Deletes the fallback for specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns status as success if fallback deleted otherwise not found.</returns>
        string Delete(long id, int userId);

        /// <summary>
        /// Saves the specified fallback settings.
        /// </summary>
        /// <param name="fallbackSetting">The fallback setting.</param>
        /// <returns>Returns status as success if fallback inserted in db otherwise invalid.</returns>
        string Save(FallbackSetting fallbackSetting);

        #endregion
    }
}
