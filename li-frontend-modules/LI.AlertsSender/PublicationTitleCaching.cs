using LI.BusinessLayer.Awareness.SourceSearch;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using StructureMap;
using System.Collections.Generic;
using System.Threading;

namespace LI.AlertsSender
{
    /// <summary>
    /// Publication title class
    /// </summary>
    public class PublicationTitleCaching : IPublicationTitleCaching
    {
        #region Member variables

        /// <summary>
        /// The _publication title data
        /// </summary>
        private static ICollection<PublicationTitleDTO> _publicationTitleData = new List<PublicationTitleDTO>();

        /// <summary>
        /// The publication title access lock
        /// </summary>
        private static readonly ReaderWriterLockSlim PublicationTitleAccessLock = new ReaderWriterLockSlim();

        /// <summary>
        /// The _publication title
        /// </summary>
        private IPublicationTitle _publicationTitle;

        /// <summary>
        /// The _sub site code
        /// </summary>
        private string _subSiteCode;

        /// <summary>
        /// The sub site code
        /// </summary>
        private const string SubSiteCode = "subSiteCode";

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        public IPublicationTitle PublicationsTitle
        {
            get
            {
                return _publicationTitle ??
                       (_publicationTitle = ObjectFactory.Container.With(SubSiteCode).EqualTo(_subSiteCode).GetInstance<IPublicationTitle>());
            }
            set { _publicationTitle = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publication title.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns publication title details
        /// </returns>
        public ICollection<PublicationTitleDTO> GetPublicationTitle(string subSiteCode)
        {
            _subSiteCode = subSiteCode;
            PublicationTitleAccessLock.EnterUpgradeableReadLock();
            try
            {
                if (_publicationTitleData.HasItem())
                {
                    return _publicationTitleData;
                }
                else
                {
                    PublicationTitleAccessLock.EnterWriteLock();
                    try
                    {
                        _publicationTitleData = PublicationsTitle.GetPublicationTitles();
                        return _publicationTitleData;
                    }
                    finally
                    {
                        PublicationTitleAccessLock.ExitWriteLock();
                    }
                }
            }
            finally
            {
                PublicationTitleAccessLock.ExitUpgradeableReadLock();
            }
        }

        #endregion
    }
}