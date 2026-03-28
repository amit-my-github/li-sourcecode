using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Access code filter provider test class
    /// </summary>
    [TestClass]
    public class AccessCodeListTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccessCodeList _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes
        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _target = new AccessCodeList("LI", _mockAccessCodeRepository.Object)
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

        #region Methods

        /// <summary>
        /// Scenario: Test method for "GetAccessCodes".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodes()).Returns(AccessCodes);

            //Act
            var actual = _target.GetAccessCodes();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(AccessCodes.ElementAt(0).AccessCode1, actual.ElementAt(0).AccessCode);
            Assert.AreEqual(AccessCodes.ElementAt(1).AccessCode1, actual.ElementAt(1).AccessCode);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public static ICollection<AccessCodesDTO> AccessCodes
        {
            get
            {
                return new List<AccessCodesDTO>
                {
                    new AccessCodesDTO { AccessCodeID = 1, AccessCode1= "Test"},
                    new AccessCodesDTO { AccessCodeID = 2, AccessCode1= "Test2"}
                };
            }
        }
        #endregion
    }
}
