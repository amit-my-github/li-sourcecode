using LI.BusinessLayer.Integrations.Jira;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Integrations.Jira
{
    /// <summary>
    /// Jira issue json provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class JiraIssueJsonProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IJiraIssueJsonProvider _target;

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
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new JiraIssueJsonProvider(SubSiteCode.LegalIntelligence)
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
        /// Scenario: Test GetJson method.
        /// Expectation: Output should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetJsonTest()
        {
            //Arrange
            var jiraIssue = new JiraIssue
            {
                Summary = "Test issue - Please ignore",
                Description = "Test description",
                Project = new JiraProject
                {
                    Key = "SCD"
                },
                IssueType = new JiraIssueType
                {
                    Name = "Story"
                },
                Priority = new JiraPriority
                {
                    Name = "Undefined"
                }
            };
            jiraIssue.CustomFields.AddRange(new List<JiraCustomField>
            {
                new JiraCustomField
                {
                    Name = "customfield_15895",
                    Values = new List<JiraCustomFieldValue>
                    {
                        new JiraCustomFieldValue
                        {
                            Value = "LI"
                        }
                    }
                },
                new JiraCustomField
                {
                    Name = "customfield_14613",
                    Value = new JiraCustomFieldValue
                    {
                        Value = "Helpcentrum"
                    }
                },
                new JiraCustomField
                {
                    Name = "customfield_20613",
                    StringValue = "New"
                }
            });
            jiraIssue.Labels.Add("Test");
            const string expected = "{\"fields\":{\"summary\":\"Test issue - Please ignore\",\"description\":\"Test description\",\"project\":{\"key\":\"SCD\"},\"issuetype\":{\"name\":\"Story\"},\"priority\":{\"name\":\"Undefined\"},\"labels\":[\"Test\"],\"customfield_15895\":[{\"value\":\"LI\"}],\"customfield_14613\":{\"value\":\"Helpcentrum\"},\"customfield_20613\":\"New\"}}";

            //Act
            var actual = _target.GetJson(jiraIssue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetJson method with null.
        /// Expectation: Output should be null.
        /// </summary>
        [TestMethod]
        public void GetJsonWithNullTest()
        {
            //Act
            var actual = _target.GetJson(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion
    }
}