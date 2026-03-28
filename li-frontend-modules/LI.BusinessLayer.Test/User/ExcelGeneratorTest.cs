using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Excel generator test class
    /// </summary>
    [TestClass]
    public class ExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExcelGenerator _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new ExcelGenerator("LI")
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Method

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Act
            var actual = _target.Export(ExportUserData);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export user data.
        /// </summary>
        /// <value>
        /// The export user data.
        /// </value>
        private static List<UserData> ExportUserData
        {
            get
            {
                var userDataList = new List<UserData>();
                {
                    var userData = new UserData { Name = "test user", Email = "test@test.com", Telephone = "8980259665", Department = "IT", FunctionArea = "", StartDate = new DateTime(2012, 04, 01), Status = 'N' };
                    userDataList.Add(userData);
                    var userData1 = new UserData { Name = "test user1", Email = "test@test1.com", Telephone = "", Department = "admin", FunctionArea = "NINTec", StartDate = new DateTime(2012, 09, 01), Status = 'D' };
                    userDataList.Add(userData1);
                    var userData2 = new UserData { Name = "test user2", Email = "test@test2.com", Telephone = "079-26754818", Department = "admin", FunctionArea = "NINTec", StartDate = null, Status = 'V' };
                    userDataList.Add(userData2);
                    var userData3 = new UserData { Name = "test user3", Email = "test@test3.com", Telephone = "", Department = "admin", FunctionArea = "Senior Developer", StartDate = new DateTime(2012, 04, 01), Status = 'S' };
                    userDataList.Add(userData3);
                    var userData4 = new UserData { Name = "test user4", Email = "test@test4.com", Telephone = "", Department = "admin", FunctionArea = "", StartDate = new DateTime(2012, 04, 01), Status = 'F' };
                    userDataList.Add(userData4);
                    var userData5 = new UserData { Name = "test user5", Email = "test@test5.com", Telephone = "", Department = "admin", FunctionArea = "NINTec", StartDate = new DateTime(2012, 04, 01), Status = 'B' };
                    userDataList.Add(userData5);
                    var userData6 = new UserData { Name = "test user6", Email = "test@test6.com", Telephone = "", Department = "admin", FunctionArea = "Operator", StartDate = new DateTime(2012, 04, 01), Status = 'U' };
                    userDataList.Add(userData6);
                    var userData7 = new UserData { Name = "test user7", Email = "test@test7.com", Telephone = "", Department = "admin", FunctionArea = "NINTec", StartDate = new DateTime(2012, 04, 01)};
                    userDataList.Add(userData7);
                }
                return userDataList;
            }
        }

        #endregion
    }
}
