using System;

namespace LI.Web.Infrastructure.HttpCookies
{
    /// <summary>
    /// Interface for HttpCookieFactory
    /// </summary>
    public interface IHttpCookieFactory
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether [does browser support cookie].
        /// </summary>
        /// <value>
        /// <c>true</c> if [does browser support cookie]; otherwise, <c>false</c>.
        /// </value>
        bool DoesBrowserSupportCookie { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>Returns Cookies value</returns>
        string GetValue(string key);

        /// <summary>
        /// gets the value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns>Returns Cookies value or default value</returns>
        string GetValue(string key, string defaultValue);

        /// <summary>
        /// Gets the decrypted value.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>Returns Cookies value</returns>
        string GetDecryptedValue(string key);

        /// <summary>
        /// gets the decrypted value value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns>Returns Cookies decrypted value or default value</returns>
        string GetDecryptedValue(string key, string defaultValue);

        /// <summary>
        /// Adds the cookie.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        void Add(string key, string value);

        /// <summary>
        /// Adds the cookie.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value of cookie.</param>
        /// <param name="expire">The expiry of cookie.</param>
        void Add(string key, string value, DateTime expire);

        /// <summary>
        /// Adds the cookie with encryption.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        void AddAsEncrypted(string key, string value);

        /// <summary>
        /// Adds the cookie with encryption.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value of cookie.</param>
        /// <param name="expire">The expiry of cookie.</param>
        void AddAsEncrypted(string key, string value, DateTime expire);

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        void Remove(string key);

        /// <summary>
        /// Clear all cookies.
        /// </summary>
        void Clear();

        #endregion
    }
}
