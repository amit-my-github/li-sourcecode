namespace LI.Web.Core.General.WebEnums
{
    /// <summary>
    /// Enum, defining 3 status definition
    /// </summary>
    public enum TristateStatus
    {
        /// <summary>
        /// Status, indicating the detail is not selected
        /// </summary>
        NotSelected = 0,

        /// <summary>
        /// Status, indicating the detail is (completely) selected 
        /// </summary>
        Selected = 1,

        /// <summary>
        /// Status, indicating the detail is partially selected
        /// </summary>
        PartialSelected = 2
    }
}