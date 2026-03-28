using LI.BusinessLayer.AcademicBookshop.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Data.Entity;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Book purchase questionnaire management class
    /// </summary>
    public class BookPurchaseQuestionnaireManagement : BusinessBase, IBookPurchaseQuestionnaireManagement
    {
        #region Member variables

        /// <summary>
        /// The bookshop book purchase questionnaire repository
        /// </summary>
        private readonly IBookshopBookPurchaseQuestionnaireRepository _bookshopBookPurchaseQuestionnaireRepository;

        /// <summary>
        /// The book metadata provider
        /// </summary>
        private readonly IBookMetadataProvider _bookMetadataProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookPurchaseQuestionnaireManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookshopBookPurchaseQuestionnaireRepository">The bookshop book purchase questionnaire repository.</param>
        /// <param name="bookMetadataProvider">The book metadata provider.</param>
        public BookPurchaseQuestionnaireManagement(string subSiteCode, IBookshopBookPurchaseQuestionnaireRepository bookshopBookPurchaseQuestionnaireRepository, IBookMetadataProvider bookMetadataProvider)
        {
            _bookshopBookPurchaseQuestionnaireRepository = bookshopBookPurchaseQuestionnaireRepository;
            _bookMetadataProvider = bookMetadataProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _bookMetadataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _bookMetadataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string Save(BookshopBookPurchaseQuestionnaireRequest request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.Isbn))
            {
                var bookshopBookPurchaseQuestionnaireList = new List<BookshopBookPurchaseQuestionnaire>();
                var bookInfo = _bookMetadataProvider.GetBooksInformation(new List<string> { request.Isbn });
                if (bookInfo != null && bookInfo.Count > 0)
                {
                    var book = bookInfo.First();
                    if (request.Reasons != null && request.Reasons.Count > 0)
                    {
                        foreach (var reason in request.Reasons)
                        {
                            bookshopBookPurchaseQuestionnaireList.Add(AddBookshopBookPurchaseQuestionnaire(book, request.Isbn, request.UserId, BookPurchaseQuestionnaire.RequestReason, reason));
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(request.Subject))
                    {
                        bookshopBookPurchaseQuestionnaireList.Add(AddBookshopBookPurchaseQuestionnaire(book, request.Isbn, request.UserId, BookPurchaseQuestionnaire.PrescribedFor, request.Subject));
                    }
                    if (request.StudyYears != null && request.StudyYears.Count > 0)
                    {
                        foreach (var studyYear in request.StudyYears)
                        {
                            bookshopBookPurchaseQuestionnaireList.Add(AddBookshopBookPurchaseQuestionnaire(book, request.Isbn, request.UserId, BookPurchaseQuestionnaire.StudyYear, studyYear));
                        }
                    }
                    if (request.NumberOfStudents > 0)
                    {
                        bookshopBookPurchaseQuestionnaireList.Add(AddBookshopBookPurchaseQuestionnaire(book, request.Isbn, request.UserId, BookPurchaseQuestionnaire.StudentCount, request.NumberOfStudents.ToString(CultureInfo.InvariantCulture)));
                    }
                    if (request.Semesters != null && request.Semesters.Count > 0)
                    {
                        foreach (var semester in request.Semesters)
                        {
                            bookshopBookPurchaseQuestionnaireList.Add(AddBookshopBookPurchaseQuestionnaire(book, request.Isbn, request.UserId, BookPurchaseQuestionnaire.ForSemester, semester));
                        }
                    }
                    if (IsValidStartDate(request.StartDate))
                    {
                        bookshopBookPurchaseQuestionnaireList.Add(AddBookshopBookPurchaseQuestionnaire(book, request.Isbn, request.UserId, BookPurchaseQuestionnaire.StudySubjectStart, request.StartDate.ToString(DateFormat.ApplicationDefaultShortDateReverse, CultureInfo.InvariantCulture)));
                    }
                    if (bookshopBookPurchaseQuestionnaireList.Count > 0)
                    {
                        _bookshopBookPurchaseQuestionnaireRepository.Save(bookshopBookPurchaseQuestionnaireList);
                        return ResponseStatus.Success;
                    }
                    return ResponseStatus.NoDataFound;
                }
                return ResponseStatus.Failure;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Adds the bookshop book purchase questionnaire.
        /// </summary>
        /// <param name="book">The book.</param>
        /// <param name="isbn">The isbn.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="questionCode">The question code.</param>
        /// <param name="answer">The answer.</param>
        /// <returns>
        /// Returns Bookshop book purchase questionnaire
        /// </returns>
        private static BookshopBookPurchaseQuestionnaire AddBookshopBookPurchaseQuestionnaire(BasketProductMetadata book, string isbn, int userId, string questionCode, string answer)
        {
            var bookshopBookPurchaseQuestionnaire = new BookshopBookPurchaseQuestionnaire
            {
                ProductId = isbn,
                ProductName = book.PrimaryTitle,
                Publisher = book.Publisher,
                UserId = userId,
                QuestionCode = questionCode,
                Answer = answer,
                DateAdded = DateTime.Now
            };
            return bookshopBookPurchaseQuestionnaire;
        }

        /// <summary>
        /// Determines whether the specified start date is valid start date.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <returns>
        /// Return true if the specified start date is valid otherwise, false.
        /// </returns>
        private static bool IsValidStartDate(DateTime startDate)
        {
            var isValid = false;
            var minimumDate = DateTime.Now.AddYears(-3).Date;
            if (startDate != DateTime.MinValue && startDate >= minimumDate)
            {
                isValid = true;
            }
            return isValid;
        }

        #endregion
    }
}
