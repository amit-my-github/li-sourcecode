using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Extend license viewModel class
    /// </summary>
    public class AddToCartViewModel
    {
        #region  Properties

        /// <summary>
        /// Initializes a new instance of the <see cref="AddToCartViewModel"/> class.
        /// </summary>
        public AddToCartViewModel()
        {
            BookDetails = new Book();
            ReasonList = new List<SelectListItem>();
            Reasons = new List<BookPurchaseQuestionnaireAnswerViewModel>();
            StudyYearList = new List<SelectListItem>();
            StudyYears = new List<BookPurchaseQuestionnaireAnswerViewModel>();
            SemesterList = new List<SelectListItem>();
            Semesters = new List<BookPurchaseQuestionnaireAnswerViewModel>();
        }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the book details.
        /// </summary>
        /// <value>
        /// The book details.
        /// </value>
        public Book BookDetails { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is teacher.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is teacher; otherwise, <c>false</c>.
        /// </value>
        public bool IsTeacher { get; set; }

        /// <summary>
        /// Gets the reason list.
        /// </summary>
        /// <value>
        /// The reason list.
        /// </value>
        public ICollection<SelectListItem> ReasonList { get; private set; }

        /// <summary>
        /// Gets the reasons.
        /// </summary>
        /// <value>
        /// The reasons.
        /// </value>
        public ICollection<BookPurchaseQuestionnaireAnswerViewModel> Reasons { get; private set; }


        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>        
        [Mandatory]
        [InputValidation]
        [MaximumLength(BookshopBookPurchaseQuestionnaire.Answer, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.BookshopPurchaseQuestionnaireInvalidMaxLengthMessage))]
        public string Subject { get; set; }

        /// <summary>
        /// Gets the study year list.
        /// </summary>
        /// <value>
        /// The study year list.
        /// </value>
        public ICollection<SelectListItem> StudyYearList { get; private set; }

        /// <summary>
        /// Gets the study years.
        /// </summary>
        /// <value>
        /// The study years.
        /// </value>
        public ICollection<BookPurchaseQuestionnaireAnswerViewModel> StudyYears { get; private set; }

        /// <summary>
        /// Gets the semester list.
        /// </summary>
        /// <value>
        /// The semester list.
        /// </value>
        public ICollection<SelectListItem> SemesterList { get; private set; }

        /// <summary>
        /// Gets the semesters.
        /// </summary>
        /// <value>
        /// The semesters.
        /// </value>
        public ICollection<BookPurchaseQuestionnaireAnswerViewModel> Semesters { get; private set; }

        /// <summary>
        /// Gets or sets the number of students.
        /// </summary>
        /// <value>
        /// The number of students.
        /// </value>        
        [Mandatory]
        [InputValidation]
        [MaximumLength(BookshopBookPurchaseQuestionnaire.Answer, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.BookshopPurchaseQuestionnaireInvalidMaxLengthMessage))]
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.BookshopPurchaseQuestionnaireStudentCountInvalidMessage))]
        public int NumberOfStudents { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>        
        [Mandatory]
        [InputValidation]
        [MaximumLength(BookshopBookPurchaseQuestionnaire.Answer, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.BookshopPurchaseQuestionnaireInvalidMaxLengthMessage))]
        public string StartDate { get; set; }

        #endregion
    }
}