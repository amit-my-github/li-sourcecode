using LI.Data.Repository.Publisher;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness.SourceSearch
{
    /// <summary>
    /// Publication title class
    /// </summary>
    public class PublicationTitle : BusinessBase, IPublicationTitle
    {
        #region Member variables

        /// <summary>
        /// The publication titles repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicationTitle"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        public PublicationTitle(string subSiteCode, IPublicationTitlesRepository publicationTitlesRepository)
        {
            _publicationTitlesRepository = publicationTitlesRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <returns>Return publication titles</returns>
        public ICollection<PublicationTitleDTO> GetPublicationTitles()
        {
            return _publicationTitlesRepository.GetPublications();
        }

        #endregion
    }
}