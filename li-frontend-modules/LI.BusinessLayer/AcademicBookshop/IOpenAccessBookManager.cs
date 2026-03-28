using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.BusinessLayer.AcademicBookshop
{

    /// <summary>
    /// Open Access Book Manager Interface
    /// </summary>
    public interface IOpenAccessBookManager: IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the open access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns response status</returns>
        string AddOpenAccess(ProductRequest request);

        /// <summary>
        /// Gets the open access status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>Returns status of free product</returns>
        string GetOpenAccessStatus(int userId, string productId);

        #endregion
    }
}