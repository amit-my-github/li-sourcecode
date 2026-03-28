var cancelSaveUrl = "";

$(document).ready(function () {
  $("#top-navigation #menu-library-catalog").parent().addClass("active");
  $(".page-navigation #submenu-bookshelf").parent().addClass("active bg-primary-active");
});

function cancelSaveCatalog() {
  window.location.href = cancelSaveUrl;
  return false;
}

function validateSaveCatalog() {
  var libraryCatalogs = [];
  var vm = libraryCatalogVM;
  for (var j = 0, len1 = vm.libraryCatalogInformation().length; j < len1; j++) {
    var placeCodeId = "#LibraryCatalogInformation_" + j + "__PlaceCode";
    var materialId = "#LibraryCatalogInformation_" + j + "__Material";
    var locationId = "#LibraryCatalogInformation_" + j + "__Location";
    var bookCodeId = "#LibraryCatalogInformation_" + j + "__BookCode";
    var placeId = "#LibraryCatalogInformation_" + j + "__Place";
    var depotId = "#LibraryCatalogInformation_" + j + "__Depot";
    if ($(depotId).is(":checked")) {
      $(depotId).attr("value", true);
    }
    $(placeCodeId)[0].value = window.removeUnsafeCharacter($(placeCodeId)[0].value);
    $(materialId)[0].value = window.removeUnsafeCharacter($(materialId)[0].value);
    $(locationId)[0].value = window.removeUnsafeCharacter($(locationId)[0].value); 
    $(bookCodeId)[0].value = window.removeUnsafeCharacter($(bookCodeId)[0].value);
    $(placeId)[0].value = window.removeUnsafeCharacter($(placeId)[0].value);

    var libraryCatalogInformation = { BookCode: vm.libraryCatalogInformation()[j].BookCode, CatalogInformationId: vm.libraryCatalogInformation()[j].Id };
    if (libraryCatalogInformation.BookCode != null) {
      libraryCatalogs.push(libraryCatalogInformation);
    }
  }
  var duplicateBookCode = getDuplicateBookCodeFromArray(libraryCatalogs);
  if (duplicateBookCode.length > 0) {
    setMessage(window.bookCodeValidationMessage + duplicateBookCode.join(", "));
    return false;
  } else {
    return bookCodeValidation(libraryCatalogs);
  }
}

function bookCodeValidation(libraryCatalogs) {
  var isValid = true;
  if (libraryCatalogs.length > 0) {
    displayLoader();
    var request = { LibraryCatalogId:window.libraryCatalogId, CompanyId: window.companyId, LibraryBookCodeInformation: libraryCatalogs };
    $.ajax({
      type: "POST",
      cache: false,
      async: false,
      url: window.checkDuplicateBookCodeUrl,
      data: addRequestVerificationToken({ requestData: request }),
      dataType: "json",
      success: function (data) {
        hideLoader();
        if (data!=null && data.DuplicateBookCode != null) {
          setMessage(window.bookCodeValidationMessage + data.DuplicateBookCode.join(", "));
          libraryCatalogs = null;
          isValid = false;
        } else {
          libraryCatalogs = null;
          isValid = true;
        }
      },
      error: function (xhr, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
  return isValid;
}

function setMessage(message) {
  $("#success-msg").hide();
  $("#errorValidationMessageBar").text(message);
  $("#errorValidationMessageBar").show();

}

function getDuplicateBookCodeFromArray(libraryCatalogs) {
  var finalArray = [];
  var results = [];
  for (var j = 0; j < libraryCatalogs.length; j++) {
    if (libraryCatalogs[j].BookCode !== "") {
      finalArray.push(libraryCatalogs[j].BookCode);
    }
  }
  var sortedArr = finalArray.slice().sort();
  for (var i = 0; i < sortedArr.length - 1; i++) {
    if (sortedArr[i + 1].trim() === sortedArr[i].trim()) {
      results.push(sortedArr[i]);
    }
  }
  return results;
}

function autocompleteUser() {
  var autoCompleteUser = $("#txtUserAutocomplete");
  $("#UserId").val("");
  var options;
  jQuery(function () {
    options = {
      serviceUrl: window.autocompleteAdminUserUrl,
      deferRequestBy: 5, minChars: 2,
      isAllowEmptySearch: true,
      autoSelectFirst: true,
      params: { query: autoCompleteUser.val() },
      onSelect: function (result) {
        $("#UserId").val(result.data);
      }
    };
    autoCompleteUser.autocomplete(options);
  });
  $(autoCompleteUser).blur(function () {
    if ($(this).val() == "" || $(this).val() == null) {
      $("#UserId").val("");
    }
  });
}

function Checkout(id, documentId) {
  var searchValue = $("#txtUserAutocomplete").val();
  var userId = $("#UserId").val();
  if (searchValue !== "" && userId > 0) {
    $("#catalog-user-selection-message").addClass("catalog-hide-user-message");
    CheckoutBook(id, documentId, userId);
    closeAllLightBox();
  } else {
    $("#catalog-user-selection-message").removeClass("catalog-hide-user-message");
  }
}

function CheckoutBook(id, documentId, userId) {
  displayLoader();
  var libraryCatalogInformationRequest =
  {
    Id: id,
    Action: window.checkOut,
    DocumentId: documentId,
    UserId: userId
  };
  $.ajax({
    type: "POST",
    cache: false,
    url: window.updateBorrowStatusUrl,
    headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
    data: JSON.stringify({ LibraryCatalogInformationRequest: libraryCatalogInformationRequest }),
    contentType: "application/json; charset=utf-8",
    dataType: "json",
    success: function (result) {
      if (result != null) {
        if (result.Status == window.notAvailableStatus) {
          displayLoader();
          var catalogInformation =
          {
            Id: result.Id,
            BookBorrowedByCurrentUser: result.BookIsTakenCurrentUser
          };
          openLightBox("divCatalogInfo", null, window.loadCatalogInformationUrl, "", JSON.stringify({ catalogInformationViewModel: catalogInformation }));
        }
      }
      hideLoader();
      if (userId > 0) {
        location.reload();
      }
    },
    error: function (xhr, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
      hideLoader();
    }
  });
}

function updateBorrowStatus(id) {
  if (id > 0) {
    $.ajax({
      type: "POST",
      cache: false,
      url: window.updateCheckInStatus,
      data: addRequestVerificationToken({ request: { Id: id } }),
      dataType: "json",
      success: function() {
        location.reload();
      },
      error: function(xhr, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function CloseCheckInConfirmation() {
  closeAllLightBox();
}