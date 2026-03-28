var cancelSaveUrl = "";
var inputValidationPattern = "";
var mandatoryErrorMessage = "";
var inputValidationForHtmlTag = "";
var urlTitleMaxLength = 0;
var urlMaxLength = 0;
var maximumLengthErrorMessage = 0;
var diversenPublisher = "";
var invalidUrlMessage = "";
var libraryCatalogAuthorAlternativeText = "";
var authorSearchAutoCompleteUrl = "";
var libraryCatalogMinimumCharacterForAutoCompleteMessage = "";
var autoCompleteMinimumLettersBeforeLookup = "";
var invalidSearchTextMessage = "";
var getBookMetadataUrl = "";
var searchDataNotFoundMessage = "";
var getThumbnailUrl = "";

$(document).ready(function () {
  datePickerBinding();
  $("#top-navigation #menu-library-catalog").parent().addClass("active");
  $(".page-navigation #submenu-general").parent().addClass("active bg-primary-active");
  ko.applyBindings(libraryCatalogUploadVM);
  var query = "";
  $("#Authors").select2({
      tags: true, tokenSeparators: ['|'], placeholder: { text: libraryCatalogAuthorAlternativeText },
      minimumInputLength: window.autoCompleteMinimumLettersBeforeLookup,
      language: { inputTooShort: function () { return libraryCatalogMinimumCharacterForAutoCompleteMessage; } },
      ajax: {
          url: window.authorSearchAutoCompleteUrl,
          dataType: 'json',
          data: function (params) {
              query = params.term;
              return {
                  query: params.term
              };
          },
          processResults: function (data) {
              data.push(query);
              return {
                  results: $.map(data, function (author) {
                      return { id: author, text: author };
                  })
              };
          }
      }
  });
  libraryCatalogUploadVM.selectedFileOperation(window.selectedFileDefaultOperation);
  libraryCatalogUploadVM.isFileUploaded(window.isDocumentFileUploaded);
  libraryCatalogUploadVM.selectedCoverImageOperation(window.selectedFileDefaultOperation);
  libraryCatalogUploadVM.isCoverImageUploaded(window.isCoverImageUploaded);
});

var libraryCatalogUploadVM = {
  urlData: ko.observableArray([]),
  isbnNumber: ko.observable(""),
  showOtherPublisher: ko.observable(false),
  selectedFileOperation: ko.observable(""),
  selectedCoverImageOperation: ko.observable(""),
  isFileUploaded: ko.observable(false),
  isCoverImageUploaded: ko.observable(false),
  addUrlData: function () {
    libraryCatalogUploadVM.urlData.push(libraryCatalogUrlObject(null));
    var urlDataCount = libraryCatalogUploadVM.urlData().length;
    if (urlDataCount > 1) {
      $("#LibraryCatalogUrls_" + (urlDataCount - 1)).focus();
      
    }
    setTimeout(function () { addUrlTitleInputElementRules(); }, 1000);
  },
  deleteUrlData: function (data) {
    libraryCatalogUploadVM.urlData.remove(data);
  },
  setUrlData: function (data) {
    if (data.length > 0) {
      $.each(data, function (key, urlData) {
        libraryCatalogUploadVM.urlData.push(libraryCatalogUrlObject(urlData));
      });
    }
  }
};

$("#frmSave").submit(function () {
  $("#actionMessage").hide();
  addUrlTitleInputElementRules();
  if ($("#frmSave").valid()) {
    displayLoader();
  }
});

function libraryCatalogUrlObject(urlInformation) {
  if (typeof urlInformation === "object" && urlInformation != null && ((urlInformation.hasOwnProperty("Title") && urlInformation.Title !== "") || (urlInformation.hasOwnProperty("Url") && urlInformation.Url !== ""))) {
    return { "Url": urlInformation.Url, "Title": urlInformation.Title };
  }
  return { "Url": "", "Title": "" };
}

function datePickerBinding() {
  $("#PublicationDate").each(function () {
    $(this).attr("autocomplete", "off").datepicker({
      changeMonth: true,
      changeYear: true,
      showButtonPanel: true,
      showOtherMonths: true,
      selectOtherMonths: true,
      dateFormat: 'dd-mm-yy',
      yearRange: '1700:2050'
    });
    $(this).attr("readonly", false);
  });
}

function cancelSaveCatalog() {
  window.location.href = cancelSaveUrl;
  return false;
}

function addUrlTitleInputElementRules() {
  $("#frmSave").validate();
  $(".library-catalog-url-title").each(function () {
    $(this).rules("add",
      {
        maxlength: urlTitleMaxLength,
        inputval: inputValidationPattern,
        messages: {
          maxlength: maximumLengthErrorMessage.replace(replaceDisplayName, $(this).attr("placeholder")).replace(replaceCharLimit, urlTitleMaxLength),
          inputval: $(this).attr("placeholder") + " - " + inputValidationForHtmlTag
        }
      });
  });
  $(".library-catalog-url").each(function () {
    var associatedTitleId = $(this).attr("id") + "Title";
    var associatedTitleValue = $("#" + associatedTitleId).val();
    $(this).rules("add",
      {
        required: associatedTitleValue !== "",
        maxlength: urlMaxLength,
        inputval: inputValidationPattern,
        messages: {
          required: mandatoryErrorMessage.replace(replaceDisplayName, $(this).attr("placeholder")),
          maxlength: maximumLengthErrorMessage.replace(replaceDisplayName, $(this).attr("placeholder")).replace(replaceCharLimit, urlMaxLength),
          inputval: $(this).attr("placeholder") + " - " + inputValidationForHtmlTag,
          url: invalidUrlMessage
        }
      });
  });
}

function onPublisherChange() {
  var currentPublisher = $("#Publisher").val();
  if (currentPublisher.toLocaleLowerCase() == diversenPublisher.toLocaleLowerCase()) {
    libraryCatalogUploadVM.showOtherPublisher(true);
  } else {
    $("#OtherPublisher").val("");
    libraryCatalogUploadVM.showOtherPublisher(false);
  }
}

function performIsbnSearch() {
  resetFormData();
  hideValidationSummary();
  var isbn = $("#IsbnSearch").val().trim();
  if (isbn !== "") {
    displayLoader();
    $.ajax({
      type: "POST",
      cache: false,
      url: getBookMetadataUrl,
      data: addRequestVerificationToken({ isbn: isbn }),
      dataType: "json",
      success: function (result) {
        if (result != null)
        {
          if (result.Success && result.Data !== null) {
            setSearchedDataForCatalog(result.Data);
          }
          else if (!result.Success && result.Message !== null && result.Message !== "")
          {
            displayValidationSummary(result.Message);
          }
          else
          {
            displayValidationSummary(searchDataNotFoundMessage);
          }
        } else {
          displayValidationSummary(searchDataNotFoundMessage);
        }
        hideLoader();
      },
      error: function (xhr, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
        hideLoader();
      }
    });
  } else {
    displayValidationSummary(invalidSearchTextMessage);
  }
}

function setSearchedDataForCatalog(bookData) {
  resetFormData(bookData.Summary);
  setFieldValue("Title", bookData.Title, false);
  setMultipleSelectElementWithSelectedValues("Authors", bookData.Authors);
  setFieldValue("SeriesName", bookData.SeriesName, false);
  setFieldValue("PublicationNumber", bookData.PublicationNumber, false);
  setFieldValue("Publisher", bookData.Publisher, null);
  setFieldValue("Edition", bookData.Edition, true);
  setFieldValue("Isbn", bookData.Isbn, true);
  setCoverImageValue(bookData.Isbn);
  var publicationDate = bookData.PublicationDate;
  if (publicationDate != null) {
    $("#PublicationDate").attr("autocomplete", "off").datepicker("setDate", new Date(publicationDate));
    setFieldValue("IssueYear", bookData.IssueYear, true);  
  }
  if (bookData.DocumentTypes.length > 0) {
    setFieldValue("DocumentType", bookData.DocumentTypes[0], null);
  }
  setMultipleSelectElementWithSelectedValues("Topics", bookData.Topics);
  setMultipleSelectElementWithSelectedValues("Keywords", bookData.Keywords);
  setMultipleSelectElementWithSelectedValues("LawAreas", bookData.LawAreas);
}

function resetFormData(summary) {
  var currentSearch = $("#IsbnSearch").val();
  resetMultipleSelect("Authors");
  resetMultipleSelect("Keywords");
  resetMultipleSelect("Topics");
  resetMultipleSelect("LawAreas");
  $("#frmSave").trigger("reset");
  removeImage();
  CKEDITOR.instances.Summary.setData(summary);
  $("#IsbnSearch").val(currentSearch);
}

function resetMultipleSelect(elementId) {
  var element = $("#" + elementId);
  element.val(null).trigger("change");
  element.select2("data", null);
}

function setFieldValue(elementId, value, isStraightAndNumericValue) {
  if (value != null) {
    if (isStraightAndNumericValue != null) {
      if (isStraightAndNumericValue) {
        var num = parseInt(value);
        if (num > 0) {
          $("#" + elementId).val(num);
        }
      }else {
          $("#" + elementId).val(value);
      }
    }
    else {
      var exists = $("#" + elementId + " option[value='" + value + "']").length !== 0;
      if (exists) {
        $("#" + elementId).val(value);
      }
    }
  } else {
    $("#" + elementId).val("");
  }
}

function setMultipleSelectElementWithSelectedValues(elementId, values) {
  if (values.length > 0) {
    var multipleSelectionElement = $("#" + elementId);
    multipleSelectionElement.empty();
    if (elementId === "LawAreas") {
      $.each(window.lawAreaList, function (item, value) {
        var selected = false;
        if (values.indexOf(value) !== -1) {
          selected = true;
        }
        multipleSelectionElement.append(new Option(value, value, false, selected));
      });
    }
    else if (elementId === "Topics") {
      $.each(window.topicList, function (item, value) {
        var selected = false;
        if (values.indexOf(value) !== -1) {
          selected = true;
        }
        multipleSelectionElement.append(new Option(value, value, false, selected));
      });
      var otherTopics = values.filter(function(topic) {
        return window.topicList.indexOf(topic) == -1;
      });
      $.each(otherTopics, function (item, value) {
        multipleSelectionElement.append(new Option(value, value, false, true));
      });
    } else {
      for (var i = 0; i < values.length; i++) {
        multipleSelectionElement.append(new Option(values[i], values[i], true, true));
      }
    }
    multipleSelectionElement.trigger("change");
  }
}

function removeImage() {
    $("#catalogCoverImage").hide();
    $("#removeImage").hide();
    $("#addImage").show();
    $("#IsLibraryBookCoverImage").val(false);
}

function loadBookCoverImage() {
    if (libraryCatalogUploadVM.isbnNumber() != null)
    {
        openLightBox("book-cover-image", null, window.LoadBookCoverImageUrl, "", JSON.stringify({ isbn: libraryCatalogUploadVM.isbnNumber() }));
    }
}

function setCoverImageValue(value) {
    if (value != null) {
        libraryCatalogUploadVM.isbnNumber(value);
        $.ajax({
            url: getThumbnailUrl,
            data: ({ isbn: value , base64:true}),
            success: function (result) {
                $("#addImage").hide();
                $("#catalogCoverImage").show();
                $("#catalogCoverImage").attr("src", result);
                $("#IsLibraryBookCoverImage").val(true);
                $("#removeImage").show();
            },
            error: function () {
                $("#addImage").show();
                $("#catalogCoverImage").hide();
                $("#removeImage").hide();
                $("#IsLibraryBookCoverImage").val(false);
            }
        });
    } else {
        $("#addImage").show();
        $("#catalogCoverImage").hide();
        $("#removeImage").hide();
        $("#IsLibraryBookCoverImage").val(false);
    }
}