using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// News list test data.
    /// </summary>
    public static class NewsListTestData
    {
        #region Properties

        /// <summary>
        /// Gets the company news.
        /// </summary>
        /// <value>
        /// The company news.
        /// </value>
        public static ICollection<NewsDTO> CompanyNews
        {
            get
            {
                return new List<NewsDTO>
                {
                    new NewsDTO { ID = 1, Header = "Test",News1 ="Test News",DateAdded = new DateTime(2016, 01, 10, 13, 40, 30),IsEnable = true,CompID = 526,ExpiryDays = 28, SiteID = null,CreatedByUserName = "Harshad" },
                    new NewsDTO { ID = 2, Header = "Test1",News1 ="Test News1",DateAdded = new DateTime(2016, 01, 11, 13, 40, 30),IsEnable = true,CompID = 526,ExpiryDays = 28,SiteID = null,CreatedByUserName = "Harshad"},
                    new NewsDTO { ID = 3, Header = "Test2",News1 ="Test News2",DateAdded = new DateTime(2016, 01, 12, 13, 40, 30),IsEnable = true,CompID = 526,ExpiryDays = 28,SiteID = null,CreatedByUserName = "Harshad"},
                    new NewsDTO { ID = 4, Header = "Test3",News1 ="Test News3",DateAdded = new DateTime(2016, 01, 13, 13, 40, 30),IsEnable = true,CompID = 526,ExpiryDays = 28,SiteID = null,CreatedByUserName = "Harshad"},
                    new NewsDTO { ID = 5, Header = "Test4",News1 ="Test News4",DateAdded = new DateTime(2016, 01, 14, 13, 40, 30),IsEnable = true,CompID = 526,ExpiryDays = 28,SiteID = null,CreatedByUserName = "Harshad"}
                };
            }
        }

        /// <summary>
        /// Gets the empty news.
        /// </summary>
        /// <value>
        /// The empty news.
        /// </value>
        public static List<NewsDTO> EmptyNews => null;

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <value>
        /// The news.
        /// </value>
        public static List<NewsDTO> News
        {
            get
            {
                return new List<NewsDTO>
                {
                    new NewsDTO {ID = 10, Header = "Test", IsArchive = true, News1 = "Test News", DateAdded = new DateTime(2016, 01, 10, 13, 40, 30), IsEnable = true,  ExpiryDays = 28, SiteID = null, CompanyType = 1},
                    new NewsDTO {ID = 11, Header = "news letter", IsArchive = false, News1 = "news letter", DateAdded = new DateTime(2016, 01, 11, 13, 40, 30), IsEnable = true, ExpiryDays = null, SiteID = null, CompanyType = null},
                    new NewsDTO {ID = 12, Header = "Test2", IsArchive = true, News1 = "Test News2", DateAdded = new DateTime(2016, 01, 12, 13, 40, 30), IsEnable = true,  ExpiryDays = null, SiteID = null, CompanyType = 1},
                    new NewsDTO {ID = 13, Header = "Test3", IsArchive = true, News1 = "Test News3", DateAdded = new DateTime(2016, 01, 13, 13, 40, 30), IsEnable = true,  ExpiryDays = 28, SiteID = null, CompanyType = 1},
                    new NewsDTO {ID = 14, Header = "Test4", IsArchive = true, News1 = "Test News4", DateAdded = new DateTime(2016, 01, 14, 13, 40, 30), IsEnable = true,  ExpiryDays = 0, SiteID = null, CompanyType = 1}
                };
            }
        }


        #endregion
    }
}
