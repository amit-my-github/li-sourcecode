using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface of custom filter option provider 
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ICustomFilterOptionProvider : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Gets the custom filter option.
        /// </summary>
        /// <param name="customFilterRequest">The request data.</param>
        /// <returns>
        /// Returns custom filter option response
        /// </returns>
        CustomFilterOptionResponse GetCustomFilterOption(CustomFilterOptionRequest customFilterRequest);

        #endregion
    }
}
