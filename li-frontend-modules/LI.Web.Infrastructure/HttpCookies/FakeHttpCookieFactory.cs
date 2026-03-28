using LI.Core.Security.Cryptography;
using System;
using System.Collections.Generic;

namespace LI.Web.Infrastructure.HttpCookies
{
    /// <summary>
    /// Fake HttpCookieFactory class
    /// </summary>
    public class FakeHttpCookieFactory : IHttpCookieFactory
    {
        #region Member variables

        /// <summary>
        /// The session store
        /// </summary>
        private static Dictionary<string, FakeHttpCookie> _cookieStore;

        /// <summary>
        /// The locker
        /// </summary>
        private static readonly System.Threading.ReaderWriterLockSlim Locker = new System.Threading.ReaderWriterLockSlim();

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether [does browser support cookie].
        /// </summary>
        /// <value>
        /// <c>true</c> if [does browser support cookie]; otherwise, <c>false</c>.
        /// </value>
        public bool DoesBrowserSupportCookie
        {
            get { return true; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>Returns Cookies value</returns>
        public string GetValue(string key)
        {
            return GetValue(key, string.Empty);
        }

        /// <summary>
        /// gets the value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns>Returns Cookies value or default value</returns>
        public string GetValue(string key, string defaultValue)
        {
            Locker.EnterReadLock();
            try
            {
                if (_cookieStore != null && _cookieStore.ContainsKey(key))
                {
                    var cookieValue = _cookieStore[key];
                    if (cookieValue.Expiry != DateTime.MinValue && cookieValue.Expiry < DateTime.Now)
                    {
                        return defaultValue;
                    }
                    return cookieValue.Value;
                }
                return defaultValue;
            }
            finally
            {
                Locker.ExitReadLock();
            }
        }

        /// <summary>
        /// Gets the decrypted value.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>Returns Cookies value</returns>
        public string GetDecryptedValue(string key)
        {
            return GetDecryptedValue(key, string.Empty);
        }

        /// <summary>
        /// gets the decrypted value value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns>Returns Cookies decrypted value or default value</returns>
        public string GetDecryptedValue(string key, string defaultValue)
        {
            var value = GetValue(key, defaultValue);
            if (!string.IsNullOrWhiteSpace(value) && !string.Equals(defaultValue, value, StringComparison.Ordinal))
            {
                return CryptoServiceProvider.DecryptAES(value);
            }
            return value;
        }

        /// <summary>
        /// Adds the cookie.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public void Add(string key, string value)
        {
            Add(key, value, DateTime.MinValue);
        }

        /// <summary>
        /// Adds the cookie.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value of cookie.</param>
        /// <param name="expire">The expiry of cookie.</param>
        public void Add(string key, string value, DateTime expire)
        {
            Locker.EnterWriteLock();
            try
            {
                if (_cookieStore == null)
                {
                    _cookieStore = new Dictionary<string, FakeHttpCookie>(StringComparer.OrdinalIgnoreCase);
                }

                var cookieItem = new FakeHttpCookie {Value = value, Expiry = expire};
                if (_cookieStore.ContainsKey(key))
                {
                    _cookieStore[key] = cookieItem;
                }
                else
                {
                    _cookieStore.Add(key, cookieItem);
                }
            }
            finally
            {
                Locker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Adds the cookie with encryption.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public void AddAsEncrypted(string key, string value)
        {
            AddAsEncrypted(key, value, DateTime.MinValue);
        }

        /// <summary>
        /// Adds the cookie with encryption.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value of cookie.</param>
        /// <param name="expire">The expiry of cookie.</param>
        public void AddAsEncrypted(string key, string value, DateTime expire)
        {
            Add(key, CryptoServiceProvider.EncryptAES(value), expire);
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
                if (_cookieStore != null && _cookieStore.ContainsKey(key))
                {
                    _cookieStore.Remove(key);
                }
            }
            finally
            {
                Locker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Clear all cookies.
        /// </summary>
        public void Clear()
        {
            Locker.EnterWriteLock();
            try
            {
                if (_cookieStore != null)
                {
                    _cookieStore = new Dictionary<string, FakeHttpCookie>();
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
