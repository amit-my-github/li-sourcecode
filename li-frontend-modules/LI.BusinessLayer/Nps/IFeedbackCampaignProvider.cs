namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Inteface feedback campaign provider
    /// </summary>
    public interface IFeedbackCampaignProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the feedback identifier by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Return feedback campaign id
        /// </returns>
        long GetFeedbackIdByCode(string code);

        #endregion
    }
}
