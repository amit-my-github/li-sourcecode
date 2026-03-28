using AutoMapper;
using LI.WebApi.Models.Version2.Publisher;

namespace LI.WebApi.Core.Mapping
{
    /// <summary>
    /// Customer subscription mapping class
    /// </summary>
    public static class CustomerSubscriptionMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            Mapper.CreateMap<Model.BusinessModel.Publisher.Customer, Customer>();
            Mapper.CreateMap<Model.BusinessModel.Publisher.CustomerSubscriptionResponse, CustomerSubscriptionResponse>();

            Mapper.CreateMap<Model.BusinessModel.Publisher.PublicationTitle, PublicationTitle>();
            Mapper.CreateMap<Model.BusinessModel.Publisher.PublicationSubscriptionResponse, PublicationSubscriptionResponse>();
        }

        #endregion
    }
}