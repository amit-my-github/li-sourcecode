using LI.Core.Security.Cryptography;
using System;
using System.Web;

namespace LI.Web.Infrastructure.HttpCookies
{
    /// <summary>
    /// Class implementing IHttpCookieFactory - For HttpCookie.
    /// </summary>
    public class HttpCookieFactory : IHttpCookieFactory
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether [does browser support cookie].
        /// </summary>
        /// <value>
        /// <c>true</c> if [does browser support cookie]; otherwise, <c>false</c>.
        /// </value>
        public bool DoesBrowserSupportCookie
        {
            get { return HttpContext.Current.Request.Browser.Cookies; }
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
        /// <returns>Returns Cookies decrypted value or default value</returns>
        public string GetValue(string key, string defaultValue)
        {
            if (HttpContext.Current != null && HttpContext.Current.Request.Cookies[key] != null)
                return HttpContext.Current.Request.Cookies[key].Value;
            return defaultValue;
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
            return HttpContext.Current != null && HttpContext.Current.Request.Cookies[key] != null ? CryptoServiceProvider.DecryptAES(HttpContext.Current.Request.Cookies[key].Value) : defaultValue; 
        }

        /// <summary>
        /// Adds the cookie.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public void Add(string key, string value)
        {
            SetCookie(key, value, null);
        }

        /// <summary>
        /// Adds the cookie.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value of cookie.</param>
        /// <param name="expire">The expiry of cookie.</param>
        public void Add(string key, string value, DateTime expire)
        {
            SetCookie(key, value, expire);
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
            SetCookie(key, CryptoServiceProvider.EncryptAES(value), expire);
        }

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        public void Remove(string key)
        {
            if (HttpContext.Current != null && HttpContext.Current.Request.Cookies[key] != null)
            {
                HttpContext.Current.Response.Cookies.Remove(key);
            }
        }
        
        /// <summary>
        /// Clear all cookies.
        /// </summary>
        public void Clear()
        {
            if (HttpContext.Current == null) return;
            var cookies = HttpContext.Current.Request.Cookies.AllKeys;
            foreach (var key in cookies)
            {
                var httpCookie = HttpContext.Current.Response.Cookies[key];
                if (httpCookie != null) httpCookie.Expires = DateTime.Now.AddDays(-1);
            }
        }
        
        /// <summary>
        /// Sets the cookie.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="expire">The expire.</param>
        private static void SetCookie(string key, string value, DateTime? expire)
        {
            if (HttpContext.Current == null) return;
            if (HttpContext.Current.Response.Cookies[key] != null)
            {
                HttpContext.Current.Response.Cookies[key].Value = value;
                if (expire.HasValue)
                {
                    HttpContext.Current.Response.Cookies[key].Expires = expire.Value;
                }
            }
            else
            {
                var cookie = new HttpCookie(key) { Value = value };
                if (expire.HasValue)
                {
                    cookie.Expires = expire.Value;
                }
                HttpContext.Current.Response.Cookies.Add(cookie);
            }
        }

        #endregion
        
    }
}
