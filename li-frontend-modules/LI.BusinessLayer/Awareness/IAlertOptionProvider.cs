using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for alert option provider
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAlertOptionProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the alert option.
        /// </summary>
        /// <param name="alertOptionRequest">The alert option request.</param>
        /// <returns>
        /// Returns alert option response
        /// </returns>
        AlertOptionResponse GetAlertOption(AlertOptionRequest alertOptionRequest);

        #endregion
    }
}
