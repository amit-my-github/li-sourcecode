using LI.Core.Common.Constants.AcademicBookshop;
using LI.Resources.Localization;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop report utility class
    /// </summary>
    public static class BookshopReportUtility
    {
        #region Methods

        /// <summary>
        /// Gets the question.
        /// </summary>
        /// <param name="questionCode">The question code.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns question
        /// </returns>
        public static string GetQuestion(string questionCode, string uiCultureCode)
        {
            var question = string.Empty;
            if (!string.IsNullOrWhiteSpace(questionCode))
            {
                switch (questionCode)
                {
                    case BookPurchaseQuestionnaire.RequestReason:
                        question = TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireQuestionCodeRequestReason, uiCultureCode);
                        break;
                    case BookPurchaseQuestionnaire.PrescribedFor:
                        question = TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireQuestionCodePrescribedFor, uiCultureCode);
                        break;
                    case BookPurchaseQuestionnaire.StudyYear:
                        question = TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireQuestionCodeStudyYear, uiCultureCode);
                        break;
                    case BookPurchaseQuestionnaire.StudentCount:
                        question = TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireQuestionCodeStudentsCount, uiCultureCode);
                        break;
                    case BookPurchaseQuestionnaire.ForSemester:
                        question = TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireQuestionCodeForSemester, uiCultureCode);
                        break;
                    case BookPurchaseQuestionnaire.StudySubjectStart:
                        question = TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireQuestionCodeStudySubjectStart, uiCultureCode);
                        break;
                }
            }
            return question;
        }

        #endregion
    }
}
