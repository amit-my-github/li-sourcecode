using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.AccessRights;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.AccessRights
{

    /// <summary>
    /// Digibieb access code rights controller class
    /// </summary>
    public class DigibiebAccessCodeRightsController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetPublishers(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var digibiebAccessRightsManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDigibiebAccessRightsProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var publishers = digibiebAccessRightsManagement.GetPublishers(companyId);
                return Ok(publishers);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the digibieb access codes by publisher.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetDigibiebAccessCodesByPublisher(string name, int companyId, string searchText)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    var digibiebAccessProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDigibiebAccessRightsProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = digibiebAccessProvider.GetAccessCodesByPublisher(name, companyId, searchText);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the publisher by ISBN.
        /// </summary>
        /// <param name="isbnNumber">The ISBN number.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetPublisherByIsbn(string isbnNumber)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrEmpty(isbnNumber))
                {
                    var digibiebAccessProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDigibiebAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = digibiebAccessProvider.GetPublisherByIsbn(isbnNumber);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(isbnNumber)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the digibieb access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveDigibiebAccessCodes(SaveCompanyAccessRightRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var libraryAccessRightsManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryAccessRightsManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = libraryAccessRightsManager.SaveDigibiebAccessCodes(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Imports the access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ImportAccess(ImportDigibiebAccessRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var digibiebAccessRightsManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDigibiebAccessRightsManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = digibiebAccessRightsManagement.ImportAccess(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}