using AutoMapper;
using LI.Data.Repository.AccessCode;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Access code list class.
    /// </summary>
    public class AccessCodeList : BusinessBase, IAccessCodeList
    {

        #region Member variables

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodeList"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        public AccessCodeList(string subSiteCode, IAccessCodeRepository accessCodeRepository)
        {
            SubSiteCode = subSiteCode;
            _accessCodeRepository = accessCodeRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <returns>Returns access code list</returns>
        public ICollection<Model.BusinessModel.Search.AccessCodes> GetAccessCodes()
        {
            var accessCodes = _accessCodeRepository.GetAccessCodes();
            return Mapper.Map<ICollection<AccessCodesDTO>, ICollection<Model.BusinessModel.Search.AccessCodes>>(accessCodes);
        }

        #endregion
    }
}
