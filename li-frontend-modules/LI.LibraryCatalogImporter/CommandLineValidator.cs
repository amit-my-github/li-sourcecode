using LI.BusinessLayer.Company;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.LibraryCatalogImporter.Common;
using LI.LibraryCatalogImporter.Log;
using System;

namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// Command Line Validator Class.
    /// </summary>
    public class CommandLineValidator : ICommandLineValidator
    {

        #region Member variables

        /// <summary>
        /// The company detail
        /// </summary>
        private readonly ICompanyDetail _companyDetail;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private readonly IDirectoryWrapper _directoryWrapper;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The user detail provider
        /// </summary>
        private readonly IUserDetailProvider _userDetailProvider;

        #endregion

        #region Constructor and finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandLineValidator" /> class.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="userDetailProvider">The user detail provider.</param>
        /// <param name="directoryWrapper">The directory wrapper.</param>
        public CommandLineValidator(ICompanyDetail companyDetail, ILogger logger, IFileWrapper fileWrapper, ISubSiteInformation subSiteInformation, IUserDetailProvider userDetailProvider, IDirectoryWrapper directoryWrapper)
        {
            _companyDetail = companyDetail;
            _logger = logger;
            _fileWrapper = fileWrapper;
            _subSiteInformation = subSiteInformation;
            _userDetailProvider = userDetailProvider;
            _directoryWrapper = directoryWrapper;
        }

        #endregion

        /// <summary>
        /// Parses the specified arguments.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="mode">The mode.</param>
        /// <param name="importFilePath">The file path.</param>
        /// <param name="imageLookupPath">The image lookup path.</param>
        /// <param name="importType">Type of the import.</param>
        /// <param name="pdfLookupPath">The PDF lookup path.</param>
        /// <returns>
        /// returns true, if all command line arguments are valid, otherwise false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        public bool Validate(int companyId, string mode, string importFilePath, string imageLookupPath, string importType, string pdfLookupPath)
        {
            if (!(string.Equals(mode, ExecutionModeType.ReadOnly, StringComparison.OrdinalIgnoreCase) || string.Equals(mode, ExecutionModeType.Process, StringComparison.OrdinalIgnoreCase)))
            {
                _logger.Error(new LogData { Message = @"[Mode]: Argument supplied by the user is invalid!." });
                return false;
            }
            if (!_fileWrapper.Exists(importFilePath))
            {
                _logger.Error(new LogData { Message = $"{importFilePath} file does not exist!." });
                return false;
            }
            if (!string.Equals(importType, ParseType.Adlib, StringComparison.OrdinalIgnoreCase) && !_directoryWrapper.Exists(imageLookupPath))
            {
                _logger.Error(new LogData { Message = $"{imageLookupPath} directory does not exist!." });
                return false;
            }
            if (string.Equals(importType, ParseType.BibisVanTraa, StringComparison.OrdinalIgnoreCase) && !_directoryWrapper.Exists(pdfLookupPath))
            {
                _logger.Error(new LogData { Message = $"{pdfLookupPath} directory does not exist!" });
                return false;
            }
            var fileExtensions = System.IO.Path.GetExtension(importFilePath);
            if (fileExtensions != null && !string.Equals(fileExtensions, FileExtension.Excel, StringComparison.OrdinalIgnoreCase))
            {
                _logger.Error(new LogData { Message = $"{fileExtensions } file extension does not supported!." });
                return false;
            }
            GlobalSetting.DefaultSiteCode = _subSiteInformation.GetDefaultSite().Code;
            _companyDetail.SubSiteCode = GlobalSetting.DefaultSiteCode;
            GlobalSetting.CompanyName = _companyDetail.GetCompanyName(companyId);
            if (string.IsNullOrWhiteSpace(GlobalSetting.CompanyName))
            {
                _logger.Error(new LogData { Message = @"Company does not exist in our system!." });
                return false;
            }
            _userDetailProvider.SubSiteCode = GlobalSetting.DefaultSiteCode;
            GlobalSetting.CompanyId = companyId;
            var catalogAdmin = _userDetailProvider.GetLibraryCatalogAdminUser(companyId);
            if (catalogAdmin != null)
            {
                GlobalSetting.UserId = catalogAdmin.UserID;
                GlobalSetting.UserEmail = catalogAdmin.Email;
            }
            return true;
        }
    }
}