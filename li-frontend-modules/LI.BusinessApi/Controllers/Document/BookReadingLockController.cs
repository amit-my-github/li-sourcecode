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
    /// Book reading lock controller class
    /// </summary>
    public class BookReadingLockController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the book lock status.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetBookLockStatus(string source, int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (string.IsNullOrWhiteSpace(source))
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(source)));
                }
                if (userId > 0)
                {
                    var provider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookReadingLockManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = provider.GetBookLockStatus(source, userId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUsers(string source, int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (string.IsNullOrWhiteSpace(source))
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(source)));
                }
                if (userId > 0)
                {
                    var provider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookReadingLockManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = provider.GetUsers(source, userId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates the specified book reading lock data.
        /// </summary>
        /// <param name="bookReadingLock">The book reading lock.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Update(BookReadingLock bookReadingLock)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (bookReadingLock != null)
                {
                    if (string.IsNullOrWhiteSpace(bookReadingLock.Source))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(bookReadingLock.Source)));
                    }
                    if (bookReadingLock.UserId > 0)
                    {
                        var provider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookReadingLockManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = provider.Update(bookReadingLock);
                        return Ok(response);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(bookReadingLock.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(bookReadingLock)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the specified document identifier.
        /// </summary>
        /// <param name="bookReadingLock">The book reading lock.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Delete(BookReadingLock bookReadingLock)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (bookReadingLock != null)
                {
                    if (string.IsNullOrWhiteSpace(bookReadingLock.Source))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(bookReadingLock.Source)));
                    }
                    if (bookReadingLock.UserId > 0)
                    {
                        var provider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookReadingLockManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = provider.Delete(bookReadingLock);
                        return Ok(response);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(bookReadingLock.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(bookReadingLock)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
