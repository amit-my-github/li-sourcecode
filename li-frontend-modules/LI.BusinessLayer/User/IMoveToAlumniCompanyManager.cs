using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the move to alumni company manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IMoveToAlumniCompanyManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Moves the user.
        /// </summary>
        /// <param name="request">The request.</param>
        void Move(AlumniUserMoveRequest request);

        #endregion
    }
}
