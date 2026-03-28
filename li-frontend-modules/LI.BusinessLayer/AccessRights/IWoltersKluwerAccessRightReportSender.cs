using LI.BusinessLayer.AccessRights.Data;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Wolters kluwer access-rights notification sender
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IWoltersKluwerAccessRightReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the specified access right deviation data.
        /// </summary>
        /// <param name="accessRightDeviationData">The access right deviation data.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return report email sent status
        /// </returns>
        string Send(ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest request);

        #endregion
    }
}