using LI.Core.Extensions;
using LI.Data.Repository.Company;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Self service email suffix class.
    /// </summary>
    public class SelfServiceEmailSuffix : BusinessBase, ISelfServiceEmailSuffix
    {
        #region Member variables

        /// <summary>
        /// The self service email suffix repository
        /// </summary>
        private readonly ISelfServiceEmailSuffixRepository _selfServiceEmailSuffixRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SelfServiceEmailSuffix"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="selfServiceEmailSuffixRepository">The self service email suffix repository.</param>
        public SelfServiceEmailSuffix(string subSiteCode, ISelfServiceEmailSuffixRepository selfServiceEmailSuffixRepository)
        {
            SubSiteCode = subSiteCode;
            _selfServiceEmailSuffixRepository = selfServiceEmailSuffixRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the self service email suffix.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="emailSuffix">The email suffix.</param>
        /// <param name="isNewCompany">if set to <c>true</c> is new company.</param>
        public void SaveSelfServiceEmailSuffix(int companyId, List<string> emailSuffix, bool isNewCompany)
        {
            var addItem = new List<Data.Entity.SelfServiceEmailSuffix>();
            var removeItem = new List<int>();
            if (emailSuffix.HasItem())
            {
                emailSuffix = emailSuffix.Distinct().ToList();
                if (isNewCompany)
                {
                    addItem.AddRange(emailSuffix.Select(item => new Data.Entity.SelfServiceEmailSuffix { CompID = companyId, EmailSuffix = item.Trim() }));
                }
                else
                {
                    var existingItems = _selfServiceEmailSuffixRepository.GetEmailSuffixesDetail(companyId);
                    if (!existingItems.HasItem())
                    {
                        addItem.AddRange(emailSuffix.Select(item => new Data.Entity.SelfServiceEmailSuffix { CompID = companyId, EmailSuffix = item.Trim() }));
                    }
                    else
                    {
                        addItem.AddRange(from item in emailSuffix
                                         let item1 = item
                                         let count = existingItems.Count(f => f.EmailSuffix == item1)
                                         where count == 0
                                         select new Data.Entity.SelfServiceEmailSuffix
                                         {
                                             CompID = companyId,
                                             EmailSuffix = item.Trim()
                                         });

                        removeItem.AddRange(from item in existingItems where !emailSuffix.Contains(item.EmailSuffix) select item.ID);
                    }
                }
            }
            else if (!isNewCompany)
            {
                DeleteSelfServiceEmailSuffix(new List<int> { companyId });
            }
            if (addItem.HasItem())
            {
                _selfServiceEmailSuffixRepository.AddEmailSuffix(addItem);
            }
            if (removeItem.HasItem())
            {
                _selfServiceEmailSuffixRepository.DeleteEmailSuffixById(removeItem);
            }
        }

        /// <summary>
        /// Deletes the self service email suffix.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void DeleteSelfServiceEmailSuffix(ICollection<int> companyId)
        {
            _selfServiceEmailSuffixRepository.DeleteByCompanyId(companyId);
        }

        /// <summary>
        /// Gets the email suffixes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns email suffixes
        /// </returns>
        public List<string> GetEmailSuffixes(int companyId)
        {
            return _selfServiceEmailSuffixRepository.GetEmailSuffixes(companyId);
        }

        /// <summary>
        /// Determines whether is exist email suffix exist the specified self service email suffixes.
        /// </summary>
        /// <param name="selfServiceEmailSuffixes">The self service email suffixes.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if emial suffix exist else return false.
        /// </returns>
        public bool IsExistEmailSuffixExist(List<string> selfServiceEmailSuffixes, int companyId)
        {
            return _selfServiceEmailSuffixRepository.IsExistEmailSuffixExist(selfServiceEmailSuffixes, companyId);
        }

        #endregion
    }
}
