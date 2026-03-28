using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Dossier;
using LI.NewsletterSender.Log;
using LI.NewsletterSender.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace LI.NewsletterSender.Test
{
    /// <summary>
    /// Dossier provider test class.
    /// </summary>
    [TestClass]
    public class DossierProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierProvider _target;

        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new DossierProvider
            {
                Logger = MockLogger.Object,
                NewsletterSender = MockNewsletterSender.Object
            };
        }

        #endregion

        #region TestMethods

        /// <summary>
        /// Scenario: Method for retriving dossier for sending newsletter but passes invalid dossier(s) which does not exist.
        /// Expectation: Result should be null and log the info.
        /// </summary>
        [TestMethod]
        public void GetDossierForNewsletterNullTest()
        {
            //Arrange
            var dossiers = new List<long> { 4542, 4748 };
            MockNewsletterSender.Setup(x => x.GetDossierSubscription(It.IsAny<ICollection<long>>())).Returns((ICollection<DossierSubscriptionResponse>)null);
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();

            //Act
            var actual = _target.GetDossierForNewsletter(dossiers);

            //Assert
            Assert.IsNotNull(actual);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Method for retriving dossier for sending newsletter.
        /// Expectation: Result should not be null and returns the dossier(s) for sending newsletter and log dossier(s) for which newsletter will not send.
        /// </summary>
        [TestMethod]
        public void GetDossierForNewsletterTest()
        {
            //Arrange
            var dossiers = new List<long> { 4542, 4748, 4789, 4987 };
            MockNewsletterSender.Setup(x => x.GetDossierSubscription(It.IsAny<ICollection<long>>())).Returns(DossierSubscriptionResponse);
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();

            //Act
            var actual = _target.GetDossierForNewsletter(dossiers);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Exactly(5));
        }

        /// <summary>
        /// Scenario: Method for retriving dossier for sending newsletter.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDossierForNewsletterHavingNoRecipientTest()
        {
            //Arrange
            var dossiers = new List<long> { 4542, 4748, 4789, 4987 };
            MockNewsletterSender.Setup(x => x.GetDossierSubscription(It.IsAny<ICollection<long>>())).Returns(DossierHavingNoRecipient);
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();

            //Act
            var actual = _target.GetDossierForNewsletter(dossiers);

            //Assert
            Assert.IsNotNull(actual);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Exactly(3));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the dossier subscription response.
        /// </summary>
        /// <value>
        /// The dossier subscription response.
        /// </value>
        private static ICollection<DossierSubscriptionResponse> DossierSubscriptionResponse
        {
            get
            {
                return new List<DossierSubscriptionResponse>
                {
                    new DossierSubscriptionResponse {DossierId = 4542, DossierName = "Dossier 1", OwnerId = 11475, OwnerEmail = "abc@test1.comx", IsDossierHasRecipient = true, IsSendNewsletter = true, SubSiteCode = SubSiteCode.LegalIntelligence},
                    new DossierSubscriptionResponse {DossierId = 4748, DossierName = "Dossier 2", OwnerId = 11476, OwnerEmail = "abc@test1.comx", IsDossierHasRecipient = true, IsSendNewsletter = false, SubSiteCode = SubSiteCode.LegalIntelligence},
                    new DossierSubscriptionResponse {DossierId = 4789, DossierName = "Dossier 3", OwnerId = 11478, OwnerEmail = "abc@test1.comx", IsDossierHasRecipient = false, IsSendNewsletter = false, SubSiteCode = SubSiteCode.LegalIntelligence},
                    new DossierSubscriptionResponse {DossierId = 4987, DossierName = "Dossier 4", OwnerId = 11479, OwnerEmail = "abc@test1.comx", IsDossierHasRecipient = true, IsSendNewsletter = false, SubSiteCode = SubSiteCode.LegalIntelligence}
                };
            }
        }

        /// <summary>
        /// Gets the dossier having no recipient.
        /// </summary>
        /// <value>
        /// The dossier having no recipient.
        /// </value>
        private static ICollection<DossierSubscriptionResponse> DossierHavingNoRecipient
        {
            get
            {
                return new List<DossierSubscriptionResponse>
                {
                    new DossierSubscriptionResponse {DossierId = 4542, DossierName = "Dossier 1", OwnerId = 11475, OwnerEmail = "abc@test1.comx", IsDossierHasRecipient = false, IsSendNewsletter = false, SubSiteCode = SubSiteCode.LegalIntelligence}
                };
            }
        }

        #endregion
    }
}
