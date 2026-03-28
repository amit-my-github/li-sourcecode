namespace LI.Web.ViewModel.Logging.SearchSession
{
    /// <summary>
    /// User satisfaction score view model class
    /// </summary>
    public class UserSatisfactionScoreViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search session identifier.
        /// </summary>
        /// <value>
        /// The search session identifier.
        /// </value>
        public string SearchSessionId { get; set; }

        /// <summary>
        /// Gets or sets the score.
        /// </summary>
        /// <value>
        /// The score.
        /// </value>
        public int SatisfactionScore { get; set; }

        #endregion
    }
}