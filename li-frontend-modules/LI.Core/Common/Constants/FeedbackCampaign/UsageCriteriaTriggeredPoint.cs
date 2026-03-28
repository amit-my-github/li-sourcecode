namespace LI.Core.Common.Constants.FeedbackCampaign
{
    /// <summary>
    /// Usage criteria triggered point class
    /// </summary>
    public static class UsageCriteriaTriggeredPoint
    {
        #region Constants

        /// <summary>
        /// The search with filter. In current search session, user has done 2 search queries (EventID 220) AND clicked on at least 2 documents (EventID 224) AND has done a maximum of 2 pagination (EventID 228, so the moment 41th result appears user is disqualified) AND the last logged search session related event has been at least 12 seconds ago.
        /// </summary>
        public const string SearchWithFilter = "SEARCH_WITH_FILTER";

        /// <summary>
        /// The search without filter. In current search session, user has done at least 1 search query (EventID 220) AND at least 2 filters (EventID 223) AND clicked on at least 3 documents (EventID 224) AND has done a maximum of 1 pagination (EventID 228) AND the last logged search session related event has been at least 12 seconds ago.
        /// </summary>
        public const string SearchWithoutFilter = "SEARCH_WITHOUT_FILTER";

        #endregion
    }
}
