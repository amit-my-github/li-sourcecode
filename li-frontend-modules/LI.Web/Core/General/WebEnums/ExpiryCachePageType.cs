namespace LI.Web.Core.General.WebEnums
{
    /// <summary>
    /// Enum used to define the Page Type of Expiry Cache View
    /// </summary>
    public enum ExpiryCachePageType
    {
        /// <summary>
        /// Renders the Page where User enters User Token.
        /// </summary>
        EnterUserToken,

        /// <summary>
        /// Renders the page to display list of Expired Objects.
        /// </summary>
        ExpiredCacheList,

        /// <summary>
        /// Renders the customized page where user can select and expire the cache.
        /// </summary>
        ExpireDifferentCache
    }
}