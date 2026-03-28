using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the annotation indexer.
    /// </summary>
    public interface IAnnotationIndexer : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns add response
        /// </returns>
        SaveAnnotationResponse Add(SaveAnnotationRequest request);

        /// <summary>
        /// Updates the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns update response</returns>
        SaveAnnotationResponse Update(SaveAnnotationRequest request);

        /// <summary>
        /// Deletes the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns delete action status</returns>
        DeleteAnnotationResponse Delete(DeleteAnnotationRequest request);
        
        #endregion
    }
}
