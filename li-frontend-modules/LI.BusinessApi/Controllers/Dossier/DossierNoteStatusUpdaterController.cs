using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Dossier
{
    /// <summary>
    /// Dossier note status updater controller
    /// </summary>
    public class DossierNoteStatusUpdaterController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Updates status of pending notes of the given specified user identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult Update(int dossierId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (dossierId > 0)
                {
                    var dossierNoteUpdater = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierNoteStatusUpdater>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    dossierNoteUpdater.Update(dossierId);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(dossierId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}