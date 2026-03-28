using LI.Model.BusinessModel.Source;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for visited source list provider
    /// </summary>
    public interface IVisitedSourceProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the visited source by user.
        /// </summary>
        /// <param name="visitedSourceRequest">The visited source request.</param>
        /// <returns>Returns the list of source last visited</returns>
        ICollection<VisitedSourceResponse> GetVisitedSourceByUser(VisitedSourceRequest visitedSourceRequest);

        #endregion
    }
}
