using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;

namespace LI.ServiceProxy.Settings
{
    /// <summary>
    /// Interface for law conversion service proxy.
    /// </summary>
    public interface ILawConversionServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Imports the specified law conversion excel data.
        /// </summary>
        /// <param name="lawConversionExcelData">The law conversion excel data.</param>
        /// <returns>Returns the status</returns>
        string Import(ICollection<LawConversionExcelData> lawConversionExcelData);

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the law conversions.
        /// </returns>
        LawConversionResponse GetLawConversions(int pageNumber, string searchText);

        /// <summary>
        /// Gets the law conversion by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the law conversion by identifier.</returns>
        LawConversion GetLawConversionById(int id);

        /// <summary>
        /// Updates the law conversion.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the status</returns>
        string UpdateLawConversion(SaveLawConversionRequest request);

        /// <summary>
        /// Deletes the law conversion.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the status</returns>
        string DeleteLawConversion(int id);

        /// <summary>
        /// Exports this instance.
        /// </summary>
        /// <returns>Returns the redirect url.</returns>
        string Export();

        #endregion
    }
}
