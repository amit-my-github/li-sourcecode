using LI.Model.BusinessModel.Source;
using System.Collections.Generic;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Interface for public source management service proxy.
    /// </summary>
    public interface IPublicSourceManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the public source details.
        /// </summary>
        /// <returns>Returns public source deatils.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<PublicSourceDetails> GetPublicSourceDetails();

        /// <summary>
        /// Saves the public source mapping.
        /// </summary>
        /// <param name="publicSourceDetails">The public source details.</param>
        /// <returns>Returns status of operation.</returns>
        string SavePublicSourceMapping(ICollection<PublicSourceDetails> publicSourceDetails);

        #endregion
    }
}
