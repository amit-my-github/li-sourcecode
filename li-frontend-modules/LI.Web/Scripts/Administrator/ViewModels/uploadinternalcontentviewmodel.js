var authorsAlternativeText = "";
var lawAlternativeText = "";
var authorSearchAutoCompleteUrl = "";
var lawSearchAutoCompleteUrl = "";
var verifyEcliUrl = "";
var autoCompleteMinimumLettersBeforeLookup = "";
var autoCompleteMinimumCharactersMessage = "";
var documentRelationOptions = { None: "", Law: "", Ecli: "" };
var invalidEcliNumber = "";
var addInternalContentUrl = "";
var ecliRegExpression = /^ECLI:.+/;
var htmlTagsWithSpaceRegex = /(<[^>]*>)|(&nbsp;)/gi;
var inputValidationPattern = "";
var lawNameInputMaxLength = 0;
var ecliInputMaxLength = 0;
var institutionMaxLength = 0;
var inputValidationForHtmlTag = "";
var mandatoryErrorMessage = "";
var replaceDisplayName = "";
var replaceCharLimit = "";
var maximumLengthErrorMessage = "";
var selectedModelDocumentRelation = "";
var ecliInputValue = "";
var lawNameInputValue = "";
var lawNamePlaceholder = "";
var documentTypeAlternativeText = "";
var documentTypeAutoCompleteUrl = "";
var documentSubtypeAlternativeText = "";
var documentSubtypeAutoCompleteUrl = "";
var noResultFoundPlaceholder = "";
var removePlaceholder = "";
var searchingPlaceholder = "";
var internalContentDocumentResultPageUrl = "";

$(document).ready(function() {
  datePickerBinding();
  $("#top-navigation #menu-content").parent().addClass("active");
  applyAutoComplete("Authors", authorsAlternativeText, authorSearchAutoCompleteUrl, true);
  applyAutoComplete("LawName", lawAlternativeText, lawSearchAutoCompleteUrl, false);
  applyAutoComplete("DocumentType", documentTypeAlternativeText, documentTypeAutoCompleteUrl, false);
  applyAutoComplete("Topic", documentSubtypeAlternativeText, documentSubtypeAutoCompleteUrl, false);
  ko.applyBindings(internalContentUploadVM);
  setDocumentRelation(selectedModelDocumentRelation, ecliInputValue, lawNameInputValue);
  setSelectEventTrigger("LawName");
  setCkEditorChangeEvent("Summary");
});

var internalContentUploadVM = {
  isEcliFound: ko.observable(false),
  internalContentId: ko.observable(0),
  isFileUploaded: ko.observable(false),
  selectedFileOperation:ko.observable(""),
  ecliText: ko.observable(""),
  selectedDocumentRelation: ko.observable(documentRelationOptions.None),
  displayDocumentRelation: function (requestedRelation) {
    return internalContentUploadVM.selectedDocumentRelation() === requestedRelation;
  }
};

function datePickerBinding() {
  $("#frmUploadInternalContent .date-box").each(function () {
    $(this).attr("autocomplete", "off").datepicker({
      changeMonth: true,
      changeYear: true,
      showButtonPanel: true,
      showOtherMonths: true,
      selectOtherMonths: true,
      dateFormat: "dd-mm-yy",
      yearRange: "1700:2050"
    });
    $(this).attr("readonly", false);
  });
}

function applyAutoComplete(element, alternativeText, autoCompleteUrl, isMultipleSelection) {
  if ($("#" + element).length > 0) {
    var searchText = "";
    $("#" + element).select2({
      tags: true,
      tokenSeparators: ["|"],
      multiple: isMultipleSelection,
      placeholder: { text: alternativeText },
      allowClear: true,
      minimumInputLength: autoCompleteMinimumLettersBeforeLookup,
      language: {
        inputTooShort: function() { return autoCompleteMinimumCharactersMessage; },
        noResults: function() { return noResultFoundPlaceholder },
        removeAllItems: function () { return removePlaceholder },
        searching: function () { return searchingPlaceholder }
      },
      ajax: {
        url: autoCompleteUrl,
        dataType: "json",
        method: "POST",
        data: function(params) {
          searchText = params.term;
          return {
            searchText: params.term
          };
        },
        processResults: function(data) {
          data.push(searchText);
          return {
            results: $.map(data,
              function(item) {
                return { id: item, text: item };
              })
          };
        }
      }
    });
  }
}

function cancelUploadInternalContent() {
  window.location = internalContentDocumentResultPageUrl;
}

$("#SearchNumber").on("input", function () {
  $("#document-relation-ecli-section .ecli-status-block").removeClass("show");
});

function verifyEcli() {
  hideValidationSummary();
  var searchText = internalContentUploadVM.ecliText().trim();
  $("#document-relation-ecli-section .ecli-status-block").removeClass("show");
  if (searchText !== "" && ecliRegExpression.test(searchText)) {
    displayLoader();
    ajaxRequest("POST", verifyEcliUrl, JSON.stringify({ searchText: searchText }))
      .done(function (result) {
        if (typeof result !== "undefined" && result !== null && result.Success) {
          internalContentUploadVM.isEcliFound(true);
        } else {
          internalContentUploadVM.isEcliFound(false);
        }
        $("#document-relation-ecli-section .ecli-status-block").addClass("show");
      })
      .fail(function () {
        hideLoader();
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    displayValidationSummary(invalidEcliNumber);
    backToTop();
  }
}

$("#frmUploadInternalContent").submit(function () {
  $("#actionMessage").hide();
  documentRelationInputElementRules();
  if ($("#frmUploadInternalContent").valid()) {
    displayLoader();
  }
});

function documentRelationInputElementRules() {
  $("#frmUploadInternalContent").validate();
  var documentRelationSelection = internalContentUploadVM.selectedDocumentRelation();
  if (documentRelationSelection === documentRelationOptions.Law) {
    var lawNameInput = $("#LawName");
    $(lawNameInput).rules("add",
      {
        required: true,
        maxlength: lawNameInputMaxLength,
        inputval: inputValidationPattern,
        messages: {
          required: mandatoryErrorMessage.replace(replaceDisplayName, lawNamePlaceholder),
          maxlength: maximumLengthErrorMessage.replace(replaceDisplayName, lawNamePlaceholder).replace(replaceCharLimit, lawNameInputMaxLength),
          inputval: lawNamePlaceholder + " - " + inputValidationForHtmlTag
        }
      });
  }
  else if (documentRelationSelection === documentRelationOptions.Ecli) {
    var searchNumber = $("#SearchNumber"); 
    var searchNumberPlaceholderValue = $(searchNumber).attr("placeholder");
    $(searchNumber).rules("add",
      {
        required: true,
        maxlength: ecliInputMaxLength,
        inputval: inputValidationPattern,
        messages: {
          required: mandatoryErrorMessage.replace(replaceDisplayName, searchNumberPlaceholderValue),
          maxlength: maximumLengthErrorMessage.replace(replaceDisplayName, searchNumberPlaceholderValue).replace(replaceCharLimit, ecliInputMaxLength),
          inputval: searchNumberPlaceholderValue + " - " + inputValidationForHtmlTag
        }
      });
    var institution = $("#Institution");
    var institutionPlaceholderValue = $(institution).attr("placeholder");
    $(institution).rules("add",
      {
        required: true,
        maxlength: institutionMaxLength,
        inputval: inputValidationPattern,
        messages: {
          required: mandatoryErrorMessage.replace(replaceDisplayName, institutionPlaceholderValue),
          maxlength: maximumLengthErrorMessage.replace(replaceDisplayName, institutionPlaceholderValue).replace(replaceCharLimit, institutionMaxLength),
          inputval: institutionPlaceholderValue + " - " + inputValidationForHtmlTag
        }
      });
  }
}

function setSelectEventTrigger(element) {
  $("#" + element).on("select2:select", function () {
    var selectedValue = $(this).val();
    if (selectedValue !== null && selectedValue !== "") {
      $(this).removeClass("input-validation-error");
    }
  });
}

function setCkEditorChangeEvent(elementName) {
  CKEDITOR.instances[elementName].on("change", function () {
    var summary = CKEDITOR.instances[elementName].getData();
    summary = summary.replace(htmlTagsWithSpaceRegex, "");
    if (summary.trim().length > 0) {
      $("#" + elementName).removeClass("input-validation-error").removeAttr("aria-describedby");
    } else {
      $("#" + elementName).addClass("input-validation-error");
    }
  });
}

function documentRelationChanged(documentRelation) {
  internalContentUploadVM.selectedDocumentRelation(documentRelation);
}

function setDocumentRelation(selectedDocumentRelation, ecliValue, lawValue) {
  if (selectedDocumentRelation !== "" && selectedDocumentRelation !== window.documentRelationOptions.None) {
    internalContentUploadVM.selectedDocumentRelation(selectedDocumentRelation);
  }
  if (selectedDocumentRelation === window.documentRelationOptions.Ecli && ecliValue !== "") {
    internalContentUploadVM.ecliText(ecliValue);
  }
  if (selectedDocumentRelation === window.documentRelationOptions.Law && lawValue !== "") {
    var lawNameElement = $("#LawName");
    lawNameElement.empty();
    lawNameElement.append(new Option(lawValue, lawValue, false, true));
    lawNameElement.trigger("change");
  }
}