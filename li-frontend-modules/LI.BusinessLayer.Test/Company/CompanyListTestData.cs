using System;
using System.Data;
using System.Globalization;
using LI.Core.Common.Constants;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company list test data class
    /// </summary>
    public static class CompanyListTestData
    {
        #region Properties

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        public static DataTable CompanyData
        {
            get
            {
                var selectedData = new DataTable("Company") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("CompID");
                selectedData.Columns.Add("Name");
                selectedData.Columns.Add("Contract_Start");
                selectedData.Columns.Add("Contract_End");
                selectedData.Columns.Add("MaxUsers");
                selectedData.Columns.Add("ActualUsers");
                selectedData.Columns.Add("FreeUsers");
                selectedData.Columns.Add("IsPublisher");
                selectedData.Columns.Add("PilotType");
                selectedData.Columns.Add("CompanyType");
                selectedData.Rows.Add(1, "Test A", new DateTime(2015, 07, 01, 00, 00, 00), new DateTime(2016, 07, 01, 00, 00, 00), 100, 50, 5, 1, null, "Regular");
                selectedData.Rows.Add(1, "Test B", new DateTime(2015, 08, 01, 00, 00, 00), new DateTime(2016, 08, 01, 00, 00, 00), 100, 50, 5, null, PilotType.Customer, "University");
                selectedData.Rows.Add(1, "Test C", new DateTime(2015, 09, 01, 00, 00, 00), new DateTime(2016, 09, 01, 00, 00, 00), 100, 50, 5, null, null, "Government");
                selectedData.Rows.Add(1, "Test D", new DateTime(2015, 10, 01, 00, 00, 00), new DateTime(2016, 10, 01, 00, 00, 00), 100, 50, 5, null, null, "University");
                selectedData.Rows.Add(1, "Test E", new DateTime(2015, 11, 01, 00, 00, 00), new DateTime(2016, 11, 01, 00, 00, 00), 100, 50, 5, 0, DBNull.Value, "Government");
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the company data set.
        /// </summary>
        /// <value>
        /// The company data set.
        /// </value>
        public static DataSet CompanyDataSet
        {
            get
            {
                var response = new DataSet("Company") { Locale = CultureInfo.InvariantCulture };
                var companyTable = CompanyData;
                var totalResultTable = new DataTable("TotalResult") { Locale = CultureInfo.InvariantCulture };
                totalResultTable.Columns.Add("TotalResult");
                totalResultTable.Rows.Add(40);
                response.Tables.Add(companyTable);
                response.Tables.Add(totalResultTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the empty data set.
        /// </summary>
        /// <value>
        /// The empty data set.
        /// </value>
        public static DataSet EmptyData
        {
            get
            {
                var response = new DataSet("Company") { Locale = CultureInfo.InvariantCulture };
                var companyTable = new DataTable("Company") {Locale = CultureInfo.InvariantCulture};
                companyTable.Columns.Add("CompID");
                companyTable.Columns.Add("Name");
                companyTable.Columns.Add("Contract_Start");
                companyTable.Columns.Add("Contract_End");
                companyTable.Columns.Add("MaxUsers");
                companyTable.Columns.Add("ActualUsers");
                companyTable.Columns.Add("FreeUsers");
                companyTable.Columns.Add("IsPublisher");
                companyTable.Columns.Add("PilotType");
                companyTable.Columns.Add("CompanyType");
                response.Tables.Add(companyTable);
                var totalResultTable = new DataTable("TotalResult") { Locale = CultureInfo.InvariantCulture };
                totalResultTable.Columns.Add("TotalResult");
                response.Tables.Add(totalResultTable);
                return response;
            }
        }

        #endregion
    }
}