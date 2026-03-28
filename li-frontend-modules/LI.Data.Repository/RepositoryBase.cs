namespace LI.Data.Repository
{
    /// <summary>
    /// Repository base class
    /// </summary>
    public abstract class RepositoryBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        public string ConnectionString { get; set; }

        #endregion
    }
}
