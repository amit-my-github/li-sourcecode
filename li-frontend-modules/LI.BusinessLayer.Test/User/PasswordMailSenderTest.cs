using LI.BusinessLayer.Company;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Send mail for generate password test class
    /// </summary>
    [TestClass]
    public class PasswordMailSenderTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IPasswordMailSender _target;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock user list provider
        /// </summary>
        private Mock<IUserListProvider> _mockUserListProvider;

        /// <summary>
        /// The mock company detail
        /// </summary>
        private Mock<ICompanyDetail> _mockCompanyDetail;

        /// <summary>
        /// The mock user detail provider
        /// </summary>
        private Mock<IUserDetailProvider> _mockUserDetailProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockMailManager = new Mock<IMailManager>();
            _mockUserListProvider = new Mock<IUserListProvider>();
            _mockCompanyDetail = new Mock<ICompanyDetail>();
            _mockUserDetailProvider = new Mock<IUserDetailProvider>();
            _target = new PasswordMailSender(SubSiteCode.LegalIntelligence, _mockMailManager.Object, _mockUserListProvider.Object, _mockCompanyDetail.Object, _mockUserDetailProvider.Object)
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
        /// Scenario: Request to send mail for generated password for SSO user from Create Password page.
        /// Expectation: The send mail function should call IsSendMailSuccess and return success.
        /// </summary>
        [TestMethod]
        public void IsSendMailSuccessForSsoUserTest()
        {
            //Arrange
            _mockCompanyDetail.Setup(x => x.IsCustomerSsoEnabled(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _mockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.EnglishUnitedStates);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockCompanyDetail.Setup(x => x.IsMailToCompanyAdminsRequired(It.IsAny<int>())).Returns(true);
            _mockUserListProvider.Setup(x => x.GetCompanyAdminEmailDetailsByUserEmail(It.IsAny<string>())).Returns(CompanyAdminEmailList);

            //Act
            var actual = _target.Send(PasswordMailInfo);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Request to send mail for generated password for non-SSO i.e. Regular user from Create Password page.
        /// Expectation: The send mail function should call IsSendMailSuccess and return success.
        /// </summary>
        [TestMethod]
        public void IsSendMailSuccessForNonSsoUserTest()
        {
            //Arrange
            _mockCompanyDetail.Setup(x => x.IsCustomerSsoEnabled(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockCompanyDetail.Setup(x => x.IsMailToCompanyAdminsRequired(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Send(PasswordMailInfo);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Request to send mail for generated password for SSO user from Unblock User page.
        /// Expectation: The send mail function should call IsSendMailSuccess and return success.
        /// </summary>
        [TestMethod]
        public void IsSendMailSuccessForSsoUserFromUnblockUserPageTest()
        {
            //Arrange
            _mockCompanyDetail.Setup(x => x.IsCustomerSsoEnabled(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockCompanyDetail.Setup(x => x.IsMailToCompanyAdminsRequired(It.IsAny<int>())).Returns(true);
            _mockUserListProvider.Setup(x => x.GetCompanyAdminEmailDetailsByUserEmail(It.IsAny<string>())).Returns(CompanyAdminEmailList);

            //Act
            var actual = _target.Send(PasswordMailInfo);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Request to send mail for generated password for SSO user from Unblock User page.
        /// Expectation: The send mail function should call IsSendMailSuccess and return success.
        /// </summary>
        [TestMethod]
        public void IsSendMailSuccessForNonSsoUserFromUnblockUserPageTest()
        {
            //Arrange
            _mockCompanyDetail.Setup(x => x.IsCustomerSsoEnabled(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockCompanyDetail.Setup(x => x.IsMailToCompanyAdminsRequired(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Send(PasswordMailInfo);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Request to send mail for invalid email address from Unblock User page.
        /// Expectation: The send mail function should not call IsSendMailSuccess and return failure.
        /// </summary>
        [TestMethod]
        public void IsSendMailSuccessForInvalidEmailTest()
        {
            //Arrange
            _mockCompanyDetail.Setup(x => x.IsCustomerSsoEnabled(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockCompanyDetail.Setup(x => x.IsMailToCompanyAdminsRequired(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Send(PasswordMailInfoInvalidEmail);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Request to send mail for generated password for unblock user from Create Password page.
        /// Expectation: The send mail function should call IsSendMailSuccess and return success.
        /// </summary>
        [TestMethod]
        public void IsSendMailSuccessForUnblockUserTest()
        {
            //Arrange
            _mockCompanyDetail.Setup(x => x.IsCustomerSsoEnabled(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockCompanyDetail.Setup(x => x.IsMailToCompanyAdminsRequired(It.IsAny<int>())).Returns(true);
            _mockUserListProvider.Setup(x => x.GetCompanyAdminEmailDetailsByUserEmail(It.IsAny<string>())).Returns(CompanyAdminEmailList);

            //Act
            var actual = _target.Send(PasswordMailInfoForUnblock);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Request to send mail for generated password for unblock sso user whoses  .
        /// Expectation: The send mail function should call IsSendMailSuccess and return success.
        /// </summary>
        [TestMethod]
        public void IsSendMailSuccessForUnblockSsoUserTest()
        {
            //Arrange
            var passwordMailInfo = PasswordMailInfoForUnblock;
            passwordMailInfo.SsoPasswordGenerated = true;
            _mockCompanyDetail.Setup(x => x.IsCustomerSsoEnabled(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockCompanyDetail.Setup(x => x.IsMailToCompanyAdminsRequired(It.IsAny<int>())).Returns(true);
            _mockUserListProvider.Setup(x => x.GetCompanyAdminEmailDetailsByUserEmail(It.IsAny<string>())).Returns(CompanyAdminEmailList);

            //Act
            var actual = _target.Send(passwordMailInfo);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Request to send mail for null request.
        /// Expectation: The send mail function should return failure.
        /// </summary>
        [TestMethod]
        public void IsSendMailSuccessForNullRequestTest()
        {
            //Act
            var actual = _target.Send(null);

            //Assert
            Assert.IsFalse(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the application user.
        /// </summary>
        /// <value>
        /// The application user.
        /// </value>
        private static AppUser AppUser
        {
            get
            {
                return new AppUser { UserId = 1, FullName = "test1", Email = "Test1@test.com" };
            }
        }

        /// <summary>
        /// Gets the application user invalid email.
        /// </summary>
        /// <value>
        /// The application user invalid email.
        /// </value>
        private static AppUser AppUserInvalidEmail
        {
            get
            {
                return new AppUser { UserId = 1, FullName = "test1", Email = "Test1" };
            }
        }

        /// <summary>
        /// Gets the password mail information.
        /// </summary>
        /// <value>
        /// The password mail information.
        /// </value>
        private static PasswordMailInfo PasswordMailInfo
        {
            get
            {
                return new PasswordMailInfo
                {
                    Password = "test",
                    IsUnblockUser = false,
                    SiteCodeList = SiteInformationDtoList,
                    LoggedInUserRole = UserRoles,
                    User = AppUser
                };
            }
        }

        /// <summary>
        /// Gets the password mail information invalid email.
        /// </summary>
        /// <value>
        /// The password mail information invalid email.
        /// </value>
        private static PasswordMailInfo PasswordMailInfoInvalidEmail
        {
            get
            {
                return new PasswordMailInfo
                {
                    Password = "test",
                    IsUnblockUser = false,
                    SiteCodeList = SiteInformationDtoList,
                    LoggedInUserRole = UserRoles,
                    User = AppUserInvalidEmail
                };
            }
        }

        /// <summary>
        /// Gets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        private static List<string> UserRoles
        {
            get { return new List<string>(new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator }); }
        }

        /// <summary>
        /// Gets the site information DTO list.
        /// </summary>
        /// <value>
        /// The site information DTO list.
        /// </value>
        private static List<SiteInformationDTO> SiteInformationDtoList
        {
            get
            {
                var siteInformationDtoList = new List<SiteInformationDTO>();
                {
                    var siteInformationDto = new SiteInformationDTO { ID = 1, Code = "LI" };
                    siteInformationDtoList.Add(siteInformationDto);
                    siteInformationDto = new SiteInformationDTO { ID = 2, Code = "PI" };
                    siteInformationDtoList.Add(siteInformationDto);
                }
                return siteInformationDtoList;
            }
        }

        /// <summary>
        /// Gets the company admin email list.
        /// </summary>
        /// <value>
        /// The company admin email list.
        /// </value>
        private static List<string> CompanyAdminEmailList
        {
            get
            {
                return new List<string>(new[] { "admin1@admin.com", "admin2@admin.com" });
            }
        }

        /// <summary>
        /// Gets the password mail information for unblock.
        /// </summary>
        /// <value>
        /// The password mail information for unblock.
        /// </value>
        private static PasswordMailInfo PasswordMailInfoForUnblock
        {
            get
            {
                return new PasswordMailInfo
                {
                    Password = "test",
                    IsUnblockUser = true,
                    SiteCodeList = SiteInformationDtoList,
                    LoggedInUserRole = UserRoles,
                    User = AppUser
                };
            }
        }

        #endregion
    }
}
