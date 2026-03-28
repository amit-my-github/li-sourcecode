using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the access code sub site mapping management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAccessCodeSubSiteMappingManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the paid access code sub site mapping details.
        /// </summary>
        /// <param name="filterOption">The filter option.</param>
        /// <param name="filterText">The filter text.</param>
        /// <returns>
        /// Returns paid access code sub-site mapping details.
        /// </returns>
        ICollection<AccessCodeSubSiteMappingDetail> GetPaidAccessCodeSubSiteMappingDetails(string filterOption, string filterText);

        /// <summary>
        /// Gets the publisher name for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns publisher name list.
        /// </returns>
        ICollection<string> GetPublisherNameForAutoComplete(string prefix);

        /// <summary>
        /// Gets the display codes for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns display code list.
        /// </returns>
        ICollection<string> GetDisplayCodesForAutoComplete(string prefix);

        /// <summary>
        /// Gets the access code for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns access code list.
        /// </returns>
        ICollection<string> GetAccessCodeForAutoComplete(string prefix);

        /// <summary>
        /// Saves the specified access code sub site mapping request.
        /// </summary>
        /// <param name="accessCodeSubSiteMappingRequest">The access code sub site mapping request.</param>
        /// <returns>Returns status of operation.</returns>
        string Save(AccessCodeSubSiteMappingRequest accessCodeSubSiteMappingRequest);

        #endregion
    }
}
