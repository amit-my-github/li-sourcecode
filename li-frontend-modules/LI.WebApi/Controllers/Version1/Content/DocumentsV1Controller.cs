using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Text;
using LI.Resources.Localization;
using LI.WebApi.Core.Attributes;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Security;
using LI.WebApi.Implementation.Content;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;
using System.Web.Http.Results;

namespace LI.WebApi.Controllers.Version1.Content
{
    /// <summary>
    /// Documents version 1 controller class.
    /// </summary>
    [RoutePrefix(ApiVersion.Version1 + "/documents")]
    [DefaultAuthorization]
    public class DocumentsV1Controller : BaseApiController
    {
        #region Member variables

        /// <summary>
        /// The document service
        /// </summary>
        private IDocumentService _documentService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document service.
        /// </summary>
        /// <value>
        /// The document service.
        /// </value>
        public IDocumentService DocumentService
        {
            [ExcludeFromCodeCoverage]
            get
            {
                if (_documentService == null)
                {
                    _documentService = ObjectFactory.Container.GetInstance<IDocumentService>();
                }
                _documentService.Controller = this;
                return _documentService;
            }
            set { _documentService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Provides document content.
        /// </summary>
        /// <param name="id">The document identifier.</param>
        /// <returns>Returns document content.</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "HttpResponseMessage doesn't support Dispose")]
        [Route("{id}")]
        public IHttpActionResult Get(string id)
        {
            if (!DocumentService.IsAllowToUseDocumentApi())
            {
                return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, new AuthorizationError { Message = TextResourceManager.GetResource(TextResourceKeys.NoAccess, CultureCode) }));
            }
            var documentContent = DocumentService.GetContent(id);
            if (documentContent == null)
            {
                return NotFound();
            }
            HttpResponseMessage result;
            if (string.Equals(ContentType.Html, documentContent.ContentType, StringComparison.OrdinalIgnoreCase) || string.Equals(ContentType.Xml, documentContent.ContentType, StringComparison.OrdinalIgnoreCase) || string.Equals(ContentType.Text, documentContent.ContentType, StringComparison.OrdinalIgnoreCase))
            {
                var content = EncodingHelper.GetEncoding(documentContent.CharSet, Encoding.UTF8).GetString(documentContent.Content);
                result = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(content)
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

        #endregion

    }
}