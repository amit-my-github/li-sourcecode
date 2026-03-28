using LI.Core.Common.Constants;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Messaging;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Infrastructure.Attributes;
using StructureMap;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.Common
{
    /// <summary>
    /// Notification controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    public class NotificationController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The notification service proxy
        /// </summary>
        private INotificationServiceProxy _notificationServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the notification service.
        /// </summary>
        /// <value>
        /// The notification service.
        /// </value>
        public INotificationServiceProxy NotificationService
        {
            get => _notificationServiceProxy ?? (_notificationServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INotificationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _notificationServiceProxy = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Gets the notifications by user.
        /// </summary>
        /// <returns>
        /// Returns notifications
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetNotificationsByUser()
        {
            return Json(NotificationService.GetNotificationsByUser(SessionManager.UserId ?? 0), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        #endregion
    }
}