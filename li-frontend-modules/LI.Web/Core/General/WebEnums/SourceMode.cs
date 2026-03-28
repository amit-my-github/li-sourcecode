namespace LI.Web.Core.General.WebEnums
{
    /// <summary>
    /// Enum is used for source selection in comprehensive search
    /// </summary>
    public enum SourceMode
    {
        /// <summary>
        /// The multi select
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi")]
        MultiSelect,

        /// <summary>
        /// The single select
        /// </summary>
        SingleSelect,

        /// <summary>
        /// All
        /// </summary>
        All
    }
}