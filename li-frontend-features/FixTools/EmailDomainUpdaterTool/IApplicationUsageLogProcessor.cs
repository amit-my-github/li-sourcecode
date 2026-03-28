namespace EmailDomainUpdaterTool
{
    /// <summary>
    /// Application Usage Log Processor Interface.
    /// </summary>
    public interface IApplicationUsageLogProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the specified email domain information.
        /// </summary>
        /// <param name="emailDomainInfo">The email domain information.</param>
        void Process(EmailDomainInfo emailDomainInfo);

        /// <summary>
        /// Gets or sets a value indicating whether this instance is solr commit.
        /// </summary>
        /// <value>
        ///  true if this instance is solr commit otherwise false.
        /// </value>
        bool IsSolrCommit { get; set; }

        #endregion
    }
}
