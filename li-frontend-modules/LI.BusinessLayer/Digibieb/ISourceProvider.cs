using System.Collections.Generic;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// ISourceProvider
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISourceProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="publisherName">Name of the publisher.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return the sources</returns>
        ICollection<string> GetSources(string publisherName, int userId);

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="sourceTypes">The source types.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Return the sources
        /// </returns>
        ICollection<string> GetSources(ICollection<string> sourceTypes, int userId, ICollection<string> accessCodes);
    }
}
