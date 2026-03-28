using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Special feature reader test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SpecialFeatureClientTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISpecialFeatureClient _target;

        /// <summary>
        /// The mock special feature reader
        /// </summary>
        private Mock<ISpecialFeatureReader> _mockSpecialFeatureReader;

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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockSpecialFeatureReader = new Mock<ISpecialFeatureReader>();
            _target = new SpecialFeatureClient(subSiteCode, _mockSpecialFeatureReader.Object)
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
        /// Scenario: Test "GetSpecialFeature" when service response with invalid request url.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSpecialFeatureWithInvalidRequestUrlTest()
        {
            //Arrange 
            var requestedUrl = string.Empty;
            _mockSpecialFeatureReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();

            //Act
            var actualSpecialFeature = _target.GetSpecialFeatures(requestedUrl, new SpecialFeatureLookupContent());

            //Assert
            Assert.IsNotNull(actualSpecialFeature);
            Assert.IsFalse(actualSpecialFeature.HasItem());
            _mockSpecialFeatureReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeature" when special feature not found for request.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSpecialFeatureWithNewSpecialFeatureNotFoundTest()
        {
            //Arrange 
            var actualRequestedUrl = string.Empty;
            var postContent = new SpecialFeatureLookupContent { Field = "LAW_REFERENCE|DocumentType", Value = "{\"10003\":[\"Rechtspraak\"]}" };
            const string expectedRequestedUrl = "http://li-be-idx-t01:8181/content/viewer/references";
            _mockSpecialFeatureReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();
            _mockSpecialFeatureReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Callback((string url, SpecialFeatureLookupContent specialFeatureLookupContent) => { actualRequestedUrl = url; }).Returns("{}");

            //Act
            var actualSpecialFeature = _target.GetSpecialFeatures(expectedRequestedUrl, postContent);

            //Assert
            Assert.IsNotNull(actualSpecialFeature);
            Assert.IsFalse(actualSpecialFeature.HasItem());
            Assert.AreEqual(expectedRequestedUrl, actualRequestedUrl);
            _mockSpecialFeatureReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeature" when service response with empty.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSpecialFeatureTest()
        {
            //Arrange 
            var actualRequestedUrl = string.Empty;
            var postContent = new SpecialFeatureLookupContent { Field = "LAW_REFERENCE|SearchNumbers", Value = "{\"10001\":[\"BWBR0041875 / C36625231\", \"BWBR0041875 / C36625232\"], \"10003\":[\"10003 / 1\", \"10003 / 2\"]}" };
            const string expectedRequestedUrl = "http://li-be-idx-t01:8181/content/viewer/references";
            _mockSpecialFeatureReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();
            _mockSpecialFeatureReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Callback((string url, SpecialFeatureLookupContent specialFeatureLookupContent) => { actualRequestedUrl = url; }).Returns(Common.TestResourceHelper.GetFileData("SpecialFeatureLawReferenceOnly.json"));
            var expectedNewSpecialFeatures = new[] { SpecialFeatureLinkType.LawDelegated, SpecialFeatureLinkType.LawReference };
            const string expectedFilterQuery = "SearchReferences:SearchNumbers\\:SN10001\\|LAW_RELATION\\|LAW_DELEGATED";

            //Act
            var actualSpecialFeature = _target.GetSpecialFeatures(expectedRequestedUrl, postContent);

            //Assert
            _mockSpecialFeatureReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Once);
            Assert.AreEqual(expectedRequestedUrl, actualRequestedUrl);
            Assert.IsNotNull(actualSpecialFeature);
            Assert.IsTrue(actualSpecialFeature.HasItem());
            Assert.AreEqual(2, actualSpecialFeature.Count);
            var firstDocumentSpecialFeatures = actualSpecialFeature.FirstOrDefault(x => string.Equals(x.Key, "10001", StringComparison.OrdinalIgnoreCase));
            Assert.IsNotNull(firstDocumentSpecialFeatures);
            Assert.IsTrue(firstDocumentSpecialFeatures.Value.HasItem());
            Assert.AreEqual(2, firstDocumentSpecialFeatures.Value.Count);
            CollectionAssert.AreEqual(expectedNewSpecialFeatures, firstDocumentSpecialFeatures.Value.Select(x => x.Name).ToArray());
            Assert.AreEqual(expectedFilterQuery, firstDocumentSpecialFeatures.Value.First().FilterQuery);
        }
        /// <summary>
        /// Scenario: Test "GetSpecialFeature" test the special feature with post long request value.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSpecialFeatureWithPostLongRequestValueTest()
        {
            //Arrange 
            var actualRequestedUrl = string.Empty;
            var postContent = new SpecialFeatureLookupContent { Field = "PARL_DOSSIER|ParlDossierNumber", Value = "{\"7422819\":[\"29934\"],\"7347260\":[\"31579\",\"33086\"],\"7557119\":[\"30656\",\"31579\"],\"7551190\":[\"33427\",\"33429\",\"33436\",\"33437\",\"33438\",\"33439\",\"33440\",\"33441\",\"33442\",\"33445\",\"18106\",\"19637\",\"21501-02\",\"21501-08\",\"21501-20\",\"21501-27\",\"21501-31\",\"22026\",\"22054\",\"22112\",\"22831\",\"23530\",\"23645\",\"24095\",\"24170\",\"24691\",\"25764\",\"25883\",\"26448\",\"26485\",\"26959\",\"27428\",\"27925\",\"28286\",\"28481\",\"28642\",\"28684\",\"29023\",\"29248\",\"29477\",\"29502\",\"29665\",\"29689\",\"29817\",\"29934\",\"29937\",\"30139\",\"30825\",\"30872\",\"30952\",\"31289\",\"31311\",\"31322\",\"31524\",\"31839\",\"31953\",\"32043\",\"32175\",\"32320\",\"32398\",\"32637\",\"32847\",\"32851\",\"33037\",\"33043\",\"33071\",\"33108\",\"33204\",\"33227\",\"33285\",\"33287\",\"33400-IV\",\"33400-IX\",\"33400-V\",\"33400-VI\",\"33400-VII\",\"33400-X\",\"33400-XIII\",\"33400-XV\",\"33403\",\"33410\",\"33414\",\"33435\"],\"6939782\":[\"19637\",\"20361\",\"21501-02\",\"21501-08\",\"21501-20\",\"21501-28\",\"21501-33\",\"22026\",\"22112\",\"22343\",\"22831\",\"23432\",\"23645\",\"23987\",\"24077\",\"24170\",\"24587\",\"25223\",\"25764\",\"26150\",\"26234\",\"26485\",\"26643\",\"26959\",\"27017\",\"27428\",\"27830\",\"27859\",\"27923\",\"27925\",\"27926\",\"28040\",\"28101\",\"28165\",\"28178\",\"28286\",\"28479\",\"28676\",\"28684\",\"28750\",\"28844\",\"28867\",\"28973\",\"29248\",\"29270\",\"29279\",\"29282\",\"29350\",\"29362\",\"29383\",\"29388\",\"29398\",\"29407\",\"29453\",\"29478\",\"29515\",\"29517\",\"29528\",\"29538\",\"29544\",\"29628\",\"29659\",\"29665\",\"29668\",\"29684\",\"29689\",\"29692\",\"29754\",\"29838\",\"29893\",\"29911\",\"29934\",\"29984\",\"30079\",\"30099\",\"30111\",\"30139\",\"30140\",\"30143\",\"30174\",\"30175\",\"30196\",\"30240\",\"30372\",\"30413\",\"30420\",\"30523\",\"30538\",\"30693\",\"30696\",\"30825\",\"30826\",\"30850\",\"30862\",\"30950\",\"30977\",\"31015\",\"31066\",\"31083\",\"31209\",\"31265\",\"31288\",\"31289\",\"31293\",\"31300\",\"31371\",\"31439\",\"31440\",\"31460\",\"31482\",\"31490\",\"31497\",\"31521\",\"31524\",\"31531\",\"31557\",\"31568\",\"31571\",\"31579\",\"31700-VII\",\"31700-XV\",\"31701\",\"31749\",\"31753\",\"31839\",\"31865\",\"31887\",\"31901\",\"31924-D\",\"31924-XIII\",\"31924-XVI\",\"31936\",\"31941\",\"31957\",\"31996\",\"32007\",\"32012\",\"32033\",\"32043\",\"32123-B\",\"32123-C\",\"32123-IV\",\"32123-VI\",\"32123-VII\",\"32123-VIII\",\"32123-X\",\"32123-XIV\",\"32124\",\"32127\",\"32163\",\"32168\",\"32249\",\"32255\",\"32291\",\"32293\",\"32302\",\"32317\",\"32328\",\"32335\",\"32338\",\"32360\",\"32360-A\",\"32360-B\",\"32360-C\",\"32360-D\",\"32360-F\",\"32360-I\",\"32360-IIA\",\"32360-IIB\",\"32360-III\",\"32360-IV\",\"32360-VII\",\"32360-VIII\",\"32360-XI\",\"32360-XII\",\"32360-XIII\",\"32360-XIV\",\"32360-XV\",\"32360-XVI\",\"32360-XVII\",\"32360-XVIII\",\"32388\",\"32405\",\"32414\",\"32418\",\"32432\",\"32472\",\"32500\",\"32500-III\",\"32500-IV\",\"32500-V\",\"32500-VI\",\"32500-VII\",\"32500-VIII\",\"32500-X\",\"32500-XII\",\"32500-XIII\",\"32500-XV\",\"32500-XVI\",\"32501\",\"32561\",\"32582\",\"32588\",\"32598\",\"32605\",\"32619\",\"32623\",\"32637\",\"32660\",\"32667\",\"32670\",\"32678\",\"32694\",\"32699\",\"32706\",\"32708\",\"32710\",\"32710-A\",\"32710-D\",\"32710-E\",\"32710-F\",\"32710-VI\",\"32710-XI\",\"32710-XII\",\"32710-XIV\",\"32710-XV\",\"32710-XVI\",\"32710-XVII\",\"32715\",\"32733\",\"32735\",\"32749\",\"32753\",\"32757\",\"32761\",\"32780-A\",\"32780-XII\",\"32793\",\"32803\",\"32805\",\"32824\",\"32827\",\"32833\",\"32836\",\"32850\",\"32851\",\"33000\",\"33000-B\",\"33000-C\",\"33000-F\",\"33000-I\",\"33000-III\",\"33000-IV\",\"33000-IXB\",\"33000-V\",\"33000-VI\",\"33000-VII\",\"33000-VIII\",\"33000-X\",\"33000-XII\",\"33000-XIII\",\"33000-XVI\",\"33011\",\"33016\",\"33033\",\"33034\",\"33042\",\"33053\",\"33060\",\"33068\",\"33086\",\"33090-A\",\"33090-XII\",\"33106\",\"33119\",\"33120\",\"33129\",\"33154\",\"33187\",\"33199\",\"33225\",\"33226\",\"33231\"],\"7451044\":[\"31579\"],\"7146453\":[\"31579\"],\"32959016\":[\"31579\"],\"31119462\":[\"31579\"],\"6242010\":[\"31579\",\"29515\"],\"23712244\":[\"33962\",\"34348\",\"21221\",\"33118\",\"33529\"],\"4687218\":[\"31579\"],\"6175066\":[\"32177\",\"32252\",\"32468\",\"32559\",\"32599\",\"32625\",\"32628\",\"32629\",\"32630\",\"32631\",\"32632\",\"32633\",\"32649\",\"32650\",\"32656\",\"32661\",\"32662\",\"32663\",\"32671\",\"32675\",\"32682\",\"32683\",\"32684\",\"32685\",\"32686\",\"32687\",\"32688\",\"32689\",\"32690\",\"32691\",\"32692\",\"32704\",\"32714\",\"32719\",\"32724\",\"32737\",\"32738\",\"32748\",\"18106\",\"19637\",\"20043\",\"21501-20\",\"21501-31\",\"21501-32\",\"21501-34\",\"22026\",\"22112\",\"23987\",\"24077\",\"24503\",\"24557\",\"24587\",\"24804\",\"25657\",\"25883\",\"26150\",\"26448\",\"26643\",\"26956\",\"27017\",\"27062\",\"27428\",\"27562\",\"27625\",\"27859\",\"27926\",\"28286\",\"28325\",\"28345\",\"28481\",\"28625\",\"28638\",\"28684\",\"28750\",\"28844\",\"28996\",\"29214\",\"29237\",\"29240\",\"29270\",\"29279\",\"29362\",\"29383\",\"29398\",\"29407\",\"29427\",\"29452\",\"29453\",\"29461\",\"29515\",\"29517\",\"29521\",\"29544\",\"29549\",\"29614\",\"29628\",\"29668\",\"29754\",\"29815\",\"29817\",\"29835\",\"29911\",\"29934\",\"30072\",\"30079\",\"30080\",\"30136\",\"30139\",\"30176\",\"30180\",\"30196\",\"30388\",\"30413\",\"30420\",\"30512\",\"30517\",\"30523\",\"30553\",\"30563\",\"30573\",\"30597\",\"30821\",\"30846\",\"30862\",\"30880\",\"30902\",\"30950\",\"30985\",\"30995\",\"31001\",\"31015\",\"31051\",\"31109\",\"31117\",\"31135\",\"31142\",\"31143\",\"31200-XVII\",\"31224\",\"31265\",\"31279\",\"31289\",\"31293\",\"31311\",\"31322\",\"31332\",\"31448\",\"31490\",\"31521\",\"31568\",\"31579\",\"31700-VI\",\"31700-XVII\",\"31753\",\"31777\",\"31821\",\"31839\",\"31844\",\"31874\",\"31910\",\"31924-XVII\",\"31951\",\"31980\",\"31989\",\"32040\",\"32123-VI\",\"32123-XVII\",\"32144\",\"32168\",\"32169\",\"32175\",\"32201\",\"32216\",\"32247\",\"32250\",\"32253\",\"32317\",\"32335\",\"32358\",\"32372\",\"32382\",\"32399\",\"32417\",\"32420\",\"32432\",\"32437\",\"32452\",\"32483\",\"32500-A\",\"32500-V\",\"32500-VI\",\"32500-VIII\",\"32500-X\",\"32500-XII\",\"32500-XIII\",\"32500-XV\",\"32551\",\"32602\",\"32605\",\"32623\",\"32646\",\"32653\",\"32679\",\"32706\",\"32710\",\"32710-VI\",\"32716\",\"32739\",\"32741\",\"32773\",\"32780-XVI\",\"32794\"],\"8606916\":[\"33572\",\"33573\",\"33575\",\"33579\",\"33580\",\"17050\",\"19637\",\"21501-02\",\"21501-07\",\"21501-20\",\"21501-31\",\"21501-33\",\"22054\",\"24587\",\"26485\",\"26488\",\"26991\",\"27923\",\"28165\",\"28750\",\"29023\",\"29279\",\"29344\",\"29398\",\"29477\",\"29628\",\"29675\",\"29689\",\"29754\",\"29838\",\"29911\",\"29934\",\"29984\",\"30373\",\"30950\",\"31066\",\"31250\",\"31288\",\"31936\",\"32175\",\"32623\",\"32706\",\"32733\",\"32847\",\"33157\",\"33204\",\"33259\",\"33400-VI\",\"33400-X\",\"33400-XII\",\"33405\",\"33538\",\"33551\",\"33578\"],\"4508584\":[\"31579\"],\"25534729\":[\"25325\",\"25883\",\"26419\",\"31579\"],\"4685448\":[\"31579\"],\"4578798\":[\"31950\",\"32194\",\"32438\",\"32500-F\",\"32500-XIV\",\"32609-VII\",\"32609-XVIII\",\"32658\",\"32717\",\"21501-07\",\"21501-30\",\"21501-31\",\"21501-34\",\"24503\",\"26448\",\"28286\",\"29023\",\"29296\",\"29675\",\"30523\",\"31144\",\"31239\",\"31288\",\"31349\",\"31579\",\"32472\",\"32500-VIII\",\"32500-XIII\",\"32645\",\"32709\",\"32716\"],\"8309809\":[\"29934\"],\"34657769\":[\"35261\",\"21221\",\"23450\",\"26956\",\"28089\",\"28325\",\"28483\",\"28973\",\"29362\",\"29383\",\"29684\",\"29893\",\"30373\",\"30818\",\"32660\",\"33118\",\"33348\",\"33872\",\"33962\",\"34287\",\"34436\",\"34682\",\"34864\",\"34896\",\"34985\",\"34986\",\"35133\",\"35218\",\"35256\"]}" };
            const string expectedRequestedUrl = "http://li-be-idx-t01:8181/content/viewer/references";
            _mockSpecialFeatureReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();
            _mockSpecialFeatureReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Callback((string url, SpecialFeatureLookupContent specialFeatureLookupContent) => { actualRequestedUrl = url; }).Returns(Common.TestResourceHelper.GetFileData("SpecialFeatureLawReferenceOnly.json"));
            var expectedNewSpecialFeatures = new[] { SpecialFeatureLinkType.LawDelegated, SpecialFeatureLinkType.LawReference };

            //Act
            var actualSpecialFeature = _target.GetSpecialFeatures(expectedRequestedUrl, postContent);

            //Assert
            _mockSpecialFeatureReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Once);
            Assert.AreEqual(expectedRequestedUrl, actualRequestedUrl);
            Assert.IsNotNull(actualSpecialFeature);
            Assert.IsTrue(actualSpecialFeature.HasItem());
            Assert.AreEqual(2, actualSpecialFeature.Count);
            var firstDocumentSpecialFeatures = actualSpecialFeature.FirstOrDefault(x => string.Equals(x.Key, "10001", StringComparison.OrdinalIgnoreCase));
            Assert.IsNotNull(firstDocumentSpecialFeatures);
            Assert.IsTrue(firstDocumentSpecialFeatures.Value.HasItem());
            Assert.AreEqual(2, firstDocumentSpecialFeatures.Value.Count);
            CollectionAssert.AreEqual(expectedNewSpecialFeatures, firstDocumentSpecialFeatures.Value.Select(x => x.Name).ToArray());
        }

        #endregion
    }
}
