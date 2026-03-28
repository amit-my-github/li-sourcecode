namespace LI.Model.BusinessModel.Reports.Nps
{
    /// <summary>
    /// NPS driver export data class
    /// </summary>
    public class NpsDriverExportData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of the driver.
        /// </summary>
        /// <value>
        /// The name of the driver.
        /// </value>
        public string DriverCode { get; set; }

        /// <summary>
        /// Gets or sets the first promoter count.
        /// </summary>
        /// <value>
        /// The first promoter count.
        /// </value>
        public int FirstPromoterCount { get; set; }

        /// <summary>
        /// Gets or sets the first passive count.
        /// </summary>
        /// <value>
        /// The first passive count.
        /// </value>
        public int FirstPassiveCount { get; set; }

        /// <summary>
        /// Gets or sets the first detractors count.
        /// </summary>
        /// <value>
        /// The first detractors count.
        /// </value>
        public int FirstDetractorsCount { get; set; }

        /// <summary>
        /// Gets or sets the intermediate promoter count.
        /// </summary>
        /// <value>
        /// The intermediate promoter count.
        /// </value>
        public int IntermediatePromoterCount { get; set; }

        /// <summary>
        /// Gets or sets the intermediate passive count.
        /// </summary>
        /// <value>
        /// The intermediate passive count.
        /// </value>
        public int IntermediatePassiveCount { get; set; }

        /// <summary>
        /// Gets or sets the intermediate detractors count.
        /// </summary>
        /// <value>
        /// The intermediate detractors count.
        /// </value>
        public int IntermediateDetractorsCount { get; set; }

        /// <summary>
        /// Gets or sets the mature promoter count.
        /// </summary>
        /// <value>
        /// The mature promoter count.
        /// </value>
        public int MaturePromoterCount { get; set; }

        /// <summary>
        /// Gets or sets the mature passive count.
        /// </summary>
        /// <value>
        /// The mature passive count.
        /// </value>
        public int MaturePassiveCount { get; set; }

        /// <summary>
        /// Gets or sets the mature detractors count.
        /// </summary>
        /// <value>
        /// The mature detractors count.
        /// </value>
        public int MatureDetractorsCount { get; set; }

        #endregion
    }
}
