using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Interface for the law conversion manager.
    /// </summary>
    public interface ILawConversionManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Imports the specified law conversion excel data.
        /// </summary>
        /// <param name="lawConversionExcelData">The law conversion excel data.</param>
        /// <returns>Returns the status</returns>
        string Import(ICollection<LawConversionExcelData> lawConversionExcelData);

        /// <summary>
        /// Updates the law conversion.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the status</returns>
        string UpdateLawConversion(SaveLawConversionRequest request);

        /// <summary>
        /// Deletes the specified law conversion.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the status.</returns>
        string DeleteLawConversion(int id);

        /// <summary>
        /// Exports this instance.
        /// </summary>
        /// <returns>Returns the redirect url.</returns>
        string Export();

        #endregion
    }
}
