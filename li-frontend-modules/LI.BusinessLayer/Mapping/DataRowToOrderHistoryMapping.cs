using System.Data;
using AutoMapper;
using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.BusinessLayer.Mapping
{
    /// <summary>
    /// Data row to object mapping class
    /// </summary>
    public static class DataRowToOrderHistoryMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            ConfigureBookshopOrderField();
        }

        /// <summary>
        /// Configures the bookshop order field.
        /// </summary>
        private static void ConfigureBookshopOrderField()
        {
            Mapper.CreateMap<DataRow, Order>()
                .ForMember(d => d.OrderId, s => s.ResolveUsing<DataRowCustomResolver>())
                .ForMember(d => d.CustomerOrderReference, s => s.ResolveUsing<DataRowCustomResolver>())
                .ForMember(d => d.OrderDate, s => s.ResolveUsing<DataRowCustomResolver>())
                .ForMember(d => d.Status, s => s.ResolveUsing<DataRowCustomResolver>())
                .ForMember(d => d.OrderTotal, s => s.ResolveUsing<DataRowCustomResolver>())
                .ForMember(d => d.OrderCurrency, s => s.ResolveUsing<DataRowCustomResolver>())
                .ForMember(d => d.ItemsCounts, s => s.ResolveUsing<DataRowCustomResolver>())
                .ForMember(d => d.PaymentProviderName, s => s.Ignore())
                .ForMember(d => d.FormattedOrderTotal, s => s.Ignore())
                .ForMember(d => d.OrderItems, s => s.Ignore())
                .ForMember(d => d.Discount, s => s.ResolveUsing<DataRowCustomResolver>())
                .ForMember(d => d.FormattedDiscount, s => s.Ignore());
        }

        #endregion
    }
}
