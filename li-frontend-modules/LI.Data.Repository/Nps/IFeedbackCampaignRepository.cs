namespace LI.Data.Repository.Nps
{
    /// <summary>
    /// interface feedback campaign repository
    /// </summary>
    public interface IFeedbackCampaignRepository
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
        /// Gets the identifier by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Return feedback campaign id
        /// </returns>
        long GetIdByCode(string code);

        #endregion
    }
}
