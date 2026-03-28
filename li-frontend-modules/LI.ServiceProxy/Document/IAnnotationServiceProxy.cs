using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for annotation service proxy.
    /// </summary>
    public interface IAnnotationServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the annotations.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns annotation List
        /// </returns>
        ICollection<Annotation> GetAnnotations(AnnotationListRequest request);
        
        /// <summary>
        /// Adds the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response
        /// </returns>
        SaveAnnotationResponse Add(SaveAnnotationRequest request);

        /// <summary>
        /// Updates the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// /// <returns>
        /// Returns response
        /// </returns>
        SaveAnnotationResponse Update(SaveAnnotationRequest request);

        /// <summary>
        /// Deletes the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// /// <returns>
        /// Returns response
        /// </returns>
        DeleteAnnotationResponse Delete(DeleteAnnotationRequest request);

        /// <summary>
        /// Gets the annotation detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Annotation detail
        /// </returns>
        AnnotationResponse GetAnnotation(AnnotationRequest request);

        #endregion
    }
}
