using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Library;
using LI.BusinessLayer.Search;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Library;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Library
{
    /// <summary>
    /// Library catalog controller class
    /// </summary>
    /// <seealso cref="BaseApiController" />
    public class LibraryCatalogController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the document catalog details by document identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>Return the catalog document details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetCatalogDocumentDetailsById(string id, int companyId, int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(id))
                {
                    var libraryCatalogManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryCatalogManagement.GetCatalogDocumentDetails(id, companyId, userId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the check in document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return checkIn ids
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetCheckInDocumentIds(int companyId, bool excludeDepotCatalogMaterial)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode) && companyId > 0)
            {
                var libraryCatalogCheckingCheckoutManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogCheckInCheckoutManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = libraryCatalogCheckingCheckoutManagement.GetCheckInDocumentIds(companyId, excludeDepotCatalogMaterial);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the checkout document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return checkout ids
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetCheckoutDocumentIds(int companyId, bool excludeDepotCatalogMaterial)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode) && companyId > 0)
            {
                var libraryCatalogCheckingCheckoutManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogCheckInCheckoutManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = libraryCatalogCheckingCheckoutManagement.GetCheckoutDocumentIds(companyId, excludeDepotCatalogMaterial);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the library catalog.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetLibraryCatalog(long id, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var libraryCatalogProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = libraryCatalogProvider.GetLibraryCatalog(id, companyId);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Save(LibraryCatalogSaveRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryCatalogManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryCatalogManagement.Save(request);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Checks the duplicate book code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status and duplicate book code</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult CheckDuplicateBookCode(LibraryCatalogBookCodeValidationRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryCatalogManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryCatalogManagement.GetDuplicateBookCode(request);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the and updated borrow status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Update the check in check out</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult UpdateBorrowStatus(LibraryCatalogBorrowRequest request)
        {            
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryCatalogCheckingCheckoutManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogCheckInCheckoutManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryCatalogCheckingCheckoutManagement.UpdateBorrowStatus(request);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the document catalog cover image.
        /// </summary>
        /// <param name="catalogId">The identifier.</param>
        /// <returns>Return document cover image</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetCatalogDocumentCoverImage(long catalogId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (catalogId > 0)
                {
                    var libraryCatalogProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryCatalogProvider.GetCatalogDocumentCoverImage(catalogId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(catalogId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Removes the cover image.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult RemoveCoverImage(RemoveCoverImageRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryCatalogManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    libraryCatalogManagement.RemoveCoverImage(request);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates the is borrow status.
        /// </summary>
        /// <param name="request">The identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult UpdateCheckInStatus(LibraryCatalogBorrowRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null && request.Id <= 0) return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
                var libraryCatalogCheckingCheckoutManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogCheckInCheckoutManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                if (request != null) libraryCatalogCheckingCheckoutManagement.UpdateBorrowStatus(request.Id, request.UserId);
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether the specified identifier is accessible.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsAccessible(long id, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var libraryCatalogProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = libraryCatalogProvider.IsAccessible(id, companyId);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the catalog information.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetCatalogInformation(long catalogId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var libraryCatalogProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = libraryCatalogProvider.GetCatalogInformation(catalogId);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the library catalog information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveLibraryCatalogInformation(LibraryCatalogInformationSaveRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryCatalogManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryCatalogManagement.SaveLibraryCatalogInformation(request);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the cover image files name by document ids.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        /// <returns>
        /// Returns cover image files name by document ids.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetCoverImageFilesNameByDocumentIds(DeleteCatalogsRequest deleteCatalogsRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (deleteCatalogsRequest != null)
                {
                    if (deleteCatalogsRequest.DocumentIds.HasItem())
                    {
                        if (deleteCatalogsRequest.UserId > 0)
                        {
                            var libraryCatalogManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                            var status = libraryCatalogManagement.GetCoverImageFilesNameByDocumentIds(deleteCatalogsRequest);
                            return Ok(status);
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(deleteCatalogsRequest.UserId)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.CollectionPropertyCannotBeNullOrEmpty, nameof(deleteCatalogsRequest.DocumentIds)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(deleteCatalogsRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the specified catalogs.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Delete(DeleteCatalogsRequest deleteCatalogsRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (deleteCatalogsRequest != null)
                {
                    if (deleteCatalogsRequest.DocumentIds.HasItem())
                    {
                        if (deleteCatalogsRequest.UserId > 0)
                        {
                            var libraryCatalogManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                            var response = libraryCatalogManager.Delete(deleteCatalogsRequest);
                            return Ok(response);
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(deleteCatalogsRequest.UserId)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.CollectionPropertyCannotBeNullOrEmpty, nameof(deleteCatalogsRequest.DocumentIds)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(deleteCatalogsRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Searches the book information.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return book information</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult SearchBookInformation(string bookCode, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode) && !string.IsNullOrWhiteSpace(bookCode))
            {
                var libraryCatalogManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = libraryCatalogManagement.GetCatalogInformationByBookCode(bookCode, companyId);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user automatic complete list for catalog.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return auto complete user list</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUserAutoCompleteListForCatalog(string searchText, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                var libraryCatalogManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var userItem = libraryCatalogManagement.GetUserAutoCompleteListForCatalog(searchText, companyId);
                return userItem != null ? (IHttpActionResult)Ok(userItem) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Checks the in checkout.
        /// </summary>
        /// <param name="request">The request.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult CheckInCheckout(LibraryCatalogCheckInCheckoutRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryCatalogCheckingCheckoutManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogCheckInCheckoutManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    libraryCatalogCheckingCheckoutManagement.CheckInCheckout(request);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether the specified checkout request is checkout.
        /// </summary>
        /// <param name="id">The checkout request.</param>
        /// <returns>Get checkout id</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetCheckoutId(long id)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (id > 0)
                {
                    var libraryCatalogCheckingCheckoutManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogCheckInCheckoutManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var checkoutId = libraryCatalogCheckingCheckoutManagement.GetCheckoutId(id);
                    return checkoutId > 0 ? (IHttpActionResult)Ok(checkoutId) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the auto-complete authors.
        /// </summary>
        /// <param name="authorSearchText">The author search text.</param>
        /// <returns>
        /// Returns the auto-complete authors.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetAutoCompleteAuthors(string authorSearchText)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(authorSearchText))
                {
                    var autoCompleteProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAutoCompleteProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = autoCompleteProvider.GetAuthorSuggestions(authorSearchText);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(authorSearchText)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the book metadata.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns book metadata
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetBookMetadata([FromBody] string isbn)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(isbn))
                {
                    var bookMetadataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookMetadataProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    return Ok(bookMetadataProvider.GetBookMetadata(isbn));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(isbn)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Exports the library catalog data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Export(LibraryCatalogExportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryCatalogExcelGenerator = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogExcelGenerator>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryCatalogExcelGenerator.Export(request);
                    return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the image document identifier.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns image document id
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [HttpPost]
        public IHttpActionResult GetImageDocumentId([FromBody] string isbn)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(isbn))
                {
                    var bookMetadataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookMetadataProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    return Ok(bookMetadataProvider.GetImageDocumentId(isbn));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(isbn)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the catalog information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetIsAllowToAutoGenerateBookCode(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var libraryCatalogProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = libraryCatalogProvider.GetIsAllowToAutoGenerateBookCode(userId);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the library catalog document identifiers.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetLibraryCatalogDocumentIds(string bookCode, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(bookCode))
                {
                    if (companyId > 0)
                    {
                        var libraryCatalogProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = libraryCatalogProvider.GetLibraryCatalogDocumentIds(bookCode, companyId);
                        return Ok(response);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(companyId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(bookCode)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the topic for the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveLibraryCatalogTopic(LibraryCatalogTopicRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryCatalogTopicManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogTopicManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryCatalogTopicManagement.SaveLibraryCatalogTopic(request);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the topic for the specified request.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [HttpGet]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult DeleteLibraryCatalogTopic(int id, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (id > 0)
                {
                    if (companyId > 0)
                    {
                        var libraryCatalogTopicManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogTopicManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = libraryCatalogTopicManagement.DeleteLibraryCatalogTopic(id, companyId);
                        return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the collection of topics.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetTopics(int startOffset, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    var libraryCatalogTopicManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogTopicManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryCatalogTopicManagement.GetTopics(startOffset, companyId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));

            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the topics by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the topics.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetTopicsByCompanyId(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode) && companyId > 0)
            {
                var libraryCatalogTopicManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogTopicManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = libraryCatalogTopicManagement.GetTopics(companyId);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult RemoveFile(RemoveFileRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (request.CompanyId > 0)
                    {
                        var libraryCatalogManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var status = libraryCatalogManager.RemoveFile(request);
                        return Ok(status);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request.CompanyId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the crab request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendCrabRequest(LibraryCatalogCrabRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (request.CompanyId > 0)
                    {
                        var libraryCatalogManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        libraryCatalogManager.SendCrabRequest(request);
                        return Ok();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request.CompanyId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Removes the catalog documents.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult RemoveCatalogDocuments(DeleteCatalogsRequest deleteCatalogsRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (deleteCatalogsRequest != null)
                {
                    if (deleteCatalogsRequest.DocumentIds.HasItem())
                    {
                        if (deleteCatalogsRequest.UserId > 0)
                        {
                            var libraryCatalogManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                            libraryCatalogManager.RemoveCatalogDocuments(deleteCatalogsRequest);
                            return Ok();
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(deleteCatalogsRequest.UserId)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.CollectionPropertyCannotBeNullOrEmpty, nameof(deleteCatalogsRequest.DocumentIds)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(deleteCatalogsRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
