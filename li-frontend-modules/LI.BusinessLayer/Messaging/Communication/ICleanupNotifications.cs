namespace LI.BusinessLayer.Messaging.Communication
{
    /// <summary>
    /// Interface for the cleanup notifications.
    /// </summary>
    public interface ICleanupNotifications : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Cleanups the notification.
        /// </summary>
        void Cleanup();

        #endregion
    }
}
