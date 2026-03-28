using LI.Core.Common.Constants;
using LI.Logging.Log4NetLogger;
using LI.Web.Core.Configuration;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Controllers.Common
{
    /// <summary>
    /// View log controller class
    /// </summary>
    [AllowAnonymous]
    public class ViewLogController : Controller
    {
        #region Actions

        /// <summary>
        /// Rendering View Log page.
        /// </summary>
        /// <returns>
        /// Return view log view.
        /// </returns>
        public ActionResult Index()
        {
            var viewLogDetail = new ViewLogModel
            {
                ViewLogTypeOptions = GetViewLogTypeOptions()
            };
            return View(viewLogDetail);

        }

        /// <summary>
        /// Verify token event of ViewLog view.
        /// </summary>
        /// <param name="viewLogDetail">The view log detail.</param>
        /// <returns>Return view log view with respected action message.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.ViewLogModel.set_Message(System.String)")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ViewLogModel viewLogDetail)
        {
            if (viewLogDetail != null)
            {
                viewLogDetail.ViewLogTypeOptions = GetViewLogTypeOptions();
                if (!string.IsNullOrWhiteSpace(viewLogDetail.Token) && string.Equals(viewLogDetail.Token, AppSettingManager.ViewLogToken, StringComparison.Ordinal))
                {
                    if (!string.IsNullOrWhiteSpace(viewLogDetail.ViewLogType))
                    {
                        switch (viewLogDetail.ViewLogType.ToUpper(CultureInfo.InvariantCulture))
                        {
                            case ViewLogOutputType.Archive:
                                ArchiveFiles(viewLogDetail);
                                break;
                            case ViewLogOutputType.List:
                                ListFiles(viewLogDetail);
                                break;
                            default:
                                return ShowFileContent(null);
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(viewLogDetail.ViewFile))
                        {
                            return ShowFileContent(viewLogDetail.ViewFile);
                        }
                    }
                }
                else
                {
                    viewLogDetail.Message = "The token is incorrect or not found.";
                }
                return View(viewLogDetail);
            }
            return RedirectToAction("Index");
        }

        #endregion

        #region Methods

        /// <summary>
        /// Shows the content of the file.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns>Return content of the file</returns>
        private static ActionResult ShowFileContent(string file)
        {
            string fileName = !string.IsNullOrWhiteSpace(file) ? GetBaseDirectory() + @"\" + file : GetFilePath();
            if (System.IO.File.Exists(fileName))
            {
                return new FileStreamResult(new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read), "text/plain");
            }
            return new EmptyResult();
        }

        /// <summary>
        /// Get the list of the files.
        /// </summary>
        /// <param name="viewLogDetail">The view log detail.</param>
        private static void ListFiles(ViewLogModel viewLogDetail)
        {
            var directoryPath = GetBaseDirectory() + @"\";
            if (Directory.Exists(directoryPath))
            {
                var dirInfo = new DirectoryInfo(directoryPath);
                viewLogDetail.LogFiles = dirInfo.GetFiles("*.*")
                                                .OrderByDescending(f => f.LastWriteTime)
                                                .Select(f => new LogFileModel { FileName = f.Name, FileSize = f.Length / 1024, DateLastWrite = f.LastWriteTime.ToString(DateFormat.ApplicationGeneralShortDateTime, CultureInfo.InvariantCulture) }).ToList();
                viewLogDetail.Token = AppSettingManager.ViewLogToken;
            }
            else
            {
                viewLogDetail.Message = TextResources.ViewLogDirectoryNotExist;
            }
        }

        /// <summary>
        /// Archives the files.
        /// </summary>
        /// <param name="viewLogDetail">The view log detail.</param>
        private static void ArchiveFiles(ViewLogModel viewLogDetail)
        {
            var fileName = GetFilePath();
            if (System.IO.File.Exists(fileName))
            {
                var newFileName = Path.GetDirectoryName(fileName) + @"\" + Path.GetFileNameWithoutExtension(fileName) +
                                     "_" + DateTime.Now.ToString("dd-MM-yyyyTHH-mm-ss", CultureInfo.InvariantCulture) + Path.GetExtension(fileName);
                System.IO.File.Move(fileName, newFileName);
                viewLogDetail.Message = TextResources.ViewLogFileArchivedSuccessfully;
            }
            else
            {
                viewLogDetail.Message = TextResources.ViewLogFileNotExist;
            }

        }

        /// <summary>
        /// Gets the file path.
        /// </summary>
        /// <returns>
        /// Return base directory path
        /// </returns>
        private static string GetFilePath()
        {
            var path = ApplicationLogManager.Logger.GetFile(null);
            if (string.IsNullOrWhiteSpace(path))
            {
                path = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\Logs\ApplicationLog.txt";
            }
            return path;
        }

        /// <summary>
        /// Gets the base directory.
        /// </summary>
        /// <returns>
        /// Return base directory name
        /// </returns>
        private static string GetBaseDirectory()
        {
            var filePath = GetFilePath();
            return Path.GetDirectoryName(filePath);
        }

        /// <summary>
        /// Gets the company type options.
        /// </summary>
        /// <returns>Returns list of company type options.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Mvc.SelectListItem.set_Text(System.String)")]
        private static List<SelectListItem> GetViewLogTypeOptions()
        {
            return new List<SelectListItem>
                {
                    new SelectListItem
                        {
                            Text = ViewLogOutputType.Default,
                            Value = ViewLogOutputType.Default
                        },
                    new SelectListItem
                        {
                            Text = ViewLogOutputType.Archive,
                            Value = ViewLogOutputType.Archive
                        },
                        new SelectListItem
                        {
                            Text = ViewLogOutputType.List,
                            Value = ViewLogOutputType.List
                        }
                };
        }

        #endregion
    }
}