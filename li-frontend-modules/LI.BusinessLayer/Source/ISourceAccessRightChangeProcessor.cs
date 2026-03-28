namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Interface for the source access right change processor.
    /// </summary>
    public interface ISourceAccessRightChangeProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Processes the source access right change.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ProcessSourceAccessRightChange(int companyId);

        #endregion
    }
}
