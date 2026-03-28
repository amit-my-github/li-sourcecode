using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company list parser class
    /// </summary>
    public class CompanyListParser : BusinessBase, ICompanyListParser
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyListParser"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public CompanyListParser(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="companyListData">The company list data.</param>
        /// <returns>
        /// Returns list of company data
        /// </returns>
        public ICollection<CompanyData> Parse(DataTable companyListData)
        {
            var companyListResponses = new List<CompanyData>();
            if (companyListData != null && companyListData.Rows.Count > 0)
            {
                companyListResponses.AddRange(from DataRow dataRow in companyListData.Rows select ParseCompanyData(dataRow));
            }
            return companyListResponses;
        }

        /// <summary>
        /// Parses the company data.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Returns company data 
        /// </returns>
        private static CompanyData ParseCompanyData(DataRow row)
        {
            DateTime? contractEndDate = row["Contract_End"] != DBNull.Value ? Convert.ToDateTime(row["Contract_End"], CultureInfo.InvariantCulture) : (DateTime?)null;
            bool? isPublisher = row["isPublisher"] != DBNull.Value ? Convert.ToBoolean(Convert.ToInt32(row["isPublisher"], CultureInfo.InvariantCulture)) : (bool?)null;
            var pilotType = row["PilotType"] != DBNull.Value ? row["PilotType"].ToString() : null;
            var status = CompanyUtility.GetCompanyStatus(Convert.ToDateTime(row["Contract_Start"], CultureInfo.InvariantCulture), contractEndDate, DateTime.Now);
            var companyList = new CompanyData
                {
                    CompanyId = Convert.ToInt32(row["CompId"], CultureInfo.InvariantCulture),
                    CompanyName = row["Name"].ToString(),
                    CompanyType = CompanyUtility.GetCompanyType(row["CompanyType"].ToString(), isPublisher, pilotType),
                    ContractStartDate = Convert.ToDateTime(row["Contract_Start"], CultureInfo.InvariantCulture),
                    ContractEndDate = contractEndDate,
                    MaximumUser = Convert.ToInt32(row["MaxUsers"], CultureInfo.InvariantCulture),
                    Status = status,
                    NumberOfDaysToCompleteContract = string.Equals(status, CompanyStatus.Valid, StringComparison.Ordinal) ? CompanyUtility.GetNumberOfDaysToCompleteCompanyContract(contractEndDate, DateTime.Now) : null,
                    TotalPaidUser = Convert.ToInt32(row["ActualUsers"], CultureInfo.InvariantCulture),
                    TotalFreeUser = Convert.ToInt32(row["FreeUsers"], CultureInfo.InvariantCulture)
                };
            return companyList;
        }

        #endregion
    }
}