using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Text;
using LI.Resources.Localization;
using LI.WebApi.Core.Attributes;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Filters;
using LI.WebApi.Implementation.Content;
using LI.WebApi.Models.Version2.Content;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.Results;

namespace LI.WebApi.Controllers.Version2.Content
{
    /// <summary>
    /// Content v2 controller class
    /// </summary>
    [RoutePrefix(ApiVersion.Version2 + "/content")]
    [DefaultAuthorization]
    [ContentApiAuthorization]
    public class ContentV2Controller : BaseApiController
    {
        #region Member variables

        /// <summary>
        /// The content service
        /// </summary>
        private IContentService _contentService;

        /// <summary>
        /// The document search service
        /// </summary>
        private IDocumentSearchService _documentSearchService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content service.
        /// </summary>
        /// <value>
        /// The content service.
        /// </value>
        public IContentService ContentService
        {
            [ExcludeFromCodeCoverage]
            get
            {
                if (_contentService == null)
                {
                    _contentService = ObjectFactory.Container.GetInstance<IContentService>();
                }
                _contentService.Controller = this;
                return _contentService;
            }
            set => _contentService = value;
        }

        /// <summary>
        /// Gets or sets the document search service.
        /// </summary>
        /// <value>
        /// The document search service.
        /// </value>
        public IDocumentSearchService DocumentSearchService
        {
            [ExcludeFromCodeCoverage]
            get
            {
                if (_documentSearchService == null)
                {
                    _documentSearchService = ObjectFactory.Container.GetInstance<IDocumentSearchService>();
                }
                _documentSearchService.Controller = this;
                return _documentSearchService;
            }
            set => _documentSearchService = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Provides modified documents.
        /// </summary>
        /// <returns>Returns modified documents</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [Route("documents")]
        [ValidateModel]
        [ResponseType(typeof(ModifiedContentResponse))]
        public IHttpActionResult Get([FromUri]ModifiedContentRequest request)
        {
            if (request == null)
            {
                ModelState.AddModelError(nameof(request.FromDate), TextResourceManager.GetResource(TextResourceKeys.ContentApiInvalidFromDateMessage, CultureCode));
                return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.BadRequest, ValidationErrorWrapper.SerializeModelState(TextResourceManager.GetResource(TextResourceKeys.ValidationFailMessage, CultureCode), ModelState)));
            }
            return Ok(DocumentSearchService.GetModifiedContent(request));
        }

        /// <summary>
        /// Provides document content.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns document content</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "HttpResponseMessage doesn't support Dispose")]
        [Route("documents/{id}/raw")]
        public IHttpActionResult GetRawContent(string id)
        {
            var documentContent = ContentService.GetContent(id);
            if (documentContent == null)
            {
                return NotFound();
            }
            HttpResponseMessage result;
            if (string.Equals(ContentType.Html, documentContent.ContentType, StringComparison.OrdinalIgnoreCase) || string.Equals(ContentType.Xml, documentContent.ContentType, StringComparison.OrdinalIgnoreCase) || string.Equals(ContentType.Text, documentContent.ContentType, StringComparison.OrdinalIgnoreCase))
            {
                var encoding = EncodingHelper.GetEncoding(documentContent.CharSet, Encoding.UTF8);
                var content = encoding.GetString(documentContent.Content);
                result = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(content, encoding, documentContent.ContentType)
                };
            }
            else
            {
                result = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(documentContent.Content) };
                result.Content.Headers.ContentType = new MediaTypeHeaderValue(documentContent.ContentType);
                result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = id + ContentTypeHelper.GetExtension(documentContent.ContentType) };
            }
            return ResponseMessage(result);
        }

        /// <summary>
        /// Gets the metadata.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns documents metadata
        /// </returns>
        [Route("documents/{id}/metadata")]
        [ResponseType(typeof(DocumentMetadata))]
        public IHttpActionResult GetMetadata(string id)
        {
            var documentMetadata = ContentService.GetMetadata(id);
            return documentMetadata == null ? (IHttpActionResult) NotFound() : Ok(documentMetadata);
        }

        /// <summary>
        /// Provides deleted documents.
        /// </summary>
        /// <returns>Returns deleted documents</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [Route("documents/deletions")]
        [ValidateModel]
        [ResponseType(typeof(DeletedContentResponse))]
        public IHttpActionResult GetDeletedDocuments([FromUri]DeletedContentRequest request)
        {
            if (request == null)
            {
                ModelState.AddModelError(nameof(request.FromDate), TextResourceManager.GetResource(TextResourceKeys.ContentApiInvalidFromDateMessage, CultureCode));
                return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.BadRequest, ValidationErrorWrapper.SerializeModelState(TextResourceManager.GetResource(TextResourceKeys.ValidationFailMessage, CultureCode), ModelState)));
            }
            return Ok(DocumentSearchService.GetDeletedContent(request));
        }

        #endregion
    }
}
