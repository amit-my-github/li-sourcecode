using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Company;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Company
{
    /// <summary>
    /// Know how management controller class
    /// </summary>
    public class KnowhowManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Deletes the knowhow by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult DeleteKnowhowByCompanyId([FromBody]int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                var knowhow = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IKnowhowManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = knowhow.DeleteKnowhowByCompanyId(companyId);
                return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the knowhow details.
        /// </summary>
        /// <param name="knowhowData">The knowhow data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Save(KnowhowRequest knowhowData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (knowhowData == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(knowhowData)));
                }
                var knowhow = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IKnowhowManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = knowhow.Save(knowhowData);
                return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the knowhow details based on companyId.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetKnowhowDetailsByCompanyId(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                var knowhow = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IKnowhowManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var knowhowDetails = knowhow.GetKnowhowDetailsByCompanyId(companyId);
                return knowhowDetails != null ? (IHttpActionResult)Ok(knowhowDetails) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the knowhow mail.
        /// </summary>
        /// <param name="mailDetails">The mail details.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendKnowhowMail(KnowhowMailDetails mailDetails)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (mailDetails == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(mailDetails)));
                }
                var knowhowMail = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IKnowhowMailSender>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = knowhowMail.SendKnowhowMail(mailDetails);
                return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}