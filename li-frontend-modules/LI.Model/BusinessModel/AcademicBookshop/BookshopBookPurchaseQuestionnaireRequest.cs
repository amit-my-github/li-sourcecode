using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Bookshop book purchase questionnaire request class
    /// </summary>
    public class BookshopBookPurchaseQuestionnaireRequest
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopBookPurchaseQuestionnaireRequest"/> class.
        /// </summary>
        public BookshopBookPurchaseQuestionnaireRequest()
        {
            Reasons = new List<string>();
            StudyYears = new List<string>();
            Semesters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets the reasons.
        /// </summary>
        /// <value>
        /// The reasons.
        /// </value>
        public ICollection<string> Reasons { get; private set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        /// <summary>
        /// Gets the study years.
        /// </summary>
        /// <value>
        /// The study years.
        /// </value>
        public ICollection<string> StudyYears { get; private set; }

        /// <summary>
        /// Gets or sets the number of students.
        /// </summary>
        /// <value>
        /// The number of students.
        /// </value>
        public int NumberOfStudents { get; set; }

        /// <summary>
        /// Gets the semesters.
        /// </summary>
        /// <value>
        /// The semesters.
        /// </value>
        public ICollection<string> Semesters { get; private set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        #endregion
    }
}
