using LI.BusinessLayer.Document.Data;
using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the annotation provider.
    /// </summary>
    public interface IAnnotationProvider : IBusinessBase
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
        /// Gets the annotation detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Annotation detail
        /// </returns>
        AnnotationResponse GetAnnotation(AnnotationRequest request);

        /// <summary>
        /// Gets the annotation record.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns annotation record
        /// </returns>
        RecordResponse GetAnnotationRecord(AnnotationRequest request);

        /// <summary>
        /// Determines whether request is authorized.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns true if request is authorized else false</returns>
        bool IsRequestAuthorized(AnnotationRequest request);

        #endregion
    }
}
