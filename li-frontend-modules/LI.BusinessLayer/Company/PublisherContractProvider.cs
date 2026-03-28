using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using PublisherContract = LI.Model.BusinessModel.Publisher.PublisherContract;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Publisher contract provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IPublisherContractProvider" />
    public class PublisherContractProvider : BusinessBase, IPublisherContractProvider
    {

        #region Member variables

        /// <summary>
        /// The pub title contract
        /// </summary>
        private readonly IPubTitleContractRepository _pubTitleContract;

        /// <summary>
        /// The publisher contract
        /// </summary>
        private readonly IPublisherContractRepository _publisherContract;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the PublisherContractProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="pubTitleContract">The pub title contract.</param>
        /// <param name="publisherContract">The publisher contract.</param>
        public PublisherContractProvider(string subSiteCode, IPubTitleContractRepository pubTitleContract, IPublisherContractRepository publisherContract)
        {
            _pubTitleContract = pubTitleContract;
            _publisherContract = publisherContract;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the contract.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns publisher contract list
        /// </returns>
        public ICollection<PublisherContract> GetContract(int id, int subSiteId)
        {
            _pubTitleContract.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _publisherContract.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var publisherContract = new DataSet { Locale = CultureInfo.InvariantCulture };
            var publisherIds = new List<int>();
            var publicationContract = _pubTitleContract.GetPublicationContractByCompany(id, subSiteId);
            if (publicationContract.HasData())
            {
                publisherIds = publicationContract.Tables[0].AsEnumerable().OrderBy(x => x.Field<string>("Publisher")).Select(x => x.Field<int>("PublisherID")).Distinct().ToList();
                if (publisherIds.HasItem())
                {
                    publisherContract = _publisherContract.GetPublisherContract(id, subSiteId, publisherIds);
                }
            }
            return publicationContract.HasData() ? ConvertToPublisherContractModel(publisherContract, publicationContract, publisherIds) : new List<PublisherContract>();
        }

        /// <summary>
        /// Converts to publisher contract model.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <param name="publications">The publications.</param>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <returns>
        /// Returns collection
        /// </returns>
        private static ICollection<PublisherContract> ConvertToPublisherContractModel(DataSet publisher, DataSet publications, IEnumerable<int> publisherIds)
        {
            var publisherContract = new Collection<PublisherContract>();
            foreach (var item in publisherIds)
            {
                var pubId = item;
                var publisherContractObj = new PublisherContract();
                var publisherObj = publisher.Tables[0].AsEnumerable().FirstOrDefault(x => x.Field<int>("PublisherId") == pubId);
                if (publisherObj != null)
                {
                    publisherContractObj.Id = pubId;
                    publisherContractObj.ContractStartDate = publisherObj.Field<System.DateTime?>("StartDate");
                    publisherContractObj.ContractEndDate = publisherObj.Field<System.DateTime?>("EndDate");
                    publisherContractObj.Remarks = publisherObj.Field<string>("Remarks");
                    publisherContractObj.ContractType = publisherObj.Field<string>("ContractType");
                    publisherContractObj.Name = publisherObj.Field<string>("Publisher");
                    publisherContractObj.TitleContracts = new Collection<PublicationTitleContract>();
                }
                var publicationsContract = publications.Tables[0].AsEnumerable().Where(x => x.Field<int>("PublisherId") == pubId).Select(x => x);
                var tempPublicationsContract = new Collection<PublicationTitleContract>();
                foreach (var dataRow in publicationsContract)
                {
                    tempPublicationsContract.Add(new PublicationTitleContract { Id = dataRow.Field<int>("AccessCodeId"), Code = dataRow.Field<string>("AccessCode"), Title = dataRow.Field<string>("Title"), ContractStartDate = dataRow.Field<System.DateTime?>("StartDate"), ContractEndDate = dataRow.Field<System.DateTime?>("EndDate") });
                }
                if (tempPublicationsContract.HasItem())
                {
                    var distinctAccessCodeIds = tempPublicationsContract.Select(x => x.Id).Distinct().ToList();
                    publisherContractObj.TitleContracts = GroupTitle(tempPublicationsContract, distinctAccessCodeIds);
                }
                publisherContract.Add(publisherContractObj);
            }
            return publisherContract;
        }

        /// <summary>
        /// Groups the title.
        /// </summary>
        /// <param name="publicationTitleContracts">The publication title contracts.</param>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns></returns>
        private static Collection<PublicationTitleContract> GroupTitle(ICollection<PublicationTitleContract> publicationTitleContracts, ICollection<int> accessCodeIds)
        {
            var updatePublicationTitle = new Collection<PublicationTitleContract>();
            if (accessCodeIds.HasItem())
            {
                foreach (var accessCodeId in accessCodeIds)
                {
                    var publisherTitleContract = new PublicationTitleContract();
                    var publicationTitle = publicationTitleContracts.Where(x => x.Id == accessCodeId).Select(x => x).ToList();
                    if (publicationTitle.Count > 1)
                    {
                        publisherTitleContract.Id = publicationTitle[0].Id;
                        publisherTitleContract.Code = publicationTitle[0].Code;
                        publisherTitleContract.ContractStartDate = publicationTitle[0].ContractStartDate;
                        publisherTitleContract.ContractEndDate = publicationTitle[0].ContractEndDate;
                        publisherTitleContract.Title = publicationTitle.Exists(x => x.Title != "--") ? string.Join("; ", publicationTitle.Select(x => x.Title)) : "--";
                    }
                    else
                    {
                        publisherTitleContract = publicationTitle.FirstOrDefault();
                    }
                    if (publisherTitleContract != null)
                    {
                        updatePublicationTitle.Add(publisherTitleContract);
                    }
                }
            }
            return updatePublicationTitle;
        }

        #endregion

    }
}