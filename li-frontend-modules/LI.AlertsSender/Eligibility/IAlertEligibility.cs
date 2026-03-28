using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using System;

namespace LI.AlertsSender.Eligibility
{
    /// <summary>
    /// Interface for the interval.
    /// </summary>
    public interface IAlertEligibility
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified alert is alert eligible for processing.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="userInfo">The user information.</param>
        /// <param name="currentDate">The current date.</param>
        /// <returns>Returns true if eligible; otherwise false.</returns>
        bool IsAlertEligible(Alert alertInfo, AppUserDTO userInfo, DateTime currentDate);

        #endregion
    }
}
