using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Model.BusinessModel.Source;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Source;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using StructureMap;
using System;
using System.IO;
using System.Net;
using System.Web.Mvc;
using System.Web.SessionState;
using System.Web.UI;


namespace LI.Web.Controllers.Common
{
    /// <summary>
    /// Thumbnail controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [AllowAnonymous]
    [SessionState(SessionStateBehavior.ReadOnly)]
    public class ThumbnailController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The local content provider service
        /// </summary>
        private ILocalContentProviderServiceProxy _localContentProviderService;

        /// <summary>
        /// The local content provider service
        /// </summary>
        private IThumbnailProviderServiceProxy _thumbnailProviderServiceProxy;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private IFileWrapper _fileWrapper;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the local content provider service.
        /// </summary>
        /// <value>
        /// The local content provider service.
        /// </value>
        public ILocalContentProviderServiceProxy LocalContentProviderService
        {
            get => _localContentProviderService ?? (_localContentProviderService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILocalContentProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _localContentProviderService = value;
        }


        /// <summary>
        /// Gets or sets the thumbnail provider service proxy.
        /// </summary>
        /// <value>
        /// The thumbnail provider service proxy.
        /// </value>
        public IThumbnailProviderServiceProxy ThumbnailProviderServiceProxy
        {
            get => _thumbnailProviderServiceProxy ?? (_thumbnailProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IThumbnailProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _thumbnailProviderServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the file wrapper.
        /// </summary>
        /// <value>
        /// The file wrapper.
        /// </value>
        public IFileWrapper FileWrapper
        {
            get => _fileWrapper ?? (_fileWrapper = ObjectFactory.Container.GetInstance<IFileWrapper>());
            set => _fileWrapper = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Get the book thumbnail image.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="isbn">The isbn.</param>
        /// <param name="base64">if set to <c>true</c> [base64].</param>
        /// <param name="docType">Type of the document.</param>
        /// <returns>
        /// Returns the book thumbnail image.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [OutputCache(Duration = 18000, VaryByParam = "isbn; id; base64", Location = OutputCacheLocation.Client)]
        public ActionResult Index(string id, string isbn, bool? base64, string docType)
        {
            const string imagePath = "Content\\Images\\No_image_available.gif";
            byte[] imageBytes;
            try
            {
                if (!string.IsNullOrWhiteSpace(docType))
                {
                    return GetSourceThumbnail(id, isbn, docType, imagePath);
                }
                imageBytes = FileWrapper.ReadAllBytes(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath));
                if (!string.IsNullOrWhiteSpace(id) || !string.IsNullOrWhiteSpace(isbn))
                {
                    var content = LocalContentProviderService.GetThumbnailImage(id, isbn);
                    if (content != null && content.Content.Length > 0)
                    {
                        return base64.HasValue && base64.Value ? GetContentResult(content.ContentType, content.Content) : File(content.Content, content.ContentType);
                    }
                }
                return base64.HasValue && base64.Value ? GetContentResult(ContentType.Gif, imageBytes) : File(imageBytes, ContentType.Gif);
            }
            catch (Exception)
            {
                imageBytes = FileWrapper.ReadAllBytes(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath));
                return base64.HasValue && base64.Value ? GetContentResult(ContentType.Gif, imageBytes) : File(imageBytes, ContentType.Gif);
            }
        }

        /// <summary>
        /// Gets the content result.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        /// <param name="content">The content.</param>
        /// <returns>
        /// Returns content result
        /// </returns>
        private ActionResult GetContentResult(string contentType, byte[] content)
        {
            return Content("data:" + contentType + ";base64," + Convert.ToBase64String(content, 0, content.Length), "text/plain");
        }

        /// <summary>
        /// Loads the book cover image.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="isbn">The isbn.</param>
        /// <param name="docType">Type of the document.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadBookCoverImage(string id, string isbn, string docType)
        {
            var request = new Model.SourceThumbnailRequest { DocumentType = docType, Isbn = isbn, DocumentId = id };
            return !string.IsNullOrWhiteSpace(isbn) || !string.IsNullOrWhiteSpace(id)
                ? PartialView(PartialViewPath.BookCoverImage, request)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the source thumbnail.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="isbn">The isbn.</param>
        /// <param name="docType">Type of the document.</param>
        /// <param name="imagePath">The image path.</param>
        /// <returns>
        /// Returns Source thumbnail
        /// </returns>
        private ActionResult GetSourceThumbnail(string id, string isbn, string docType, string imagePath)
        {
            byte[] imageBytes = null;
            var request = new SourceThumbnailRequest { CompanyId = SessionManager.CompanyId, DocumentType = docType, Isbn = isbn, DocumentId = id };
            var content = ThumbnailProviderServiceProxy.GetSourceThumbnail(request);
            if (content != null && content.Content.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(docType) && string.Equals(docType, ResultDocumentType.Catalog, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(content.FileName))
                {
                    var filePath = Path.Combine(Core.Configuration.AppSettingManager.LibraryCatalogCoverImagePath.Trim(), content.FileName);
                    if (FileWrapper.Exists(filePath))
                    {
                        var fileData = FileWrapper.ReadAllBytes(filePath);
                        if (fileData.Length > 0)
                        {
                            content.Content = fileData;
                        }
                    }
                }
            }
            else
            {
                imageBytes = FileWrapper.ReadAllBytes(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath));
            }
            return content != null && content.Content.Length > 0 ? File(content.Content, content.ContentType) : File(imageBytes, ContentType.Gif);
        }

        #endregion
    }
}