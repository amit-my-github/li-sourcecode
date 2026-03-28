using LI.Model.BusinessModel.Search.SpecialFeature;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Law browser special feature provider interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILawBrowserSpecialFeatureProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns law browser special features with some other details.</returns>
        LawBrowserSpecialFeatureResponse GetSpecialFeatures(LawBrowserSpecialFeatureRequest request);

        #endregion
    }
}