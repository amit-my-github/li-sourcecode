using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search.SpecialFeature;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature option provider interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISpecialFeatureOptionProvider : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <param name="request">The special feature option request.</param>
        /// <returns>
        /// Returns document special features.
        /// </returns>
        ICollection<DocumentSpecialFeature> GetSpecialFeatures(SpecialFeatureOptionRequest request);

        #endregion
    }
}