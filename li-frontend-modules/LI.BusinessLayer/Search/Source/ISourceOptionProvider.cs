using LI.Model.BusinessModel.Source;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Isource option provider interface
    /// </summary>
    public interface ISourceOptionProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the source option.
        /// </summary>
        /// <param name="sourceRequest">The source request.</param>
        /// <returns>Returns list of Source option</returns>
        SourceOptionResponse GetSourceOption(SourceOptionRequest sourceRequest);

        #endregion
    }
}
