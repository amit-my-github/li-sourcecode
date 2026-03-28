using LI.BusinessLayer.AccessRights.Data;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Wolters kluwer access-rights synchronizer
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
    public interface IWoltersKluwerAccessRightSynchronizer : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether wolters kluwer access rights deviation report service bach job active.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if wolters kluwer access rights deviation report service bach job is active; otherwise, <c>false</c>.
        /// </returns>
        bool IsBachJobActive();

        /// <summary>
        /// Synchronizes this instance.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return access-rights synchronization status status
        /// </returns>
        string Synchronize(WoltersKluwerAccessRightSynchronizeRequest request);

        #endregion
    }
}