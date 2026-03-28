using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;

namespace LI.Web.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Book purchase questionnaire answer view model class
    /// </summary>
    public class BookPurchaseQuestionnaireAnswerViewModel
    {
        #region  Properties

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [InputValidation]
        [MaximumLength(BookshopBookPurchaseQuestionnaire.Answer, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.BookshopPurchaseQuestionnaireInvalidMaxLengthMessage))]
        public string Value { get; set; }

        #endregion
    }
}