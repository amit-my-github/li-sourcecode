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
    /// Newsletter sender processor test
    /// </summary>
    [TestClass]
    public class NewsletterSenderProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INewsletterSenderProcessor _target;

        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new NewsletterSenderProcessor
            {
                Logger = MockLogger.Object,
                Dossier = MockDossier.Object,
                DossierProvider = MockDossierProvider.Object,
                UserDetailProvider = MockUserDetailProvider.Object
            };
        }

        #endregion

        #region TestMethods

        /// <summary>
        /// Scenario: When dossier(s) are passed to send the newsletter.
        /// Expectation: User will get mail and required infomations are logged.
        /// </summary>
        [TestMethod]
        public void SendSuccessTest()
        {
            //Arrange
            var dossierids = new List<long> { 4542, 4748, 4692 };
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockDossierProvider.Setup(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>())).Returns(Dossier);
            MockDossier.Setup(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ResponseStatus.Success);

            //Act
            _target.Send(dossierids);

            //Assert
            MockDossier.Verify(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            MockDossierProvider.Verify(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Exactly(2));
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When dossier(s) are passed to send the newsletter but dossier contain no documents.
        /// Expectation: User will not get any mail and required infomations are logged.
        /// </summary>
        [TestMethod]
        public void SendNoDocumentFoundTest()
        {
            //Arrange
            var dossierids = new List<long> { 4542, 4748, 4692 };
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockDossierProvider.Setup(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>())).Returns(Dossier);
            MockDossier.Setup(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ResponseStatus.DocumentNotFound);

            //Act
            _target.Send(dossierids);

            //Assert
            MockDossier.Verify(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            MockDossierProvider.Verify(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Exactly(2));
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When dossier(s) are passed to send the newsletter but failed to send newsletter due to any reason.
        /// Expectation: User will not get any mail and required infomations and warnings are logged.
        /// </summary>
        [TestMethod]
        public void SendFailedTest()
        {
            //Arrange
            var dossierids = new List<long> { 4542, 4748, 4692 };
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockDossierProvider.Setup(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>())).Returns(Dossier);
            MockDossier.Setup(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>())).Returns((string)null);

            //Act
            _target.Send(dossierids);

            //Assert
            MockDossier.Verify(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            MockDossierProvider.Verify(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Once);
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When dossier(s) are passed to send the newsletter but exception raised while sending
        /// Expectation: User will not get any mail and required infomations and errors are logged.
        /// </summary>
        [TestMethod]
        public void SendExceptionTest()
        {
            //Arrange
            var dossierids = new List<long> { 4542, 4748, 4692 };
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockDossierProvider.Setup(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>())).Returns(Dossier);
            MockDossier.Setup(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>())).Throws<System.IO.IOException>();

            //Act
            _target.Send(dossierids);

            //Assert
            MockDossier.Verify(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            MockDossierProvider.Verify(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Once);
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When dossier(s) are passed to send the newsletter but no dossier is found for sending newsletter.
        /// Expectation: User will not get any mail and required infomations are logged.
        /// </summary>
        [TestMethod]
        public void SendWhenNoDossierFoundForNewsletter()
        {
            //Arrange
            var dossierids = new List<long> { 4542, 4748, 4692 };
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockDossierProvider.Setup(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>())).Returns((ICollection<DossierSubscriptionResponse>) null);

            //Act
            _target.Send(dossierids);

            //Assert
            MockDossier.Verify(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            MockDossierProvider.Verify(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Exactly(1));
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When dossier(s) are passed to send the newsletter but user don't have access to that dossier.
        /// Expectation: User will not get any mail and required infomations are logged.
        /// </summary>
        [TestMethod]
        public void SendWhenNoAccessToDossierTest()
        {
            //Arrange
            var dossierids = new List<long> {4542};
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockDossierProvider.Setup(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>())).Returns(Dossier);
            MockDossier.Setup(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ResponseStatus.NoAccess);

            //Act
            _target.Send(dossierids);

            //Assert
            MockDossier.Verify(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            MockDossierProvider.Verify(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Exactly(2));
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When dossier(s) are passed to send the newsletter but failed due to some reason.
        /// Expectation: User will not get any mail and required infomations are logged.
        /// </summary>
        [TestMethod]
        public void SendWhenFailedToSendTest()
        {
            //Arrange
            var dossierids = new List<long> { 4542 };
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockDossierProvider.Setup(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>())).Returns(Dossier);
            MockDossier.Setup(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ResponseStatus.Failure);

            //Act
            _target.Send(dossierids);

            //Assert
            MockDossier.Verify(x => x.SendNewsletter(It.IsAny<SendNewsletterRequest>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            MockDossierProvider.Verify(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Exactly(2));
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets or sets the dossier.
        /// </summary>
        /// <value>
        /// The dossier.
        /// </value>
        private static ICollection<DossierSubscriptionResponse> Dossier
        {
            get
            {
                return new List<DossierSubscriptionResponse>
                {
                    new DossierSubscriptionResponse
                    {
                        DossierId = 4542,
                        DossierName = "Dossier1",
                        IsDossierHasRecipient = true,
                        IsSendNewsletter = true,
                        OwnerId = 114754,
                        OwnerEmail = "abc@test.comx",
                        SubSiteCode = "LI"
                    }
                };
            }
        }

        #endregion
    }
}
