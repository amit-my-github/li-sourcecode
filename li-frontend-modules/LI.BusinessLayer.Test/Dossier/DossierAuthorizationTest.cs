using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Repository.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier authorization test class
    /// </summary>
    [TestClass]
    public class DossierAuthorizationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierAuthorization _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierRepository.Setup(x => x.GetAccessibleDossiers(It.IsAny<int>(), new List<long> { 123 }, It.IsAny<DossierAuthorizationMode>())).Returns(GenerateTestData());

            _target = new DossierAuthorization("LI", _mockDossierRepository.Object)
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
        /// Scenario: Test AuthorizeDossierAccess with unauthorized user
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void AuthorizeDossierAccessWithUnauthorizedUserTest()
        {
            //Act
            var actual = _target.AuthorizeDossierAccess(444, new List<long> { 456 }, DossierAuthorizationMode.Access);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test AuthorizeDossierAccess with authorized user
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void AuthorizeDossierAccessWithAuthorizedUserTest()
        {
            //Act
            var actual = _target.AuthorizeDossierAccess(444, new List<long> { 123 }, DossierAuthorizationMode.Access);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test AuthorizeDossierAccess with no dossier id passed
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void AuthorizeDossierAccessWithNoDossierIdTest()
        {
            //Act
            var actual = _target.AuthorizeDossierAccess(444, null, DossierAuthorizationMode.Access);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Generates the test data.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GenerateTestData()
        {
            var dossierAccessData = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dt = new DataTable
            {
                Locale = CultureInfo.InvariantCulture
            };
            dt.Columns.Add("DossierId", typeof(long));
            var dr = dt.NewRow();
            dr["DossierId"] = 123;
            dt.Rows.Add(dr);

            dossierAccessData.Tables.Add(dt);
            return dossierAccessData;
        }

        #endregion
    }
}