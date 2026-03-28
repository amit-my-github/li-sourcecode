using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface dor decaf information service proxy class.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IDecafInformationServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the decaf information.
        /// </summary>
        /// <param name="decafRequest">The decaf request.</param>
        /// <returns>
        /// Returns the decaf information.
        /// </returns>
        DecafInformation GetDecafInformation(DecafRequest decafRequest);

        #endregion
    }
}
