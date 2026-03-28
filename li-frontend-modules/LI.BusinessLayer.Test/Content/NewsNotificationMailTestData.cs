using LI.BusinessLayer.Configuration;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Content;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// News notification mail test data.
    /// </summary>
    public static class NewsNotificationMailTestData
    {

        #region Properties

        /// <summary>
        /// Gets the news emails data.
        /// </summary>
        /// <value>
        /// The news emails data.
        /// </value>
        public static DataTable NewsEmailsData
        {
            get
            {
                var selectedData = new DataTable("NewsEmails") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserID", typeof(int));
                selectedData.Columns.Add("fullname");
                selectedData.Columns.Add("Name");
                selectedData.Columns.Add("email");
                selectedData.Columns.Add("sitename");
                selectedData.Rows.Add(1, "user1", "GWN & Officiële  kantoor's..", "user1@gwn.comx", "LI");
                selectedData.Rows.Add(2, "user2", "test company", "test@test.com", "LI");
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the news emails data set.
        /// </summary>
        /// <value>
        /// The news emails data set.
        /// </value>
        public static DataSet NewsEmailsDataSet
        {
            get
            {
                var response = new DataSet("NewsEmails") { Locale = CultureInfo.InvariantCulture };
                var newsEmailTable = NewsEmailsData;
                response.Tables.Add(newsEmailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the news emails null sub site data.
        /// </summary>
        /// <value>
        /// The news emails null sub site data.
        /// </value>
        public static DataTable NewsEmailsNullSubSiteData
        {
            get
            {
                var selectedData = new DataTable("NewsEmails") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserID", typeof(int));
                selectedData.Columns.Add("fullname");
                selectedData.Columns.Add("Name");
                selectedData.Columns.Add("email");
                selectedData.Columns.Add("sitename");
                selectedData.Rows.Add(1, "user1", "GWN & Officiële  kantoor's..", "user1@gwn.comx", "LI");
                selectedData.Rows.Add(2, "user2", "test company", "test@test.com", null);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the news emails null sub site data set.
        /// </summary>
        /// <value>
        /// The news emails null sub site data set.
        /// </value>
        public static DataSet NewsEmailsNullSubSiteDataSet
        {
            get
            {
                var response = new DataSet("NewsEmails") { Locale = CultureInfo.InvariantCulture };
                var newsEmailTable = NewsEmailsNullSubSiteData;
                response.Tables.Add(newsEmailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the news emails empty data.
        /// </summary>
        /// <value>
        /// The news emails empty data.
        /// </value>
        public static DataTable NewsEmailsEmptyData
        {
            get
            {
                var selectedData = new DataTable("NewsEmails") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserID", typeof(int));
                selectedData.Columns.Add("fullname");
                selectedData.Columns.Add("Name");
                selectedData.Columns.Add("email");
                selectedData.Columns.Add("sitename");
                selectedData.Rows.Add(0, "", "", "", "LI");
                selectedData.Rows.Add(0, "", "", "", null);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static Tuple<List<UserDetail>, DataSet, DataSet> UserDetails
        {
            get
            {
                var users = new List<UserDetail> { new UserDetail { Email = "test@test.com", UserId = 11002 }, new UserDetail { Email = "test2@test.com", UserId = 110022 } };
                return new Tuple<List<UserDetail>, DataSet, DataSet>(users, NewsEmailsEmptyDataSet, NewsEmailsEmptyDataSet);
            }
        }

        /// <summary>
        /// Gets the news emails empty data set.
        /// </summary>
        /// <value>
        /// The news emails empty data set.
        /// </value>
        public static DataSet NewsEmailsEmptyDataSet
        {
            get
            {
                var response = new DataSet("NewsEmails") { Locale = CultureInfo.InvariantCulture };
                var newsEmailTable = NewsEmailsEmptyData;
                response.Tables.Add(newsEmailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        public static SiteInformationDTO SiteInformation
        {
            get
            {
                var siteInfo = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    DefaultTheme = "Red",
                    IsDefault = true
                };
                return siteInfo;
            }
        }

        /// <summary>
        /// Gets the empty site information.
        /// </summary>
        /// <value>
        /// The empty site information.
        /// </value>
        public static SiteInformationDTO EmptySiteInformation
        {
            get
            {
                var siteInfo = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = null,
                    DefaultTheme = "Red",
                    IsDefault = true
                };
                return siteInfo;
            }
        }

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <value>
        /// The news.
        /// </value>
        public static News News => new News
        {
            Id = 1,
            Header = "test",
            SubSiteId = 1,
            ExpiryDays = -1,
            IsEnable = true,
            Content = "test content",
            CompanyId = 1
        };

        /// <summary>
        /// Gets the with null sub site news.
        /// </summary>
        /// <value>
        /// The news.
        /// </value>
        public static News NullSubSiteNews => new News
        {
            Id = 1,
            Header = "test",
            SubSiteId = null,
            ExpiryDays = -1,
            IsEnable = true,
            Content = "test content",
            CompanyId = 1
        };

        /// <summary>
        /// Gets the failed recipient.
        /// </summary>
        /// <value>
        /// The failed recipient.
        /// </value>
        public static ICollection<string> FailedRecipient
        {
            get
            {
                var failedRecipient = new List<string>
                    {
                        "<test@test.com>",
                        "<xyz@xyz.com>"

                    };
                return failedRecipient;
            }

        }

        /// <summary>
        /// Gets the report internal news data.
        /// </summary>
        /// <value>
        /// The report internal news data.
        /// </value>
        public static DataTable ReportInternalNewsData
        {
            get
            {
                var selectedData = new DataTable("Report") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserID", typeof(int));
                selectedData.Columns.Add("Company");
                selectedData.Columns.Add("Email");
                selectedData.Columns.Add("Status");
                selectedData.Rows.Add(1, "GWN & Officiële  kantoor's..", "test@test.com", "OK");
                selectedData.Rows.Add(2, "test company", "xyz@xyz.com", "OK");
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the file byte.
        /// </summary>
        /// <value>
        /// The file byte.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public static byte[] FileByte => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        /// <summary>
        /// Gets the news emails data set for email batch.
        /// </summary>
        /// <value>
        /// The news emails data set for email batch.
        /// </value>
        public static DataSet NewsEmailsDataSetForEmailBatch
        {
            get
            {
                var response = new DataSet("NewsEmails") { Locale = CultureInfo.InvariantCulture };
                var newsEmailTable = NewsEmailsDataForEmailBatch;
                response.Tables.Add(newsEmailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the news emails data for email batch.
        /// </summary>
        /// <value>
        /// The news emails data for email batch.
        /// </value>
        public static DataTable NewsEmailsDataForEmailBatch
        {
            get
            {
                var selectedData = new DataTable("NewsEmails") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserID", typeof(int));
                selectedData.Columns.Add("fullname");
                selectedData.Columns.Add("Name");
                selectedData.Columns.Add("email");
                selectedData.Columns.Add("sitename");
                for (var i = 0; i < ConfigurationParameter.MaximumEmailRecipientLimit + 1; i++)
                {
                    selectedData.Rows.Add(1, "user1", "GWN & Officiële  kantoor's..", "user" + i.ToString(CultureInfo.InvariantCulture) + "@gwn.comx", "LI");
                }
                return selectedData;
            }
        }

        #endregion
    }
}
