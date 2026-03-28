namespace EmailDomainUpdaterTool.Mapping
{
    /// <summary>
    /// Email Domain Mapping Class.
    /// </summary>
    public static class EmailDomainMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            DataRowToObjectMapping.Configure();
        }

        #endregion
    }
}
