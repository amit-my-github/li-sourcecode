using LI.Model.BusinessModel.AccessRights;

namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Interface for the digibieb book license extender.
    /// </summary>
    public interface IDigibiebBookLicenseExtender : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Saves the order.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string Extend(SaveCompanyAccessRightRequest requestData);

        #endregion
    }
}