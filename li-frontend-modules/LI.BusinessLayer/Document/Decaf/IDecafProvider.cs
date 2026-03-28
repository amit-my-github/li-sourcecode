using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document.Decaf
{
    /// <summary>
    /// An interface for decisions, claims, arguments and facts related information provider.
    /// </summary>
    public interface IDecafProvider : IBusinessBase
    {
        #region Method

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