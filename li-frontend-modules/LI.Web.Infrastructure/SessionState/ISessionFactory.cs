namespace LI.Web.Infrastructure.SessionState
{
    /// <summary>
    /// Interface for the session factory.
    /// </summary>
    public interface ISessionFactory
    {
        #region Properties
        
        /// <summary>
        /// Gets the session identifier.
        /// </summary>
        /// <value>
        /// The session identifier.
        /// </value>
        string SessionId { get; }

        /// <summary>
        /// Gets or sets the timeout.
        /// </summary>
        /// <value>
        /// The timeout.
        /// </value>
        int Timeout { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the specified key from the session.
        /// </summary>
        /// <typeparam name="T">The type - T</typeparam>
        /// <param name="key">The session key.</param>
        /// <returns>
        /// Returns session data
        /// </returns>
        T GetItem<T>(string key);

        /// <summary>
        /// Gets the specified key from the session.
        /// </summary>
        /// <typeparam name="T">The type - T</typeparam>
        /// <param name="key">The session key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>
        /// Returns Returns session data
        /// </returns>
        T GetItem<T>(string key, T defaultValue);

        /// <summary>
        /// Sets session data for the specified key
        /// </summary>
        /// <typeparam name="T">The type T</typeparam>
        /// <param name="key">The session key.</param>
        /// <param name="value">The session value.</param>
        void SetItem<T>(string key, T value);

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        void Remove(string key);

        /// <summary>
        /// Abandons this instance.
        /// </summary>
        void Abandon();

        /// <summary>
        /// Clears this instance.
        /// </summary>
        void Clear();

        /// <summary>
        /// Determines whether current session state is read only.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if current session state is read only; otherwise, <c>false</c>.
        /// </returns>
        bool IsReadOnly();

        #endregion
    }
}
