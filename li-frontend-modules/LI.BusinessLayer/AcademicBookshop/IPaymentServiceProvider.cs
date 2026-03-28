using LI.Model.BusinessModel.AcademicBookshop;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for payment service provider class
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPaymentServiceProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return payment service provider banks</returns>
        ICollection<Bank> Provide(int userId);

        #endregion
    }
}