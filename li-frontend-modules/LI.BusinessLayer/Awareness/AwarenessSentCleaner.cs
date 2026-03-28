using LI.Data.Repository.Awareness;
using System;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Awareness sent cleaner class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAwarenessSentCleaner" />
    public class AwarenessSentCleaner : BusinessBase, IAwarenessSentCleaner
    {
        #region Member variables
        
        /// <summary>
        /// The awareness sent repository
        /// </summary>
        private readonly IAwarenessSentRepository _awarenessSentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessSentCleaner" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        public AwarenessSentCleaner(string subSiteCode, IAwarenessSentRepository awarenessSentRepository)
        {
            _awarenessSentRepository = awarenessSentRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Cleans up record.
        /// </summary>
        /// <param name="cleanupRecordsTillDateTime">The cleanup records till date time.</param>
        public void CleanUpRecord(DateTime cleanupRecordsTillDateTime)
        {
            _awarenessSentRepository.CleanUpRecord(cleanupRecordsTillDateTime);
        }

        #endregion

    }
}