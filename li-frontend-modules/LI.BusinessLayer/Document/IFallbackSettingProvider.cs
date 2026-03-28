using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the fallback setting list provider.
    /// </summary>
    public interface IFallbackSettingProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the document fallback list.
        /// </summary>
        /// <returns>
        /// Returns document fallback collection
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<FallbackSetting> GetDocumentFallbacks();

        #endregion
    }
}