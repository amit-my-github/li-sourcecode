using AutoMapper;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User discipline provider class
    /// </summary>
    public class UserDisciplineProvider : BusinessBase, IUserDisciplineProvider
    {
        #region Member variables

        /// <summary>
        /// The teacher discipline repository
        /// </summary>
        private readonly IUserDisciplineRepository _userDisciplineRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDisciplineProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="userDisciplineRepository">The user discipline repository.</param>
        public UserDisciplineProvider(string subSiteCode, IUserDisciplineRepository userDisciplineRepository)
        {
            _userDisciplineRepository = userDisciplineRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user disciplines.
        /// </summary>
        /// <returns>
        /// Returns user disciplines.
        /// </returns>
        public ICollection<UserDisciplineData> GetUserDisciplines()
        {
            return Mapper.Map<ICollection<UserDisciplineDTO>, ICollection<UserDisciplineData>>(_userDisciplineRepository.GetDisciplines());
        }

        #endregion
    }
}
