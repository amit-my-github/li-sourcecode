var libraryBookUploadUrl = "";
var inputValidationPattern = "";
var mandatoryErrorMessage = "";
var inputValidationForHtmlTag = "";
var authorNameMaxLength = 0;
var maximumLengthErrorMessage = 0;
var replaceDisplayName = "";
var replaceCharLimit = "";

$(function () {
  $("#top-navigation #menu-digibieb").parent().addClass("active");
  $("#menu-digibieb-upload-book").parent().addClass("active bg-primary-active");
  datePickerBinding();
  ko.applyBindings(libraryBookUploadVM);
  $("#TitleTextOfBook").focus();
  $(".library-book-authors-table a.add-author, .library-book-authors-table a.delete-author").focusin(function () { $(this).addClass('add-button-focus');});
  $('.library-book-authors-table a.add-author, .library-book-authors-table a.delete-author').focusout(function() {$(this).removeClass('add-button-focus');
  });
  hideLoader();
});

var libraryBookUploadVM = {
  authors: ko.observableArray([]),
  addAuthor: function () {
    libraryBookUploadVM.authors.push(authorObject(null));
    var authorCount = libraryBookUploadVM.authors().length;
    if (authorCount > 1) {
      $("#Authors_" + (authorCount - 1)).focus();
    }
    setTimeout(function () { addAuthorsInputElementRules(); }, 1000);
  },
  deleteAuthor: function (data) {
    libraryBookUploadVM.authors.remove(data);
  },
  setAuthors: function(data) {
    if (data.length > 0) {
      $.each(data, function (key, author) {
        libraryBookUploadVM.authors.push(authorObject(author));
      });
    }
  }
};

function datePickerBinding() {
  $(".date-field").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: 'dd-mm-yy',
    regional: "nl",
    onClose: function () {
      $(this).blur();
    }
  });
}

function authorObject(value) {
  return { "AuthorName": value }
}

function resetUploadBookForm() {
  window.location = libraryBookUploadUrl;
}

$("#frmLibraryBookUpload").submit(function () {
  $("#actionMessage").hide();
  addAuthorsInputElementRules();
  if ($("#frmLibraryBookUpload").valid()) {
    displayLoader();
  }
});

function addAuthorsInputElementRules() {
  $("#frmLibraryBookUpload").validate();
  $(".library-book-authors-table input[type=text].textbox").each(function () {
    $(this).rules("add",
      {
        required: true,
        maxlength: authorNameMaxLength,
        inputval: inputValidationPattern,
        messages: {
          required: mandatoryErrorMessage.replace(replaceDisplayName, $(this).attr("placeholder")),
          maxlength: maximumLengthErrorMessage.replace(replaceDisplayName, $(this).attr("placeholder")).replace(replaceCharLimit, authorNameMaxLength),
          inputval: $(this).attr("placeholder") + " - " + inputValidationForHtmlTag
        }
      });
  });
}