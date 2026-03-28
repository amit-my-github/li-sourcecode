using LI.Data.Entity;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Interface for the bookshop book purchase questionnaire repository.
    /// </summary>
    public interface IBookshopBookPurchaseQuestionnaireRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the specified bookshop book purchase questionnaires.
        /// </summary>
        /// <param name="bookshopBookPurchaseQuestionnaires">The bookshop book purchase questionnaires.</param>
        void Save(ICollection<BookshopBookPurchaseQuestionnaire> bookshopBookPurchaseQuestionnaires);

        /// <summary>
        /// Deletes the by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserIds(ICollection<int> userIds);

        /// <summary>
        /// Gets the bookshop teacher questionnaire details.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="endOffset">The end offset.</param>
        /// <returns>
        /// Returns bookshop teacher questionnaire details
        /// </returns>
        DataSet GetBookshopTeacherQuestionnaireDetails(DateTime startDate, DateTime endDate, int startOffset, int endOffset);

        #endregion
    }
}
