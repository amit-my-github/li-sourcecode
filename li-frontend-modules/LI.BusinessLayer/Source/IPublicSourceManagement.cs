using LI.Model.BusinessModel.Source;
using System.Collections.Generic;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Interface for public source management.
    /// </summary>
    public interface IPublicSourceManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the public source details.
        /// </summary>
        /// <returns>Returns public source details.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<PublicSourceDetails> GetPublicSourceDetails();

        /// <summary>
        /// Saves the public source mapping.
        /// </summary>
        /// <param name="publicSourceDetails">The public source details.</param>
        /// <returns>Return response status.</returns>
        string SavePublicSourceMapping(ICollection<PublicSourceDetails> publicSourceDetails);

        #endregion
    }
}
