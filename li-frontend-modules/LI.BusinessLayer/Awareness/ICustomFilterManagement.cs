using LI.Model.BusinessModel.Search;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the Custom filter management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ICustomFilterManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return the status</returns>
        string SaveCustomFilter(CustomFilterRequest requestData);

        #endregion
    }
}
