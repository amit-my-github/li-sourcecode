using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Search.Suggestion;
using LI.Model.BusinessModel.Search.Suggestion;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Search
{
    /// <summary>
    /// Term suggestion controller class.
    /// </summary>
    /// <seealso cref="ApiController" />
    public class TermSuggestionController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the interesting terms.
        /// </summary>
        /// <param name="interestingTermRequest">The interesting term request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetInterestingTerm(InterestingTermRequest interestingTermRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (interestingTermRequest != null)
                {
                    if (!string.IsNullOrWhiteSpace(interestingTermRequest.DocumentId))
                    {
                        var interestingProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IInterestingTermProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        return Ok(interestingProvider.GetTerms(interestingTermRequest));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(interestingTermRequest.DocumentId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(interestingTermRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
