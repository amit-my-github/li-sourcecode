namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Scenario search class
    /// </summary>
    public class ScenarioSearch
    {
        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }
        
        /// <summary>
        /// Gets or sets the special feature.
        /// </summary>
        /// <value>
        /// The special feature.
        /// </value>
        public string SpecialFeature { get; set; }

        /// <summary>
        /// Gets or sets the scenario feedback text.
        /// </summary>
        /// <value>
        /// The scenario feedback text.
        /// </value>
        public string ScenarioFeedbackText { get; set; }

        /// <summary>
        /// Gets or sets the remaining search text.
        /// </summary>
        /// <value>
        /// The remaining search text.
        /// </value>
        public string RemainingSearchText { get; set; }
    }
}