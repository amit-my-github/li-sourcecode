using LI.BusinessLayer.AccessCode.Data;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Interface for the internal knowhow access configuration reader.
    /// </summary>
    public interface IInternalKnowhowAccessConfigReader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Internal knowhow access data
        /// </returns>
        InternalKnowhowAccessCache GetConfiguration(int companyId);

        #endregion

    }
}
