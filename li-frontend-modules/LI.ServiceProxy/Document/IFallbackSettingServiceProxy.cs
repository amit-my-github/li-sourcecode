using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for the fallback setting service proxy.
    /// </summary>
    public interface IFallbackSettingServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the document fallback list.
        /// </summary>
        /// <returns>
        /// Returns List
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<FallbackSetting> GetDocumentFallbacks();

        /// <summary>
        /// Deletes the document fallback.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        string RemoveDocumentFallback(long id, int userId);

        /// <summary>
        /// Saves the specified sso data.
        /// </summary>
        /// <param name="fallbackSetting">The fallback setting.</param>
        /// <returns>
        /// Return publisher sso response.
        /// </returns>
        string Save(FallbackSetting fallbackSetting);
        
        #endregion
    }
}
