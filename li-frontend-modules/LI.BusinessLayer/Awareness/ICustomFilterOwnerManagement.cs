using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the custom filter owner management
    /// </summary>
    public interface ICustomFilterOwnerManagement : IBusinessBase
    {
        /// <summary>
        /// Gets the custom filter owner information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns custom filter owner information
        /// </returns>
        CustomFilterChangeOwnerResponse GetOwnerInformation(CustomFilterOwnerRequest request);

        /// <summary>
        /// Customs the filter change owner.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string ChangeOwner(CustomFilterChangeOwnerRequest request);
    }
}