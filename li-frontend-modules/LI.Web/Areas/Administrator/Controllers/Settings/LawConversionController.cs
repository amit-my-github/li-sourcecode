using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Settings;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Settings;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using OfficeOpenXml;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Settings
{
    /// <summary>
    /// Law conversion controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class LawConversionController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The excel columns
        /// </summary>
        private IDictionary<string, string> _excelColumns;

        /// <summary>
        /// The law conversion service proxy
        /// </summary>
        private ILawConversionServiceProxy _lawConversionServiceProxy;

        /// <summary>
        /// The separator
        /// </summary>
        private const string Separator = "||";

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the law conversion service.
        /// </summary>
        /// <value>
        /// The law conversion service.
        /// </value>
        public ILawConversionServiceProxy LawConversionService
        {
            get
            {
                return _lawConversionServiceProxy ?? (_lawConversionServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawConversionServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _lawConversionServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for law conversion page.
        /// </summary>
        /// <returns>Returns view</returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the law conversions.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetLawConversions(int pageNumber, string searchText)
        {
            var lawConversionViewModel = new LawConversionViewModel();
            var lawConversions = LawConversionService.GetLawConversions(pageNumber, searchText);
            if (lawConversions != null)
            {
                lawConversionViewModel = Mapper.Map<LawConversionResponse, LawConversionViewModel>(lawConversions);
            }
            return Json(lawConversionViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Imports the excel for law conversion.
        /// </summary>
        /// <returns>Returns the view for import.</returns>
        public ActionResult Import()
        {
            return View();
        }

        /// <summary>
        /// Imports the law conversions.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult ImportLawConversions(HttpPostedFileBase file)
        {
            var lawConversionExcelDataViewModel = new LawConversionExcelDataViewModel();
            if (file == null)
            {
                lawConversionExcelDataViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminLawConversionImportFileNotSelected };
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(file.FileName) && (string.Equals(System.IO.Path.GetExtension(file.FileName), FileExtension.Excel, StringComparison.OrdinalIgnoreCase) || string.Equals(System.IO.Path.GetExtension(file.FileName), FileExtension.BinaryExcel, StringComparison.OrdinalIgnoreCase)))
                {
                    using (var package = new ExcelPackage(file.InputStream))
                    {
                        if (package.Workbook.Worksheets.Count > 0)
                        {
                            var worksheet = package.Workbook.Worksheets.First();
                            var lawConversionExcelData = new List<LawConversionExcelDataViewModel>();
                            Initialize();
                            if (IsValidExcel(worksheet))
                            {
                                GetLawConversions(worksheet, lawConversionExcelData);
                                if (lawConversionExcelData.HasItem())
                                {
                                    var status = LawConversionService.Import(Mapper.Map<ICollection<LawConversionExcelDataViewModel>, ICollection<LawConversionExcelData>>(lawConversionExcelData));
                                    lawConversionExcelDataViewModel.FrontEndActionMessageViewModel = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminLawConversionImportSuccessMessage } : new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminLawConversionImportFailureMessage };
                                }
                                else
                                {
                                    lawConversionExcelDataViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminLawConversionImportNoDataFound };
                                }
                            }
                            else
                            {
                                lawConversionExcelDataViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminLawConversionInvalidImportFile };
                            }
                        }
                    }
                }
                else
                {
                    lawConversionExcelDataViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminLawConversionImportFileSupported };
                }
            }
            return View("import", lawConversionExcelDataViewModel);
        }

        /// <summary>
        /// Gets the law conversion.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the law conversion data based on identifier.</returns>
        public ActionResult GetLawConversion(int id)
        {
            if (id > 0)
            {
                var response = LawConversionService.GetLawConversionById(id);
                if (response != null)
                {
                    var lawConversionViewModel = Mapper.Map<LawConversion, EditLawConversionViewModel>(response);
                    return View("EditLawConversion", lawConversionViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Updates the law conversion data.
        /// </summary>
        /// <param name="editLawConversionViewModel">The edit law conversion view model.</param>
        /// <returns>Returns the Action result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(EditLawConversionViewModel editLawConversionViewModel)
        {
            if (ModelState.IsValid && editLawConversionViewModel != null)
            {
                var request = Mapper.Map<EditLawConversionViewModel, SaveLawConversionRequest>(editLawConversionViewModel);
                var status = LawConversionService.UpdateLawConversion(request);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index");
                }
                editLawConversionViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminLawConversionUpdateFailureMessage };
            }
            return View("EditLawConversion", editLawConversionViewModel);
        }

        /// <summary>
        /// Loads the delete light box.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="fromSearchNumber">From search number.</param>
        /// <returns>
        /// Returns the Action result.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteLightBox(int id, string fromSearchNumber)
        {
            if (id > 0)
            {
                var deleteLawConversionViewModel = new DeleteLawConversionViewModel
                {
                    Id = id,
                    FromSearchNumber = fromSearchNumber,
                };
                return PartialView(PartialViewPath.DeleteLawConversion, deleteLawConversionViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Deletes the specified law conversion.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the action result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (id > 0)
            {
                var status = LawConversionService.DeleteLawConversion(id);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Exports this instance.
        /// </summary>
        /// <returns>Returns the action result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Export()
        {
            var fileLocation = LawConversionService.Export();
            return Json(fileLocation, ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Initializes the dependencies.
        /// </summary>
        private void Initialize()
        {
            _excelColumns = new Dictionary<string, string>
            {
                {LawConversionExcelColumnName.FromSearchNumber, string.Empty},
                {LawConversionExcelColumnName.ToSearchNumber, string.Empty},
                {LawConversionExcelColumnName.FromLabel, string.Empty},
                {LawConversionExcelColumnName.ToLabel, string.Empty},
                {LawConversionExcelColumnName.FromLawName, string.Empty},
                {LawConversionExcelColumnName.ToLawName, string.Empty},
                {LawConversionExcelColumnName.Subject, string.Empty},
                {LawConversionExcelColumnName.Comment, string.Empty},
                {LawConversionExcelColumnName.ToLabelDecree, string.Empty},
                {LawConversionExcelColumnName.ToSearchNumberDecree, string.Empty},
                {LawConversionExcelColumnName.Id, string.Empty}
            };
        }

        /// <summary>
        /// Gets the law conversion list.
        /// </summary>
        /// <param name="lawConversionList">The law conversion list.</param>
        /// <param name="row">The row.</param>
        /// <param name="worksheet">The worksheet.</param>
        private void GetLawConversionList(ICollection<LawConversionExcelDataViewModel> lawConversionList, string row, ExcelWorksheet worksheet)
        {
            var fromLabel = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.FromLabel] + row].Text;
            var fromArticles = fromLabel.Split(new[] { Separator }, StringSplitOptions.RemoveEmptyEntries);
            var toLabel = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.ToLabel] + row].Text;
            var toLabelDecree = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.ToLabelDecree] + row].Text;
            var idText = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.Id] + row].Text;
            int? id = null;
            if (!string.IsNullOrWhiteSpace(idText) && idText.IsNumeric() && int.TryParse(idText, NumberStyles.None, CultureInfo.InvariantCulture, out var numericId) && numericId > 0)
            {
                id = numericId;
            }
            if (!string.IsNullOrWhiteSpace(toLabel))
            {
                var toArticles = toLabel.Split(new []{ Separator }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var fromArticle in fromArticles)
                {
                    foreach (var toArticle in toArticles)
                    {
                        var lawConversionData = new LawConversionExcelDataViewModel
                        {
                            FromSearchNumber = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.FromSearchNumber] + row].Text,
                            ToSearchNumber = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.ToSearchNumber] + row].Text,
                            FromLabel = fromArticle.Trim(),
                            ToLabel = toArticle.Trim(),
                            FromLawName = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.FromLawName] + row].Text,
                            ToLawName = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.ToLawName] + row].Text,
                            FromType = LawConversionType.Law,
                            ToType = LawConversionType.Law,
                            Subject = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.Subject] + row].Text,
                            Comment = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.Comment] + row].Text,
                            Id = id
                        };
                        lawConversionList.Add(lawConversionData);
                    }
                }
            }
            if (!string.IsNullOrWhiteSpace(toLabelDecree))
            {
                var toArticles = toLabelDecree.Split(new[] { Separator }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var fromArticle in fromArticles)
                {
                    foreach (var toArticle in toArticles)
                    {
                        var lawConversionData = new LawConversionExcelDataViewModel
                        {
                            FromSearchNumber = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.FromSearchNumber] + row].Text,
                            ToSearchNumber = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.ToSearchNumberDecree] + row].Text,
                            FromLabel = fromArticle.Trim(),
                            ToLabel = toArticle.Trim(),
                            FromLawName = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.FromLawName] + row].Text,
                            ToLawName = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.ToLawName] + row].Text,
                            FromType = LawConversionType.Law,
                            ToType = LawConversionType.Decree,
                            Subject = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.Subject] + row].Text,
                            Comment = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.Comment] + row].Text,
                            Id = id
                        };
                        lawConversionList.Add(lawConversionData);
                    }
                }
            }
            if (string.IsNullOrWhiteSpace(toLabelDecree) && string.IsNullOrWhiteSpace(toLabel))
            {
                foreach (var fromArticle in fromArticles)
                {
                    var lawConversionData = new LawConversionExcelDataViewModel
                    {
                        FromSearchNumber = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.FromSearchNumber] + row].Text,
                        ToSearchNumber = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.ToSearchNumber] + row].Text,
                        FromLabel = fromArticle.Trim(),
                        FromLawName = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.FromLawName] + row].Text,
                        ToLawName = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.ToLawName] + row].Text,
                        FromType = LawConversionType.Law,
                        Subject = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.Subject] + row].Text,
                        Comment = worksheet.Cells[_excelColumns[LawConversionExcelColumnName.Comment] + row].Text,
                        Id = id
                    };
                    lawConversionList.Add(lawConversionData);
                }
            }
        }

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="lawConversionExcelData">The law conversion excel data.</param>
        private void GetLawConversions(ExcelWorksheet worksheet, ICollection<LawConversionExcelDataViewModel> lawConversionExcelData)
        {
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
            foreach (var firstRowCell in worksheet.Cells[worksheet.Dimension.Start.Row, worksheet.Dimension.Start.Column, 1, worksheet.Dimension.End.Column])
            {
                if (_excelColumns.ContainsKey(firstRowCell.Text.Trim()))
                {
                    _excelColumns[firstRowCell.Text.Trim()] = firstRowCell.Address.Substring(0, firstRowCell.Address.Length - 1);
                }
            }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
            for (var excelRow = 2; excelRow <= worksheet.Dimension.End.Row; excelRow++)
            {
                var row = excelRow.ToString(CultureInfo.InvariantCulture);
                GetLawConversionList(lawConversionExcelData, row, worksheet);
            }
        }

        /// <summary>
        /// Determines whether the specified excel is valid or not.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <returns>
        /// Returns true if it is valid excel; otherwise false.
        /// </returns>
        private bool IsValidExcel(ExcelWorksheet worksheet)
        {
            var isValid = false;
            if (worksheet.Dimension != null)
            {
                var worksheetCells = worksheet.Cells[worksheet.Dimension.Start.Row, worksheet.Dimension.Start.Column, 1, worksheet.Dimension.End.Column];
                var excelColumnNames = worksheetCells.Select(x => x.Value?.ToString()).ToList();
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                foreach (var column in _excelColumns)
                {
                    if(!string.Equals(column.Key, LawConversionExcelColumnName.Id, StringComparison.OrdinalIgnoreCase))
                    {
                        isValid = excelColumnNames.Contains(column.Key);
                        if (!isValid) break;
                    }
                }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
            }
            return isValid;
        }

        #endregion
    }
}