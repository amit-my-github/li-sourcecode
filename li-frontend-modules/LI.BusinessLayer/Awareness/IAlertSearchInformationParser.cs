using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert search information parser.
    /// </summary>
    public interface IAlertSearchInformationParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the specified alert search information.
        /// </summary>
        /// <param name="alertSearchInformation">The alert search information.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns search information related to alert
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        IDictionary<string, ICollection<string>> Parse(string alertSearchInformation, string searchType);

        #endregion
    }
}