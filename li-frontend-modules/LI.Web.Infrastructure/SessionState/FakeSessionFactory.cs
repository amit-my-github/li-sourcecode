using System;
using System.Collections.Generic;

namespace LI.Web.Infrastructure.SessionState
{
    /// <summary>
    /// Fake session factory class
    /// </summary>
    public class FakeSessionFactory : ISessionFactory
    {
        #region Member variables

        /// <summary>
        /// The session store
        /// </summary>
        private static Dictionary<string, object> _sessionStore;

        /// <summary>
        /// The locker
        /// </summary>
        private static readonly System.Threading.ReaderWriterLockSlim Locker = new System.Threading.ReaderWriterLockSlim();

        /// <summary>
        /// The timeout
        /// </summary>
        private static int _timeout = 20;
        
        /// <summary>
        /// The session identifier
        /// </summary>
        private static string _sessionId = Guid.NewGuid().ToString();

        #endregion

        #region Properties

        /// <summary>
        /// Gets the session identifier.
        /// </summary>
        /// <value>
        /// The session identifier.
        /// </value>
        public string SessionId { get { return _sessionId; } }

        /// <summary>
        /// Gets or sets the timeout.
        /// </summary>
        /// <value>
        /// The timeout.
        /// </value>
        public int Timeout
        {
            get { return _timeout; }
            set { _timeout = value; }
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
            return GetSessionItem(key, default(T));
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
            return GetSessionItem(key, defaultValue);
        }

        /// <summary>
        /// Sets session data for the specified key
        /// </summary>
        /// <typeparam name="T">The type T</typeparam>
        /// <param name="key">The session key.</param>
        /// <param name="value">The session value.</param>
        public void SetItem<T>(string key, T value)
        {
            SetSessionItem(key, value);
        }

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        public void Remove(string key)
        {
            Locker.EnterWriteLock();
            try
            {
                if (_sessionStore != null && _sessionStore.ContainsKey(key))
                {
                    _sessionStore.Remove(key);
                }
            }
            finally
            {
                Locker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Abandons this instance.
        /// </summary>
        public void Abandon()
        {
            Locker.EnterWriteLock();
            try
            {
                _sessionStore = null;
                _sessionId = Guid.NewGuid().ToString();
            }
            finally
            {
                Locker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Clears this instance.
        /// </summary>
        public void Clear()
        {
            Locker.EnterWriteLock();
            try
            {
                _sessionStore.Clear();
                _sessionId = Guid.NewGuid().ToString();
            }
            finally
            {
                Locker.ExitWriteLock();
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
            return false;
        }

        /// <summary>
        /// Gets the session item.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>
        /// Returns T
        /// </returns>
        private static T GetSessionItem<T>(string key, T defaultValue)
        {
            Locker.EnterReadLock();
            try
            {
                if (_sessionStore != null && _sessionStore.ContainsKey(key))
                {
                    return (T)_sessionStore[key];
                }
                return defaultValue;
            }
            finally
            {
                Locker.ExitReadLock();
            }
        }

        /// <summary>
        /// Sets the session item.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        private static void SetSessionItem<T>(string key, T value)
        {
            Locker.EnterWriteLock();
            try
            {
                if (_sessionStore == null)
                {
                    _sessionStore = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                }
                if (_sessionStore.ContainsKey(key))
                {
                    _sessionStore[key] = value;
                }
                else
                {
                    _sessionStore.Add(key, value);
                }
            }
            finally
            {
                Locker.ExitWriteLock();
            }
        }

        #endregion
        
    }
}
