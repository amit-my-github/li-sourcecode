namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for custom filter mail sender
    /// </summary>
    public interface ICustomFilterMailSender : IBusinessBase
    {
        /// <summary>
        /// Sends mail for change owner.
        /// </summary>
        /// <param name="oldOwnerId">The old owner identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        void Send(int oldOwnerId, int customFilterId, int newOwnerId);
    }
}