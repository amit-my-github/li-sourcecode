using LI.Web.Core.General.WebConstants;
using LI.Web.Infrastructure.HttpCookies;
using LI.Web.Model;
using Newtonsoft.Json;
using StructureMap;
using System;
using System.Globalization;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Cookie manager class
    /// </summary>
    public static class CookieManager
    {
        #region Member Variables

        /// <summary>
        /// The cookie data
        /// </summary>
        private static IHttpCookieFactory _cookieData;

        /// <summary>
        /// Default value/days, after which (Login mechanism related) cookie expires
        /// </summary>
        private const int DefaultCookieExpiryDays = 1;

        /// <summary>
        /// Days aftter which Sessoin (related) cookie expires
        /// </summary>
        private const int SessionCookieExpiryDays = -5;

        /// <summary>
        /// Days after which LI Remember Me cookie expires
        /// </summary>
        public const int LIRememberMeCookieExpiryDays = 60;

        /// <summary>
        /// The culture code cookie expiry days
        /// </summary>
        public const int CultureCodeCookieExpiryDays = 365;

        /// <summary>
        /// The li remember email cookie expiry days
        /// </summary>
        public const int LIRememberEmailCookieExpiryDays = 60;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes the <see cref="CookieManager"/> class.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline")]
#pragma warning disable S3963 // "static" fields should be initialized inline
        static CookieManager()
#pragma warning restore S3963 // "static" fields should be initialized inline
        {
            _cookieData = ObjectFactory.Container.GetInstance<IHttpCookieFactory>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the user log off.
        /// </summary>
        /// <value>
        /// The user log off.
        /// </value>
        public static string UserLogOff
        {
            get { return _cookieData.GetValue(GeneralCookieKeyName.UserLogOff); }
        }

        /// <summary>
        /// Gets the li login.
        /// </summary>
        /// <value>
        /// The li login.
        /// </value>
        public static string LogOn
        {
            get { return _cookieData.GetValue(GeneralCookieKeyName.LILogOn); }
        }

        /// <summary>
        /// Gets the get log on user cookie data.
        /// </summary>
        /// <value>
        /// The get log on user cookie data.
        /// </value>
        public static Tuple<string, int> GetLogOnUserCookieData
        {
            get
            {
                var cookieData = Tuple.Create(string.Empty, 0);
                var liVisitor = Visitor;
                if (!string.IsNullOrWhiteSpace(liVisitor) && liVisitor.IndexOf("#", StringComparison.Ordinal) > -1)
                {
                    var data = liVisitor.Split("#".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                    if (data.Length > 1)
                    {
                        cookieData = Tuple.Create(data[1], Convert.ToInt32(data[0], CultureInfo.InvariantCulture));
                    }
                }
                return cookieData;
            }
        }

        /// <summary>
        /// Gets the is sso user.
        /// </summary>
        /// <value>
        /// The is sso user.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static string SsoUser
        {
            get { return _cookieData.GetValue(GeneralCookieKeyName.SsoUser); }
        }

        /// <summary>
        /// Gets the alt user identifier.
        /// </summary>
        /// <value>
        /// The alt user identifier.
        /// </value>
        public static string AltUserId
        {
            get { return _cookieData.GetValue(GeneralCookieKeyName.AltUserId); }
        }

        /// <summary>
        /// Gets the li remember me.
        /// </summary>
        /// <value>
        /// The li remember me.
        /// </value>
        public static string LIRememberMe
        {
            get { return _cookieData.GetDecryptedValue(GeneralCookieKeyName.LIRememberMe); }
        }

        /// <summary>
        /// Gets the culture code.
        /// </summary>
        /// <value>
        /// The culture code.
        /// </value>
        public static string CultureCode
        {
            get { return _cookieData.GetDecryptedValue(GeneralCookieKeyName.CultureCode); }
        }

        /// <summary>
        /// Gets the li visitor.
        /// </summary>
        /// <value>
        /// The li visitor.
        /// </value>
        public static string Visitor
        {
            get { return _cookieData.GetDecryptedValue(GeneralCookieKeyName.LIVisitor); }
        }

        /// <summary>
        /// Gets a value indicating whether [does browser support cookie].
        /// </summary>
        /// <value>
        /// <c>true</c> if [does browser support cookie]; otherwise, <c>false</c>.
        /// </value>
        public static bool DoesBrowserSupportCookie
        {
            get { return _cookieData.DoesBrowserSupportCookie; }
        }

        /// <summary>
        /// Gets the session fixation token.
        /// </summary>
        /// <value>
        /// The session fixation token.
        /// </value>
        public static string SessionFixationToken
        {
            get { return _cookieData.GetValue(GeneralCookieKeyName.SessionFixationToken); }
        }

        /// <summary>
        /// Gets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public static string EmailAddress
        {
            get { return _cookieData.GetDecryptedValue(GeneralCookieKeyName.LIRememberEmail); }
        }

        /// <summary>
        /// Gets the multiple session token.
        /// </summary>
        /// <value>
        /// The multiple session token.
        /// </value>
        public static string MultipleSessionsToken
        {
            get { return _cookieData.GetValue(GeneralCookieKeyName.MultipleSessionsToken); }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the cookie factory.
        /// </summary>
        /// <param name="cookieFactory">The cookie factory.</param>
        public static void SetCookieFactory(IHttpCookieFactory cookieFactory)
        {
            _cookieData = cookieFactory;
        }

        /// <summary>
        /// Adds the user log off with default value "Y".
        /// </summary>
        public static void AddUserLogOffWithValueY()
        {
            AddUserLogOff("Y", DateTime.Now.AddDays(DefaultCookieExpiryDays));
        }

        /// <summary>
        /// Adds the user log off with default value "N".
        /// </summary>
        public static void AddUserLogOffWithValueN()
        {
            AddUserLogOff("N", DateTime.Now.AddDays(DefaultCookieExpiryDays));
        }

        /// <summary>
        /// Adds the user log off.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="expire">The expire.</param>
        public static void AddUserLogOff(string value, DateTime expire)
        {
            _cookieData.Add(GeneralCookieKeyName.UserLogOff, value, expire);
        }

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        public static void Remove(string key)
        {
            _cookieData.Remove(key);
        }

        /// <summary>
        /// Clear all cookies.
        /// </summary>
        public static void Clear()
        {
            _cookieData.Clear();
        }

        /// <summary>
        /// Adds the li log on.
        /// </summary>
        /// <param name="liLogOnValue">The li log on value.</param>
        public static void AddLogOn(DateTime liLogOnValue)
        {
            AddLogOn(liLogOnValue, DateTime.Now.AddDays(DefaultCookieExpiryDays));
        }

        /// <summary>
        /// Adds the li login.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="expire">The expire.</param>
        public static void AddLogOn(DateTime value, DateTime expire)
        {
            _cookieData.Add(GeneralCookieKeyName.LILogOn, value.ToString(CommonConstants.CookieDateFormat, CultureInfo.InvariantCulture), expire);
        }

        /// <summary>
        /// Adds the sso.
        /// </summary>
        /// <param name="value">The value.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static void AddSso(string value)
        {
            AddSso(value, DateTime.Now.AddDays(DefaultCookieExpiryDays));
        }

        /// <summary>
        /// Adds the sso.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="expire">The expire.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static void AddSso(string value, DateTime expire)
        {
            _cookieData.Add(GeneralCookieKeyName.SsoUser, value, expire);
        }

        /// <summary>
        /// Adds the alt user identifier.
        /// </summary>
        /// <param name="value">The value.</param>
        public static void AddAltUserId(string value)
        {
            AddAltUserId(value, DateTime.Now.AddDays(DefaultCookieExpiryDays));
        }

        /// <summary>
        /// Adds the alt user identifier.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="expire">The expire.</param>
        public static void AddAltUserId(string value, DateTime expire)
        {
            _cookieData.Add(GeneralCookieKeyName.AltUserId, value, expire);
        }



        /// <summary>
        /// Adds the li remember me.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="identity">The identity value.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        public static void AddLIRememberMe(int userId, string identity, string autoLogOnKey)
        {
            AddLIRememberMe(userId, identity, DateTime.Now.AddDays(LIRememberMeCookieExpiryDays), autoLogOnKey);
        }

        /// <summary>
        /// Adds the li remember me.
        /// </summary>
        /// <param name="userId">The value.</param>
        /// <param name="identity">The identity.</param>
        /// <param name="expire">The expire.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        public static void AddLIRememberMe(int userId, string identity, DateTime expire, string autoLogOnKey)
        {
            var value = string.Empty;
            if (userId > 0)
            {
                value = JsonConvert.SerializeObject(new RememberMeCookieParameter
                {
                    UserId = userId,
                    Identity = !string.IsNullOrWhiteSpace(identity) ? identity : string.Empty,
                    ExpireDateTime = expire.ToString(CommonConstants.CookieDateFormat, CultureInfo.InvariantCulture),
                    AutoLogOnKey = autoLogOnKey
                });
            }
            _cookieData.AddAsEncrypted(GeneralCookieKeyName.LIRememberMe, value, expire);
        }

        /// <summary>
        /// Adds the culture code.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        public static void AddCultureCode(string cultureCode)
        {
            _cookieData.AddAsEncrypted(GeneralCookieKeyName.CultureCode, cultureCode, DateTime.Now.AddDays(CultureCodeCookieExpiryDays));
        }

        /// <summary>
        /// Adds the li visitor.
        /// </summary>
        /// <param name="value">The value.</param>
        public static void AddVisitor(string value)
        {
            AddVisitor(value, DateTime.Now.AddDays(DefaultCookieExpiryDays));
        }

        /// <summary>
        /// Adds the li visitor.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="expire">The expire.</param>
        public static void AddVisitor(string value, DateTime expire)
        {
            _cookieData.AddAsEncrypted(GeneralCookieKeyName.LIVisitor, value, expire);
        }

        /// <summary>
        /// Adds the session fixation token.
        /// </summary>
        /// <param name="value">The value.</param>
        public static void AddSessionFixationToken(string value)
        {
            _cookieData.Add(GeneralCookieKeyName.SessionFixationToken, value);
        }

        /// <summary>
        /// Removes the session cookie.
        /// </summary>
        public static void RemoveSessionCookie()
        {
            _cookieData.Add(GeneralCookieKeyName.SessionCookieName, "", DateTime.Now.AddDays(SessionCookieExpiryDays));
        }
        /// <summary>
        /// Removes the session fixation token.
        /// </summary>
        public static void RemoveSessionFixationToken()
        {
            _cookieData.Add(GeneralCookieKeyName.SessionFixationToken, "", DateTime.Now.AddDays(SessionCookieExpiryDays));
        }

        /// <summary>
        /// Adds the email address.
        /// </summary>
        /// <param name="value">The value.</param>
        public static void AddEmailAddress(string value)
        {
            AddEmailAddress(value, DateTime.Now.AddDays(LIRememberEmailCookieExpiryDays));
        }

        /// <summary>
        /// Adds the email address.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="expire">The expire.</param>
        public static void AddEmailAddress(string value, DateTime expire)
        {
            _cookieData.AddAsEncrypted(GeneralCookieKeyName.LIRememberEmail, value, expire);
        }


        /// <summary>
        /// Adds the multiple sessions token.
        /// </summary>
        /// <param name="value">The value.</param>
        public static void AddMultipleSessionsToken(string value)
        {
            _cookieData.Add(GeneralCookieKeyName.MultipleSessionsToken, value, DateTime.Now.AddDays(DefaultCookieExpiryDays));
        }

        #endregion
    }
}