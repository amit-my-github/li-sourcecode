using System;
using System.Collections.Generic;

namespace LI.Web.Infrastructure.ApplicationState
{
    /// <summary>
    /// Fact Application Factory class
    /// </summary>
    public class FakeApplicationFactory : IApplicationFactory
    {
        #region Member variables

        /// <summary>
        /// The session store
        /// </summary>
        private static Dictionary<string, object> _applicationStore;

        /// <summary>
        /// The locker
        /// </summary>
        private static readonly System.Threading.ReaderWriterLockSlim Locker = new System.Threading.ReaderWriterLockSlim();

        #endregion

        #region Methods

        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T">The Type - T</typeparam>
        /// <param name="key">The Application key.</param>
        /// <returns>Returns Application Data</returns>
        public T GetItem<T>(string key)
        {
            return GetApplicationItem(key, default(T));
        }

        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T">The Type - T</typeparam>
        /// <param name="key">The Application key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>Returns Application Data</returns>
        public T GetItem<T>(string key, T defaultValue)
        {
            return GetApplicationItem(key, defaultValue);
        }

        /// <summary>
        /// Sets the item.
        /// </summary>
        /// <typeparam name="T">The type T</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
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
                if (_applicationStore != null && _applicationStore.ContainsKey(key))
                {
                    _applicationStore.Remove(key);
                }
            }
            finally
            {
                Locker.ExitWriteLock();
            }
        }

        /// <summary>
        /// RemoveAll
        /// </summary>
        public void RemoveAll()
        {
            Locker.EnterWriteLock();
            try
            {
                _applicationStore.Clear();
            }
            finally
            {
                Locker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the application item.
        /// </summary>
        /// <typeparam name="T">The Type - T</typeparam>
        /// <param name="key">The Application key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>Returns Application Data</returns>
        private static T GetApplicationItem<T>(string key, T defaultValue)
        {
            Locker.EnterReadLock();
            try
            {
                if (_applicationStore != null && _applicationStore.ContainsKey(key))
                {
                    return (T)_applicationStore[key];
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
        /// <typeparam name="T">The type - T</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        private static void SetSessionItem<T>(string key, T value)
        {
            Locker.EnterWriteLock();
            try
            {
                if (_applicationStore == null)
                {
                    _applicationStore = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                }
                if (_applicationStore.ContainsKey(key))
                {
                    _applicationStore[key] = value;
                }
                else
                {
                    _applicationStore.Add(key, value);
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
