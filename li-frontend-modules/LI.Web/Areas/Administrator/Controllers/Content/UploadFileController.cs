using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.IO;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Content
{
    /// <summary>
    /// Upload file controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class UploadFileController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get { return _loggingServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }); }
            set { _loggingServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for upload file.
        /// </summary>
        /// <returns>File upload page</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var uploadFileViewModel = new UploadFileViewModel();
            return View(uploadFileViewModel);
        }

        /// <summary>
        /// Post action method for upload file.
        /// </summary>
        /// <returns>File upload page</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(UploadFileViewModel uploadFileViewModel)
        {
            if (ModelState.IsValid)
            {
                FrontEndActionMessageViewModel frontEndActionMessageViewModel;
                if (uploadFileViewModel.File != null)
                {
                    uploadFileViewModel.File.SaveAs(GetUploadFilePath(uploadFileViewModel.File.FileName));
                    if (System.IO.File.Exists(GetUploadFilePath(uploadFileViewModel.File.FileName)))
                    {
                        frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminUploadFileSuccess };
                        LogUsageUploadFile(Path.GetFileName(uploadFileViewModel.File.FileName));
                    }
                    else
                    {
                        frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminUploadFileFailed };
                    }
                }
                else
                {
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminUploadFileNotSelected };
                }
                uploadFileViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            }
            return View(uploadFileViewModel);
        }

        /// <summary>
        /// Checks the file already uploaded/exist.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns success if file already exist And fail if not exist.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckFileAlreadyUploaded(string fileName)
        {
            return Json(LightBoxResult.GetResult(System.IO.File.Exists(GetUploadFilePath(fileName)), false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the file upload path.
        /// </summary>
        /// <returns>
        /// Return path of file upload.
        /// </returns>
        private static string GetUploadPath()
        {
            var uploadPath = AppSettingManager.UploadPath;
            if (!uploadPath.EndsWith(@"\", StringComparison.OrdinalIgnoreCase))
            {
                uploadPath = uploadPath + @"\";
            }
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }
            return uploadPath;
        }

        /// <summary>
        /// Gets the upload file path.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Return path of file
        /// </returns>
        private static string GetUploadFilePath(string fileName)
        {
            return GetUploadPath() + Path.GetFileName(fileName);
        }

        /// <summary>
        /// Logs the usage uploaded file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        private void LogUsageUploadFile(string fileName)
        {
            var changesMade = "New File uploaded = " + fileName;
            var logRequest = new AppUsageLogRequest
            {
                EventId = EventType.ContentCreated,
                ChangesMade = changesMade,
            };
            SetUserDataForAppUsageLogRequest(logRequest);
            LoggingService.LogAppUsageEvent(logRequest);
        }

        /// <summary>
        /// Sets the user data for application usage log request.
        /// </summary>
        /// <param name="logRequest">The log request.</param>
        private static void SetUserDataForAppUsageLogRequest(AppUsageLogRequest logRequest)
        {
            logRequest.UserId = SessionManager.UserId ?? 0;
            logRequest.CompanyId = SessionManager.CompanyId ?? 0;
            logRequest.Department = SessionManager.UserDepartment;
            logRequest.FunctionArea = SessionManager.UserFunctionArea;
            logRequest.IsUserDataSet = true;
        }

        #endregion
    }
}