function UpdateBorrow(id, documentId, userId) {
  closeAllLightBox();
  displayLoader();
  var libraryCatalogInformationRequest =
  {
    Id: id,
    Action: $("#checkInCheckOut" + id).attr('name'),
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
      hideLoader();
      if (userId > 0) {
        displayLoader();
        window.location.reload();
      }
      else {
        if (result != null) {
            if (result.IsBorrow && !window.isAllowCheckInforUser) {
                $("#checkInCheckOut" + result.Id).replaceWith(result.UserName);
          } else if (result.IsBorrow) {
              $("#checkInCheckOut" + result.Id).val(window.checkInLabel);
              $("#checkInCheckOut" + result.Id).attr("name", window.checkIn);
          }
          else {
            $("#checkInCheckOut" + result.Id).val(window.checkOutLabel);
            $("#checkInCheckOut" + result.Id).attr("name", window.checkOut);
          }
          if (result.BorrowedOn == null) {
            $("#BorrowedOn" + result.Id).text("Not Available");
            $("#BorrowedOn" + result.Id).css("visibility", "hidden");
          } else {
            $("#BorrowedOn" + result.Id).css("visibility", "visible");
            $("#BorrowedOn" + result.Id).text(moment((result.BorrowedOn)).format("l"));
          }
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
      }
    },
    error: function (xhr, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
      hideLoader();
    }
  });
}

function CheckoutCheckIn(id, documentId) {
  displayLoader();
  if ($("#checkInCheckOut" + id).attr('name') === window.checkOut) {
    $.ajax({
      type: "GET",
      cache: false,
      url: window.checkoutUrl,
      headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
      data: { id: id },
      dataType: "json",
      success: function (result) {
        if (result > 0) {
          var catalogInformation =
          {
            Id: id,
            BorrowedByUserId: result
          };
          openLightBox("divCatalogInfo",
            null,
            window.loadCatalogInformationUrl,
            "",
            JSON.stringify({ catalogInformationViewModel: catalogInformation }));
        } else {
          if ($("#checkInCheckOut" + id).attr('name') === window.checkOut) {
            var userSelectionViewModel =
            {
              Id: id,
              DocumentId: documentId
            };
            openLightBox("divCatalogUserInfo",
              null,
              window.loadCatalogUserSelectionUrl,
              "",
              JSON.stringify({ libraryCatalogUserSelectionViewModel: userSelectionViewModel }));
          }
        }
      },
      error: function (xhr, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
        hideLoader();
      }
    });
  } else {
    UpdateBorrow(id, documentId, 0);
  }
}

function Checkout(id, documentId, companyId) {
  var searchValue = $("#txtUserAutocomplete").val();
  var userId = $("#UserId").val();
  if (searchValue !== "" && userId > 0) {
    $("#catalog-user-selection-message").addClass("catalog-hide-user-message");
    UpdateBorrow(id, documentId, userId);
    closeAllLightBox();
  } else {
    $("#catalog-user-selection-message").removeClass("catalog-hide-user-message");
  }
}

function CheckIn(id) {
 $.ajax({
    type: "POST",
    headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
    cache: false,
    url: window.updateCheckInStatus,
    data: { id: id },
    dataType: "json",
    success: function () {
      location.reload();
    },
    error: function (xhr, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function updateCatalogDetail() {
  closeAllLightBox();
  location.reload();
}

function autocompleteUser() {
  $("#UserId").val("");
  var options;
  jQuery(function () {
    options = {
      serviceUrl: window.autocompleteUserUrl,
      deferRequestBy: 5, minChars: 2,
      isAllowEmptySearch: true,
      autoSelectFirst: true,
      params: { query: $("#txtUserAutocomplete").val() },
      onSelect: function (result) {
        $("#UserId").val(result.data);
      }
    };
    $('#txtUserAutocomplete').autocomplete(options);
  });
  $("#txtUserAutocomplete").blur(function () {
    if ($(this).val() == "" || $(this).val() == null) {
      $("#UserId").val("");
    }
  });
}

function CheckInConfirmation(id, documentId, userId, action) {
  if ($("#checkInCheckOut" + id).attr('name') === window.checkOut) {
    UpdateBorrow(id, documentId, 0);
  } else {
    displayLoader();
    var catalogCheckInformation =
    {
      LibraryCatalogInformationId: id,
      DocumentId: documentId,
      UserId: userId,
      Action: action
    };
    openLightBox("divCatalogCheckInConfirmation", null, window.loadCatalogCheckInConfirmationUrl, "", JSON.stringify({ checkInConfirmationViewModel: catalogCheckInformation }));
  }
}

function CloseCheckInConfirmation() {
  closeAllLightBox();
}