namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Interface for the source access right change report mailing.
    /// </summary>
    public interface ISourceAccessRightChangeReportMailing : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Perform user-wise process on source access rights change.
        /// </summary>
        /// <returns>
        /// Returns response status.
        /// </returns>
        string Process();

        #endregion
    }
}
