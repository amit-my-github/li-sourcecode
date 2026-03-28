using LI.Model.BusinessModel.Digibieb;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface Digibieb Book Exporter 
    /// </summary>
    public interface IDigibiebBookExporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        byte[] Export(DigibiebBookListRequest request);

        #endregion

    }
}