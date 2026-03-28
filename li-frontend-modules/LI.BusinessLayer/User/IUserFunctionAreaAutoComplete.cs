using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the user function area name autocomplete.
    /// </summary>
    public interface IUserFunctionAreaAutoComplete : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the function.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// The funtion area data.
        /// </returns>
        ICollection<string> GetFunction(int companyId, string prefix);

        #endregion
    }
}
