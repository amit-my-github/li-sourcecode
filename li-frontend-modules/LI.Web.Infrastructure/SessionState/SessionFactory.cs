using System.Web;

namespace LI.Web.Infrastructure.SessionState
{
    /// <summary>
    /// Class implementing ISessionFactory - For web sessions
    /// </summary>
    public class SessionFactory : ISessionFactory
    {
        #region Properties

        /// <summary>
        /// Gets the session identifier.
        /// </summary>
        /// <value>
        /// The session identifier.
        /// </value>
        public string SessionId
        {
            get { return HttpContext.Current.Session.SessionID; }
        }

        /// <summary>
        /// Gets or sets the timeout.
        /// </summary>
        /// <value>
        /// The timeout.
        /// </value>
        public int Timeout
        {
            get { return HttpContext.Current.Session.Timeout; }
            set { HttpContext.Current.Session.Timeout = value; }
        }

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
        public T GetItem<T>(string key)
        {
            if (HttpContext.Current != null && HttpContext.Current.Session!=null && HttpContext.Current.Session[key] != null)
                return (T)HttpContext.Current.Session[key];
            return default(T);
        }

        /// <summary>
        /// Gets the specified key from the session.
        /// </summary>
        /// <typeparam name="T">The type - T</typeparam>
        /// <param name="key">The session key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>
        /// Returns Returns session data
        /// </returns>
        public T GetItem<T>(string key, T defaultValue)
        {
            if (HttpContext.Current != null && HttpContext.Current.Session[key] != null)
                return (T)HttpContext.Current.Session[key];
            return defaultValue;
        }

        /// <summary>
        /// Sets session data for the specified key
        /// </summary>
        /// <typeparam name="T">The type T</typeparam>
        /// <param name="key">The session key.</param>
        /// <param name="value">The session value.</param>
        public void SetItem<T>(string key, T value)
        {
            if (HttpContext.Current != null)
            {
                HttpContext.Current.Session[key] = value;
            }
        }

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        public void Remove(string key)
        {
            if (HttpContext.Current != null)
            {
                HttpContext.Current.Session.Remove(key);
            }
        }

        /// <summary>
        /// Abandons this instance.
        /// </summary>
        public void Abandon()
        {
            if (HttpContext.Current != null)
            {
                HttpContext.Current.Session.Abandon();
            }
        }

        /// <summary>
        /// Clears this instance.
        /// </summary>
        public void Clear()
        {
            if (HttpContext.Current != null)
            {
                HttpContext.Current.Session.Clear();
            }
        }

        /// <summary>
        /// Determines whether current session state is read only.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if current session state is read only; otherwise, <c>false</c>.
        /// </returns>
        public bool IsReadOnly()
        {
            return HttpContext.Current != null && HttpContext.Current.Session.IsReadOnly;
        }

        #endregion
    }
}
