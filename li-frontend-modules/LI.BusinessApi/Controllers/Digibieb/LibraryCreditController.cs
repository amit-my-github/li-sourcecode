using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Publisher;
using LI.Model.BusinessModel.Publisher;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Digibieb
{
    /// <summary>
    /// Library credit controller class
    /// </summary>
    /// <seealso cref="BaseApiController" />
    public class LibraryCreditController : BaseApiController
    {
        /// <summary>
        /// Gets the library credits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetLibraryCredits(int companyId, string publisher)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (string.IsNullOrWhiteSpace(publisher))
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(publisher)));
                }
                if (companyId > 0)
                {
                    var libraryCreditProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCreditProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryCreditProvider.GetLibraryCredits(companyId, publisher);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ChangeStatus(LibraryCredit libraryCredit)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (libraryCredit != null)
                {
                    var libraryCreditManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCreditManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    libraryCreditManagement.ChangeStatus(libraryCredit);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(libraryCredit)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Adds the specified library credit.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Add(LibraryCredit libraryCredit)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (libraryCredit != null)
                {
                    var libraryCreditManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCreditManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var status = libraryCreditManagement.Add(libraryCredit);
                    return string.IsNullOrWhiteSpace(status) ? NotFound() : (IHttpActionResult)Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(libraryCredit)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}
