using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for the book purchase questionnaire management.
    /// </summary>
    public interface IBookPurchaseQuestionnaireManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string Save(BookshopBookPurchaseQuestionnaireRequest request);

        #endregion
    }
}
