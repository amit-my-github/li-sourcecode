using LI.Logging.Log4NetLogger;
using LI.WebApi.Core.Configuration;
using LI.WebApi.Core.Controllers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;

namespace LI.WebApi.Controllers.Common
{
    /// <summary>
    /// View log controller class
    /// </summary>
    [RoutePrefix("viewlog")]
    public class ViewLogController : BaseApiController
    {
        #region Actions

        /// <summary>
        ///Get log file content
        /// </summary>
        /// <returns>Returns content of log file</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "HttpResponseMessage doesn't support Dispose")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed", Justification = "file parameter is optional in action")]
        [Route("")]
        public IHttpActionResult Get(string token, string file = null)
        {
            if (!string.Equals(token, AppSettingManager.ViewLogToken, StringComparison.Ordinal))
            {
                return Unauthorized(new List<AuthenticationHeaderValue>());
            }
            string fileName = null;
            if (!string.IsNullOrWhiteSpace(file))
            {
                if (file.IndexOf("/", StringComparison.Ordinal) > -1 || file.IndexOf("\\", StringComparison.Ordinal) > -1)
                {
                    return BadRequest();
                }
                fileName = file;
            }
            var resp = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(ShowFileContent(fileName), System.Text.Encoding.UTF8, "text/plain")
                };
            return ResponseMessage(resp);
        }

        /// <summary>
        ///Get the list of log files
        /// </summary>
        /// <returns>Returns list of files</returns>
        [Route("list")]
        [HttpGet]
        public IHttpActionResult List(string token)
        {
            if (!string.Equals(token, AppSettingManager.ViewLogToken, StringComparison.Ordinal))
            {
                return Unauthorized(new List<AuthenticationHeaderValue>());
            }
            var files = ListFiles();
            return files != null && files.Count > 0 ? Ok(files) : (IHttpActionResult)NotFound();
        }

        /// <summary>
        ///Archive the log file
        /// </summary>
        /// <returns>Returns OK if success; otherwise NotFound</returns>
        [Route("archive")]
        [HttpGet]
        public IHttpActionResult Archive(string token)
        {
            if (!string.Equals(token, AppSettingManager.ViewLogToken, StringComparison.Ordinal))
            {
                return Unauthorized(new List<AuthenticationHeaderValue>());
            }
            var status = ArchiveFile();
            return status ? Ok() : (IHttpActionResult) NotFound();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Shows the content of the file.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns>Return content of the file</returns>
        private static string ShowFileContent(string file)
        {
            var fileName = !string.IsNullOrWhiteSpace(file) ? GetBaseDirectory() + @"\" + file : GetFilePath();
            return File.Exists(fileName) ? File.ReadAllText(fileName) : string.Empty;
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
        /// Get the list of the files.
        /// </summary>
        /// <returns>
        /// Returns list of the files
        /// </returns>
        private static List<string> ListFiles()
        {
            var directoryPath = GetBaseDirectory() + @"\";
            if (Directory.Exists(directoryPath))
            {
                var dirInfo = new DirectoryInfo(directoryPath);
                return dirInfo.GetFiles("*.*").OrderByDescending(f => f.LastWriteTime).Select(f => f.Name).ToList();
            }
            return new List<string>();
        }

        /// <summary>
        /// Archive the file.
        /// </summary>
        /// <returns>
        /// Returns true if success; otherwise false
        /// </returns>
        private static bool ArchiveFile()
        {
            var fileName = GetFilePath();
            if (File.Exists(fileName))
            {
                var newFileName = Path.GetDirectoryName(fileName) + @"\" + Path.GetFileNameWithoutExtension(fileName) +
                                     "_" + DateTime.Now.ToString("dd-MM-yyyyTHH-mm-ss", CultureInfo.InvariantCulture) + Path.GetExtension(fileName);
                File.Move(fileName, newFileName);
                return true;
            }
            return false;
        }

        #endregion
    }
}
