using LI.Model.BusinessModel.Search.SpecialFeature;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Interface for the law conversion provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILawConversionProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the law conversion table.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Law conversion response
        /// </returns>
        LawConversionResponse GetLawConversionTable(LawConversionRequest request);

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the law conversions.
        /// </returns>
        Model.BusinessModel.Settings.LawConversionResponse GetLawConversions(int pageNumber, string searchText);

        /// <summary>
        /// Gets the law conversion by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the law conversion by identifier.</returns>
        Model.BusinessModel.Settings.LawConversion GetLawConversionById(int id);

        #endregion
    }
}
