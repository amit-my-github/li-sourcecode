using LI.BusinessLayer.Search.Data;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Interface for the law conversion reader.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILawConversionReader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Imports the specified law conversion import request.
        /// </summary>
        /// <param name="lawConversionImportJsonRequest">The law conversion import JSON request.</param>
        /// <param name="requestUrl">The request URL.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        string Import(string lawConversionImportJsonRequest, string requestUrl);

        /// <summary>
        /// Executes the specified request URL.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="requestMethod">The request method.</param>
        /// <returns>
        /// Returns law conversion service response.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        LawConversionServiceResponse Execute(string requestUrl, string requestMethod);

        #endregion
    }
}
