using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop report data provider class
    /// </summary>
    public class BookshopReportDataProvider : BusinessBase, IBookshopReportDataProvider
    {
        #region Member variables

        /// <summary>
        /// The bookshop book purchase questionnaire repository
        /// </summary>
        private readonly IBookshopBookPurchaseQuestionnaireRepository _bookshopBookPurchaseQuestionnaireRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopReportDataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookshopBookPurchaseQuestionnaireRepository">The bookshop book purchase questionnaire repository.</param>
        public BookshopReportDataProvider(string subSiteCode, IBookshopBookPurchaseQuestionnaireRepository bookshopBookPurchaseQuestionnaireRepository)
        {
            _bookshopBookPurchaseQuestionnaireRepository = bookshopBookPurchaseQuestionnaireRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the teacher questionnaire report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns bookshop questionnaire report data
        /// </returns>
        public BookshopQuestionnaireReportData GetTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest request)
        {
            if (request != null)
            {
                _bookshopBookPurchaseQuestionnaireRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var endOffSet = GetEndOffset(request.StartOffset, request.PageSize);
                var bookshopTeacherQuestionnaireDetails = _bookshopBookPurchaseQuestionnaireRepository.GetBookshopTeacherQuestionnaireDetails(request.StartDate, request.EndDate, request.StartOffset, endOffSet);
                if (bookshopTeacherQuestionnaireDetails.HasData())
                {
                    var bookshopQuestionnaireReportData = new BookshopQuestionnaireReportData();
                    foreach (DataRow dataRow in bookshopTeacherQuestionnaireDetails.Tables[0].Rows)
                    {
                        var bookshopTeacherQuestionnaire = new BookshopTeacherQuestionnaireDetails
                        {
                            UserId = dataRow.Field<int>("UserId"),
                            FullName = dataRow.Field<string>("FullName"),
                            EmailAddress = dataRow.Field<string>("EmailAddress"),
                            CompanyName = dataRow.Field<string>("CompanyName"),
                            Question = BookshopReportUtility.GetQuestion(dataRow.Field<string>("QuestionCode"), UiCultureCode),
                            Answer = dataRow.Field<string>("Answer"),
                            ProductId = dataRow.Field<string>("ProductId"),
                            ProductName = dataRow.Field<string>("ProductName"),
                            Publisher = dataRow.Field<string>("Publisher"),
                            DateAdded = dataRow.Field<DateTime>("DateAdded").ToString(DateFormat.DateTimeWithMilliseconds, CultureInfo.InvariantCulture)
                        };
                        bookshopQuestionnaireReportData.BookshopTeacherQuestionnaireDetails.Add(bookshopTeacherQuestionnaire);
                    }
                    if (bookshopTeacherQuestionnaireDetails.Tables.Count > 0 && bookshopTeacherQuestionnaireDetails.Tables[1].Rows.Count > 0)
                    {
                        bookshopQuestionnaireReportData.TotalRows = bookshopTeacherQuestionnaireDetails.Tables[1].Rows[0].Field<int>("TotalRows");
                    }
                    return bookshopQuestionnaireReportData;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the end offset.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns end offset
        /// </returns>
        private static int GetEndOffset(int startOffset, int pageSize)
        {
            return startOffset != 0 ? pageSize + startOffset - 1 : pageSize + startOffset;
        }

        #endregion
    }
}
