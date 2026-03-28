using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response;
using LI.BusinessLayer.Exceptions;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Intershop service invoker interface
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
    public interface IIntershopServiceInvoker : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Invokes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return response of request</returns>
        /// <exception cref="IntershopServiceException"></exception>
        ServiceResponse Invoke(IntershopServiceRequest request);
        
        #endregion
    }
}