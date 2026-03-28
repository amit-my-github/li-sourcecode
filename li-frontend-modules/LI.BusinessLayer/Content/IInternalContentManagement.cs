using LI.Model.BusinessModel.Content;
using System.Collections.Generic;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for the internal content management.
    /// </summary>
    public interface IInternalContentManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns status of save internal content</returns>
        string Save(SaveInternalContentRequest request);

        /// <summary>
        /// Deletes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns deleted document identifiers
        /// </returns>
        ICollection<string> Delete(DeleteInternalContentRequest request);
        
        /// <summary>
        /// Removes the internal content attachment.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of remove internal content attachment</returns>
        bool RemoveInternalContentAttachment(DeleteInternalContentRequest request);

        #endregion
    }
}
