using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Documents;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Document
{
    /// <summary>
    /// Document bookmark controller class
    /// </summary>
    public class DocumentBookmarkController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetDocumentBookmarks(int userId, string source)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (string.IsNullOrWhiteSpace(source))
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(source)));
                }
                if (userId > 0)
                {
                    var digibiebExternalBookmarkManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentBookmarkManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = digibiebExternalBookmarkManagement.GetDocumentBookmarks(userId, source);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Adds the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Add(DocumentBookmark documentBookmark)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (documentBookmark != null)
                {
                    if (!documentBookmark.SourceId.HasValue || documentBookmark.SourceId.Value <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(documentBookmark.SourceId)));
                    }
                    if (documentBookmark.PageNumber <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(documentBookmark.PageNumber)));
                    }
                    if (documentBookmark.UserId > 0)
                    {
                        var digibiebExternalBookmarkManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentBookmarkManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        digibiebExternalBookmarkManagement.Add(documentBookmark);
                        return Ok();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(documentBookmark.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(documentBookmark)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Delete(RemoveDocumentBookmark documentBookmark)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (documentBookmark != null)
                {
                    if (documentBookmark.Id <= 0) { return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(documentBookmark.Id))); }
                    if (documentBookmark.UserId <= 0) { return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(documentBookmark.UserId))); }
                    var digibiebExternalBookmarkManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentBookmarkManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    digibiebExternalBookmarkManagement.Delete(documentBookmark);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(documentBookmark)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        /// <returns>
        /// Returns i HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult DeleteBookmarkFromBook(DocumentBookmark documentBookmark)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (documentBookmark != null)
                {
                    if (!documentBookmark.SourceId.HasValue || documentBookmark.SourceId.Value <= 0) { return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(documentBookmark.SourceId))); }
                    if (documentBookmark.PageNumber <= 0) { return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(documentBookmark.PageNumber))); }
                    if (documentBookmark.UserId <= 0) { return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(documentBookmark.UserId))); }
                    var digibiebExternalBookmarkManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentBookmarkManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    digibiebExternalBookmarkManagement.Delete(documentBookmark.UserId, documentBookmark.SourceId.Value, documentBookmark.PageNumber);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(documentBookmark)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates the bookmark name from book.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        /// <returns>Update the bookmark name</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult UpdateBookmarkName(DocumentBookmark documentBookmark)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (documentBookmark != null)
                {
                    if (!documentBookmark.SourceId.HasValue || documentBookmark.SourceId.Value <= 0) { return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(documentBookmark.SourceId))); }
                    if (documentBookmark.PageNumber <= 0) { return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(documentBookmark.PageNumber))); }
                    if (documentBookmark.UserId <= 0) { return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(documentBookmark.UserId))); }
                    var digibiebExternalBookmarkManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentBookmarkManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    digibiebExternalBookmarkManagement.UpdateBookmarkName(documentBookmark.Id, documentBookmark.Name);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(documentBookmark)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
