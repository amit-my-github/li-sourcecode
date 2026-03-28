using LI.Model.BusinessModel.Awareness;
using System;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Interface for the email header.
    /// </summary>
    public interface IEmailHeader
    {
        #region Methods

        /// <summary>
        /// Constructs the email header.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="lastAlertCheckDate">The last alert check date.</param>
        /// <param name="headerCriteria">The header criteria.</param>
        /// <param name="isCollection">if set to true it is collection otherwise not.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns header content
        /// </returns>
        string ConstructHeader(Alert alertInfo, DateTime? lastAlertCheckDate, string headerCriteria, bool isCollection, string uiCultureCode);

        #endregion
    }
}