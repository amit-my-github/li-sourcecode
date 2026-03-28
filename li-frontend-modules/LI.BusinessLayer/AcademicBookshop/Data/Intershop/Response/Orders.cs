using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Orders class
    /// </summary>
    public class Orders
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Orders"/> class.
        /// </summary>
        public Orders()
        {
            OrdersInformation = new List<OrderInformation>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the orders information.
        /// </summary>
        /// <value>
        /// The orders information.
        /// </value>
        [JsonProperty("value")]
        public ICollection<OrderInformation> OrdersInformation{ get; private set; }

        #endregion

    }
}
