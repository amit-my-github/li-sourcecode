using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Model.BusinessModel.Digibieb;
using LI.Web.Areas.Administrator.Models.Library;
using LI.Web.Core.General.WebConstants;
using StructureMap;
using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace LI.Web.Core.Library
{
    /// <summary>
    /// Library book content XML generator class
    /// </summary>
    /// <seealso cref="ILibraryBookContentXmlGenerator" />
    public class LibraryBookContentXmlGenerator : ILibraryBookContentXmlGenerator
    {
        #region Member variables

        /// <summary>
        /// The file wrapper
        /// </summary>
        private IFileWrapper _fileWrapper;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the file wrapper.
        /// </summary>
        /// <value>
        /// The file wrapper.
        /// </value>
        public IFileWrapper FileWrapper
        {
            get { return _fileWrapper ?? (_fileWrapper = ObjectFactory.Container.GetInstance<IFileWrapper>()); }
            set { _fileWrapper = value; }
        }

        /// <summary>
        /// Gets the default onix name space.
        /// </summary>
        /// <value>
        /// The default onix name space.
        /// </value>
        private static XNamespace DefaultOnixNameSpace => LibraryBookOnixFieldDefaultValue.OnixDefaultNamespace;

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="publisherFolderPath">The publisher folder path.</param>
        /// <param name="publisherFileName">Name of the publisher file.</param>
        /// <returns>
        /// Generate onix file and return file information.
        /// </returns>
        public LibraryBookFile Generate(LibraryBookUploadRequest request, string publisherFolderPath, string publisherFileName)
        {
            var xmlContent = GenerateXml(request);
            var metaFilePath = $"{publisherFolderPath}\\{publisherFileName}{FileExtension.Xml}";
            FileWrapper.WriteAllText(metaFilePath, xmlContent, Encoding.UTF8);
            return new LibraryBookFile { FilePath = metaFilePath, ContentType = ContentType.Xml };
        }

        /// <summary>
        /// Generates the XML.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns onix xml content string.
        /// </returns>
        private static string GenerateXml(LibraryBookUploadRequest request)
        {
            var libraryBookOnixMessage = GetLibraryBookXmlContent(request);
            return ConvertToXml(libraryBookOnixMessage);
        }

        /// <summary>
        /// Gets the content of the library book xml.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return library book xml content</returns>
        private static XElement GetLibraryBookXmlContent(LibraryBookUploadRequest request)
        {
            var onixXmlSchemaInstance = XNamespace.Get(LibraryBookOnixFieldDefaultValue.OnixXmlSchemaInstance);
            var onixSchemaInstance = new XAttribute(XNamespace.Xmlns + LibraryBookOnixFieldAttribute.XmlSchemaInstanceShortName, onixXmlSchemaInstance.NamespaceName);
            var releaseVersion = new XAttribute(LibraryBookOnixFieldAttribute.Release, LibraryBookOnixFieldDefaultValue.OnixRelease);
            var xsi = XNamespace.Get(LibraryBookOnixFieldDefaultValue.OnixXmlSchemaInstance);
            var schemaLocation = XNamespace.Get(LibraryBookOnixFieldDefaultValue.XmlSchemaLocation);
            var onixSchemaLocation = new XAttribute(xsi + LibraryBookOnixFieldAttribute.XmlSchemaLocationLabel, schemaLocation);
            var onixMessageNode = new XElement(DefaultOnixNameSpace + LibraryBookOnixField.OnixMessage, releaseVersion, onixSchemaInstance, onixSchemaLocation);
            onixMessageNode.Add(GetHeaderElement(request));
            onixMessageNode.Add(GetProductElement(request));
            return onixMessageNode;
        }

        /// <summary>
        /// Gets the header element.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library book header xml element.
        /// </returns>
        private static XElement GetHeaderElement(LibraryBookUploadRequest request)
        {
            var header = GetNode(LibraryBookOnixField.Header);
            var sender = GetNode(LibraryBookOnixField.Sender);
            sender.Add(GetNode(LibraryBookOnixField.SenderName, request.PublisherName));
            header.Add(sender);
            header.Add(GetNode(LibraryBookOnixField.SentDateTime, request.UploadedOnDateTime.ToString(CommonConstants.OnixDateTimeFormat, CultureInfo.InvariantCulture)));
            header.Add(GetNode(LibraryBookOnixField.DefaultPriceType, LibraryBookOnixFieldDefaultValue.DefaultPriceType));
            header.Add(GetNode(LibraryBookOnixField.DefaultCurrencyCode, LibraryBookOnixFieldDefaultValue.DefaultCurrencyCode));
            return header;
        }

        /// <summary>
        /// Gets the product element.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library book product xml element.
        /// </returns>
        private static XElement GetProductElement(LibraryBookUploadRequest request)
        {
            var product = GetBaseProduct(request);
            product.Add(GetDescriptiveDetails(request));
            product.Add(GetCollateralDetail(request));
            product.Add(GetPublishingDetail(request));
            product.Add(GetRelatedMaterial(request));
            product.Add(GetProductSupply(request));
            return product;
        }

        /// <summary>
        /// Gets the base product.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns base product element
        /// </returns>
        private static XElement GetBaseProduct(LibraryBookUploadRequest request)
        {
            var product = GetNode(LibraryBookOnixField.Product);
            product.Add(GetNode(LibraryBookOnixField.RecordReference, request.Uuid));
            product.Add(GetNode(LibraryBookOnixField.NotificationType, LibraryBookOnixFieldDefaultValue.NotificationType));
            if (!string.IsNullOrWhiteSpace(request.Sku))
            {
                var productIdentifierForSku = GetNode(LibraryBookOnixField.ProductIdentifier);
                productIdentifierForSku.Add(GetNode(LibraryBookOnixField.ProductIdType, LibraryBookOnixFieldDefaultValue.ProductIdTypeForSku));
                productIdentifierForSku.Add(GetNode(LibraryBookOnixField.IdValue, request.Sku));
                product.Add(productIdentifierForSku);
            }

            var productIdentifierForIsbn = GetNode(LibraryBookOnixField.ProductIdentifier);
            productIdentifierForIsbn.Add(GetNode(LibraryBookOnixField.ProductIdType, LibraryBookOnixFieldDefaultValue.ProductIdTypeForIsbn));
            productIdentifierForIsbn.Add(GetNode(LibraryBookOnixField.IdValue, request.Isbn));
            product.Add(productIdentifierForIsbn);
            return product;
        }

        /// <summary>
        /// Gets the descriptive details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Descriptive details.
        /// </returns>
        private static XElement GetDescriptiveDetails(LibraryBookUploadRequest request)
        {
            var descriptiveDetail = GetNode(LibraryBookOnixField.DescriptiveDetail);
            descriptiveDetail.Add(GetNode(LibraryBookOnixField.ProductComposition, LibraryBookOnixFieldDefaultValue.ProductComposition));
            descriptiveDetail.Add(GetNode(LibraryBookOnixField.ProductForm, LibraryBookOnixFieldDefaultValue.ProductForm));

            if (!string.IsNullOrWhiteSpace(request.SeriesNumber) || !string.IsNullOrWhiteSpace(request.TitleTextOfSeries))
            {
                var collection = GetNode(LibraryBookOnixField.Collection);
                collection.Add(GetNode(LibraryBookOnixField.CollectionType, LibraryBookOnixFieldDefaultValue.CollectionType));
                var titleDetails = GetNode(LibraryBookOnixField.TitleDetail);
                titleDetails.Add(GetNode(LibraryBookOnixField.TitleType, LibraryBookOnixFieldDefaultValue.TitleType));
                var titleElement = GetNode(LibraryBookOnixField.TitleElement);
                titleElement.Add(GetNode(LibraryBookOnixField.TitleElementLevel, LibraryBookOnixFieldDefaultValue.TitleElementLevelForSeries));
                if (!string.IsNullOrWhiteSpace(request.SeriesNumber))
                {
                    titleElement.Add(GetNode(LibraryBookOnixField.PartNumber, request.SeriesNumber));
                }
                if (!string.IsNullOrWhiteSpace(request.TitleTextOfSeries))
                {
                    titleElement.Add(GetNode(LibraryBookOnixField.TitleText, request.TitleTextOfSeries));
                }
                titleDetails.Add(titleElement);
                collection.Add(titleDetails);
                descriptiveDetail.Add(collection);
            }

            var bookTitleDetail = GetNode(LibraryBookOnixField.TitleDetail);
            bookTitleDetail.Add(GetNode(LibraryBookOnixField.TitleType, LibraryBookOnixFieldDefaultValue.TitleType));
            var bookTitleElement = GetNode(LibraryBookOnixField.TitleElement);
            bookTitleElement.Add(GetNode(LibraryBookOnixField.TitleElementLevel, LibraryBookOnixFieldDefaultValue.TitleElementLevelForBook));
            bookTitleElement.Add(GetNode(LibraryBookOnixField.TitleText, request.TitleTextOfBook));
            if (!string.IsNullOrWhiteSpace(request.SubtitleTextOfBook))
            {
                bookTitleElement.Add(GetNode(LibraryBookOnixField.Subtitle, request.SubtitleTextOfBook));
            }
            bookTitleDetail.Add(bookTitleElement);
            descriptiveDetail.Add(bookTitleDetail);

            if (request.Authors.HasItem())
            {
                var libraryBookAuthorsSequence = 1;
                foreach (var author in request.Authors)
                {
                    var contributor = GetNode(LibraryBookOnixField.Contributor);
                    contributor.Add(GetNode(LibraryBookOnixField.SequenceNumber, libraryBookAuthorsSequence.ToString(CultureInfo.InvariantCulture)));
                    contributor.Add(GetNode(LibraryBookOnixField.ContributorRole, LibraryBookOnixFieldDefaultValue.ContributorRole));
                    contributor.Add(GetNode(LibraryBookOnixField.PersonName, author));
                    descriptiveDetail.Add(contributor);
                    libraryBookAuthorsSequence++;
                }
            }

            if (!string.IsNullOrWhiteSpace(request.EditionNumber))
            {
                descriptiveDetail.Add(GetNode(LibraryBookOnixField.EditionNumber, request.EditionNumber));
            }

            if (request.Pages.HasValue && request.Pages.Value > 0)
            {
                var extent = GetNode(LibraryBookOnixField.Extent);
                extent.Add(GetNode(LibraryBookOnixField.ExtentType, LibraryBookOnixFieldDefaultValue.ExtentType));
                extent.Add(GetNode(LibraryBookOnixField.ExtentValue, request.Pages.Value.ToString(CultureInfo.InvariantCulture)));
                extent.Add(GetNode(LibraryBookOnixField.ExtentUnit, LibraryBookOnixFieldDefaultValue.ExtentUnit));
                descriptiveDetail.Add(extent);
            }

            var subjectBlockOfLawArea = GetNode(LibraryBookOnixField.Subject);
            subjectBlockOfLawArea.Add(GetNode(LibraryBookOnixField.SubjectSchemeIdentifier, LibraryBookOnixFieldDefaultValue.SubjectSchemeIdentifierOfLawArea));
            subjectBlockOfLawArea.Add(GetNode(LibraryBookOnixField.SubjectCode, request.LawArea));
            subjectBlockOfLawArea.Add(GetNode(LibraryBookOnixField.SubjectHeadingText, request.LawArea));
            descriptiveDetail.Add(subjectBlockOfLawArea);

            if (!string.IsNullOrWhiteSpace(request.CollectionName))
            {
                var subjectBlockOfCollection = GetNode(LibraryBookOnixField.Subject);
                subjectBlockOfCollection.Add(GetNode(LibraryBookOnixField.SubjectSchemeIdentifier, LibraryBookOnixFieldDefaultValue.SubjectSchemeIdentifierOfCollection));
                subjectBlockOfCollection.Add(GetNode(LibraryBookOnixField.SubjectSchemaName, LibraryBookOnixFieldDefaultValue.CollectionSubjectSchemaName));
                subjectBlockOfCollection.Add(GetNode(LibraryBookOnixField.SubjectHeadingText, request.CollectionName));
                descriptiveDetail.Add(subjectBlockOfCollection);
            }
            return descriptiveDetail;
        }

        /// <summary>
        /// Gets the collateral detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns collateral detail element.
        /// </returns>
        private static XElement GetCollateralDetail(LibraryBookUploadRequest request)
        {
            var collateralDetail = GetNode(LibraryBookOnixField.CollateralDetail);
            var textContent = GetNode(LibraryBookOnixField.TextContent);
            textContent.Add(GetNode(LibraryBookOnixField.TextType, LibraryBookOnixFieldDefaultValue.TextType));
            textContent.Add(GetNode(LibraryBookOnixField.ContentAudience, LibraryBookOnixFieldDefaultValue.ContentAudience));
            var bookSummary = GetNode(LibraryBookOnixField.BookSummary, request.Summary);
            bookSummary.SetAttributeValue(LibraryBookOnixFieldAttribute.BookTextFormat, LibraryBookOnixFieldDefaultValue.SummaryTextFormat);
            textContent.Add(bookSummary);
            collateralDetail.Add(textContent);
            return collateralDetail;
        }

        /// <summary>
        /// Gets the publishing detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns publishing detail element.
        /// </returns>
        private static XElement GetPublishingDetail(LibraryBookUploadRequest request)
        {
            var publishingDetails = GetNode(LibraryBookOnixField.PublishingDetail);
            var publisher = GetNode(LibraryBookOnixField.Publisher);
            publisher.Add(GetNode(LibraryBookOnixField.PublishingRole, LibraryBookOnixFieldDefaultValue.PublishingRole));
            publisher.Add(GetNode(LibraryBookOnixField.PublisherName, request.PublisherName));
            publishingDetails.Add(publisher);
            publishingDetails.Add(GetNode(LibraryBookOnixField.CityOfPublication, request.CityOfPublication));
            publishingDetails.Add(GetNode(LibraryBookOnixField.PublishingStatus, request.PublishingStatus));

            var publishingDate = GetNode(LibraryBookOnixField.PublishingDate);
            publishingDate.Add(GetNode(LibraryBookOnixField.PublishingDateRole, LibraryBookOnixFieldDefaultValue.PublishingDateRole));
            var publishedOn = GetNode(LibraryBookOnixField.Date, request.PublicationDate.ToString(CommonConstants.OnixDateFormat, CultureInfo.InvariantCulture));
            publishedOn.SetAttributeValue(LibraryBookOnixFieldAttribute.PublicationDateFormat, LibraryBookOnixFieldDefaultValue.PublishedDateFormat);
            publishingDate.Add(publishedOn);
            publishingDetails.Add(publishingDate);

            var issueYear = GetNode(LibraryBookOnixField.PublishingDate);
            issueYear.Add(GetNode(LibraryBookOnixField.PublishingDateRole, LibraryBookOnixFieldDefaultValue.PublishingDateRole));
            var issuedOn = GetNode(LibraryBookOnixField.Date, request.IssueYear);
            issuedOn.SetAttributeValue(LibraryBookOnixFieldAttribute.PublicationDateFormat, LibraryBookOnixFieldDefaultValue.PublishedYearFormat);
            issueYear.Add(issuedOn);
            publishingDetails.Add(issueYear);

            return publishingDetails;
        }

        /// <summary>
        /// Gets the related material.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns related material element
        /// </returns>
        private static XElement GetRelatedMaterial(LibraryBookUploadRequest request)
        {
            var relatedMaterial = GetNode(LibraryBookOnixField.RelatedMaterial);
            var relatedProduct = GetNode(LibraryBookOnixField.RelatedProduct);
            relatedProduct.Add(GetNode(LibraryBookOnixField.ProductRelationCode, LibraryBookOnixFieldDefaultValue.ProductRelationCode));
            var productIdentifier = GetNode(LibraryBookOnixField.ProductIdentifier);
            productIdentifier.Add(GetNode(LibraryBookOnixField.ProductIdType, LibraryBookOnixFieldDefaultValue.ProductIdTypeForIsbn));
            productIdentifier.Add(GetNode(LibraryBookOnixField.IdValue, request.Isbn));
            relatedProduct.Add(productIdentifier);
            relatedMaterial.Add(relatedProduct);
            return relatedMaterial;
        }

        /// <summary>
        /// Gets the product supply.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns product supply element
        /// </returns>
        private static XElement GetProductSupply(LibraryBookUploadRequest request)
        {
            var productSupply = GetNode(LibraryBookOnixField.ProductSupply);
            var supplyDetail = GetNode(LibraryBookOnixField.SupplyDetail);
            var supplier = GetNode(LibraryBookOnixField.Supplier);
            supplier.Add(GetNode(LibraryBookOnixField.SupplierRole, LibraryBookOnixFieldDefaultValue.SupplierRole));
            supplier.Add(GetNode(LibraryBookOnixField.SupplierName, request.PublisherName));
            supplyDetail.Add(supplier);
            supplyDetail.Add(GetNode(LibraryBookOnixField.ProductAvailability, LibraryBookOnixFieldDefaultValue.ProductAvailability));
            var price = GetNode(LibraryBookOnixField.Price);
            price.Add(GetNode(LibraryBookOnixField.PriceType, LibraryBookOnixFieldDefaultValue.PriceType));
            if (request.Price.HasValue && request.Price.Value > 0)
            {
                price.Add(GetNode(LibraryBookOnixField.PriceAmount, request.Price.Value.ToString(CultureInfo.InvariantCulture)));
            }
            else
            {
                price.Add(GetNode(LibraryBookOnixField.UnpricedItemType, LibraryBookOnixFieldDefaultValue.UnpricedItemType));
            }
            price.Add(GetNode(LibraryBookOnixField.CurrencyCode, LibraryBookOnixFieldDefaultValue.DefaultCurrencyCode));
            supplyDetail.Add(price);
            productSupply.Add(supplyDetail);
            return productSupply;
        }

        /// <summary>
        /// Creates the node.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>
        /// Returns xml element with base structure.
        /// </returns>
        private static XElement GetNode(string node)
        {
            return new XElement(DefaultOnixNameSpace + node);
        }

        /// <summary>
        /// Creates the node.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns xml element with base structure.
        /// </returns>
        private static XElement GetNode(string node, string value)
        {
            return new XElement(DefaultOnixNameSpace + node, new XCData(value));
        }

        /// <summary>
        /// Converts to XML.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        private static string ConvertToXml(XElement node)
        {
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + node.ToString(SaveOptions.DisableFormatting);
        }

        #endregion
    }
}