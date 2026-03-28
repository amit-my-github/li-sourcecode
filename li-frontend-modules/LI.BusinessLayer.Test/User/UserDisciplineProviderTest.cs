using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// User discipline provider test class
    /// </summary>
    [TestClass]
    public class UserDisciplineProviderTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserDisciplineProvider _target;

        /// <summary>
        /// The mock user discipline repository
        /// </summary>
        private Mock<IUserDisciplineRepository> _mockUserDisciplineRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockUserDisciplineRepository = new Mock<IUserDisciplineRepository>();
            _target = new UserDisciplineProvider(SubSiteCode.LegalIntelligence, _mockUserDisciplineRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test GetUserDisciplines method.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetUserDisciplinesTest()
        {
            //Arrange
            _mockUserDisciplineRepository.Setup(x => x.GetDisciplines()).Returns(UserDisciplines);

            //Act
            var actual = _target.GetUserDisciplines();

            //Assert
            Assert.IsNotNull(actual);
            var disciplines = actual.ToList();
            Assert.AreEqual(2, disciplines.Count, "Count is not equal");
            Assert.AreEqual(1, disciplines[0].Id, "Id is not equal");
            Assert.AreEqual("abc", disciplines[0].Discipline, "Discipline is not equal");
            Assert.AreEqual(2, disciplines[1].Id, "Id is not equal");
            Assert.AreEqual("xyz", disciplines[1].Discipline, "Discipline is not equal");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user disciplines.
        /// </summary>
        /// <value>
        /// The user disciplines.
        /// </value>
        private static ICollection<UserDisciplineDTO> UserDisciplines
        {
            get
            {
                var userDisciplines = new List<UserDisciplineDTO>
                {
                    new UserDisciplineDTO
                    {
                        Id = 1,
                        Discipline = "abc"
                    },
                    new UserDisciplineDTO
                    {
                        Id = 2,
                        Discipline = "xyz"
                    }
                };
                return userDisciplines;
            }
        }

        #endregion
    }
}
