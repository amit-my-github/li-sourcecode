using System;

namespace LI.Web.Infrastructure.HttpCookies
{
    /// <summary>
    /// Fake HTTP cookie class
    /// </summary>
    public class FakeHttpCookie
    {
        #region Properties

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the expiry.
        /// </summary>
        /// <value>
        /// The expiry.
        /// </value>
        public DateTime Expiry { get; set; }

        #endregion
    }
}
