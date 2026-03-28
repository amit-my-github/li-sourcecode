using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Annotation service proxy class.
    /// </summary>
    public class AnnotationServiceProxy : ServiceProxyBase, IAnnotationServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AnnotationServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/Annotation";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the annotations.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns annotation List
        /// </returns>
        public ICollection<Annotation> GetAnnotations(AnnotationListRequest request)
        {
            return MakeRequest<ICollection<Annotation>, AnnotationListRequest>("GetAnnotations", ServiceRequestType.Post, request);
        }
        
        /// <summary>
        /// Adds the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns response</returns>
        public SaveAnnotationResponse Add(SaveAnnotationRequest request)
        {
            return MakeRequest<SaveAnnotationResponse, SaveAnnotationRequest>("Add", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Updates the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// /// <returns>
        /// Returns response
        /// </returns>
        public SaveAnnotationResponse Update(SaveAnnotationRequest request)
        {
            return MakeRequest<SaveAnnotationResponse, SaveAnnotationRequest>("Edit", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Deletes the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// /// <returns>
        /// Returns response
        /// </returns>
        public DeleteAnnotationResponse Delete(DeleteAnnotationRequest request)
        {
            return MakeRequest<DeleteAnnotationResponse, DeleteAnnotationRequest>("Delete", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the annotation detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Annotation detail
        /// </returns>
        public AnnotationResponse GetAnnotation(AnnotationRequest request)
        {
            return MakeRequest<AnnotationResponse, AnnotationRequest>("GetAnnotation", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
