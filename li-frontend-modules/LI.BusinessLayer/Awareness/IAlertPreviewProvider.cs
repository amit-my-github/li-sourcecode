using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert Preview Provider Interface.
    /// </summary>
    public interface IAlertPreviewProvider : IBusinessBase
    {
        #region Methods 
        
        /// <summary>
        /// Gets the alert preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns alert preview information</returns>
        AlertPreviewResponse GetAlertPreview(AlertPreviewRequest request);

        #endregion
    }
}
