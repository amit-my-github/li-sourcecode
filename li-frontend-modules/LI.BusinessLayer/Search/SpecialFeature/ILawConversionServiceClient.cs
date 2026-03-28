using LI.BusinessLayer.Search.Data;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Interface for the law conversion service client.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILawConversionServiceClient : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the data by search number.
        /// </summary>
        /// <param name="searchNumber">The search number.</param>
        /// <returns>
        /// Returns Law conversion API response
        /// </returns>
        LawConversionApiResponse GetDataBySearchNumber(string searchNumber);

        /// <summary>
        /// Imports the specified law conversion import request.
        /// </summary>
        /// <param name="lawConversionImportJsonRequest">The law conversion import json request.</param>
        /// <returns>Returns the status</returns>
        string Import(string lawConversionImportJsonRequest);

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the law conversions.
        /// </returns>
        LawConversionApiResponse GetLawConversions(int pageNumber, string searchText);

        /// <summary>
        /// Gets the law conversion by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the law conversion by identifier.</returns>
        LawConversionApiResponse GetLawConversionById(int id);

        /// <summary>
        /// Deletes the specified law conversion.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the status.</returns>
        string DeleteLawConversion(int id);

        /// <summary>
        /// Exports this instance.
        /// </summary>
        /// <returns>Returns the redirect URL.</returns>
        string Export();

        #endregion
    }
}
