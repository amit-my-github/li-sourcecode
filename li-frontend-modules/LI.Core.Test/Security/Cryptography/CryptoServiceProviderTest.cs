using LI.Core.Security.Cryptography;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Security.Cryptography
{
    /// <summary>
    /// Crypto service provider test class
    /// </summary>
    [TestClass]
    public class CryptoServiceProviderTest : TestBase
    {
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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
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
        /// Scenario: Test GetSHA1Hash method with null
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        // ReSharper disable InconsistentNaming
        public void GetSHA1HashWithNullTest()
        // ReSharper restore InconsistentNaming
        {
            //Arrange
            var expected = string.Empty;

            //Act
            var actual = CryptoServiceProvider.GetSHA1Hash(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetSHA1Hash method
        /// Expectation: Result should match with expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA1Hash(System.String)")]
        [TestMethod]
        // ReSharper disable InconsistentNaming
        public void GetSHA1HashTest()
        // ReSharper restore InconsistentNaming
        {
            //Arrange
            const string text = "Welcome@321%HG$";
            const string expected = "DBA6967E33994B16462DF1A1A0AB9D9E3C14E180";

            //Act
            var actual = CryptoServiceProvider.GetSHA1Hash(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetSHA512Hash method with null
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetSHA512HashWithNullTest()
        {
            //Arrange
            var expected = string.Empty;

            //Act
            var actual = CryptoServiceProvider.GetSHA512Hash(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetSHA512Hash method
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        [TestMethod]
        public void GetSHA512HashTest()
        {
            //Arrange
            const string text = "Welcome@321%HG$";
            const string expected = "28f046e84d39925e7ac848abaa08ac938d186ad6ffe2c3078159f8a582b2587549a36306426f3b91f4b454b463bca80b9999d08c3ef5af631e9eb2e90ade8270";

            //Act
            var actual = CryptoServiceProvider.GetSHA512Hash(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetSaltedSHA512Hash method
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSaltedSHA512Hash(System.String)")]
        [TestMethod]
        public void GetSaltedSHA512HashTest()
        {
            //Arrange
            const string text = "76543";
            const string expected = "db4850d24b3bd9b9219c8f03a3a0eab6a803bdb5b80e48a0baedaa05740a71854b1925761f7bb9f34926550e2b67951c2a65e0a718a684d6ce0c83c270511ffe";

            //Act
            var actual = CryptoServiceProvider.GetSaltedSHA512Hash(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetSaltedSHA512Hash method with null
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetSaltedSHA512HashWithNullTest()
        {
            //Arrange
            var expected = string.Empty;

            //Act
            var actual = CryptoServiceProvider.GetSaltedSHA512Hash(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test EncryptAES method for null data
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        // ReSharper disable InconsistentNaming
        public void EncryptAESNullDataTest()
        // ReSharper restore InconsistentNaming
        {
            //Arrange
            var expected = string.Empty;

            //Act
            var actual = CryptoServiceProvider.EncryptAES(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test EncryptAES method
        /// Expectation: Result should match with expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [TestMethod]
        // ReSharper disable InconsistentNaming
        public void EncryptAESTest()
        // ReSharper restore InconsistentNaming
        {
            //Arrange
            const string text = "Test=123&Test(3);80#$@%OK?{}=:";
            const string expected = "fXCnmoJsMxJ+s+7WUIMQX8vO01Z9EAZ+JKwedn8TP+c=";

            //Act
            var actual = CryptoServiceProvider.EncryptAES(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test DecryptAES method for null data
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        // ReSharper disable InconsistentNaming
        public void DecryptAESNullDataTest()
        // ReSharper restore InconsistentNaming
        {
            //Arrange
            var expected = string.Empty;

            //Act
            var actual = CryptoServiceProvider.DecryptAES(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test DecryptAES method
        /// Expectation: Result should match with expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.DecryptAES(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "fXCnmoJsMxJ")]
        [TestMethod]
        // ReSharper disable InconsistentNaming
        public void DecryptAESTest()
        // ReSharper restore InconsistentNaming
        {
            //Arrange
            const string expected = "Test=123&Test(3);80#$@%OK?{}=:";
            const string value = "fXCnmoJsMxJ+s+7WUIMQX8vO01Z9EAZ+JKwedn8TP+c=";

            //Act
            var actual = CryptoServiceProvider.DecryptAES(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test CreatePbkdf2Hash method
        /// Expectation: Result should match with expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbkdf")]
        [TestMethod]
        public void CreatePbkdf2HashTest()
        {
            //Arrange
            const string value = "85947FAB-1A7C-477D-A540-26E6EE4E8B00";

            //Act
            var actual = CryptoServiceProvider.CreatePbkdf2Hash(value);
            char[] delimiter = { ':' };
            var split = actual.Split(delimiter);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("v2", split[0]);
        }

        /// <summary>
        /// Scenario: Test GenerateKey method
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GenerateKeyNullTest()
        {
            //Act
            var actual = CryptoServiceProvider.CreatePbkdf2Hash(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test VerifyPbkdf2Hash method with guid and stored key with version 1
        /// Expectation: Result should match with expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbkdf")]
        [TestMethod]
        public void VerifyPbkdf2HashTest()
        {
            //Arrange
            const string value = "v1:zbBfVJ6dIvjRlrojvFFheJmOjwag0OVFQLAdP1LywIg=:sBNh884c4kKDJEawVY7XtHlYMQG5GDx81KFia/JvM7w=";

            //Act
            var actual = CryptoServiceProvider.VerifyPbkdf2Hash("85947FAB-1A7C-477D-A540-26E6EE4E8B00", value);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test VerifyPbkdf2Hash method with guid and stored key with version 2 
        /// Expectation: Result should match with expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbkdf")]
        [TestMethod]
        public void VerifyPbkdf2HashVersion2Test()
        {
            //Arrange
            const string value = "v2:GBBmb6Hhf53zSi8QcPWdOpWhZCH67M85qSK35FXdc3Q=:jc8GAvuktoNHlG1BW4wnR5foHj9e2G29fA6C30qgEic=";

            //Act
            var actual = CryptoServiceProvider.VerifyPbkdf2Hash("test", value);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test VerifyPbkdf2Hash method when hash is invalid
        /// Expectation: Result should match with expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbkdf")]
        [TestMethod]
        public void VerifyPbkdf2HashWithInvalidHashTest()
        {
            //Arrange
            const string value = "VqsWvm+utGCAed7OXXHiHlbn0O07XdLArd0+UN86Pi8";

            //Act
            var actual = CryptoServiceProvider.VerifyPbkdf2Hash("85947FAB-1A7C-477D-A540-26E6EE4E8B00", value);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test VerifyPbkdf2Hash method with invalid key
        /// Expectation: Result should match with expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbkdf")]
        [TestMethod]
        public void VerifyPbkdf2HashWithInvalidKeyTest()
        {
            //Arrange
            const string value = "lo60BG3IqKRg4rugaf/8bT2XnJPsAUwSU8IXOjm6/NQ=:YTwhIGwqHw9G02wYpklpejFc1pdVdhzieSyPnbuBciM=";

            //Act
            var actual = CryptoServiceProvider.VerifyPbkdf2Hash("58745FAB-1A7C-477D-A540-26E6EE4E8B00", value);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test VerifyPbkdf2Hash method with empty string
        /// Expectation: Result should match with expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbkdf")]
        [TestMethod]
        public void VerifyPbkdf2HashWithEmptyStringTest()
        {
            //Act
            var actual = CryptoServiceProvider.VerifyPbkdf2Hash("58745FAB-1A7C-477D-A540-26E6EE4E8B00", string.Empty);

            //Assert
            Assert.AreEqual(false, actual);
        }
        
        #endregion
    }
}
