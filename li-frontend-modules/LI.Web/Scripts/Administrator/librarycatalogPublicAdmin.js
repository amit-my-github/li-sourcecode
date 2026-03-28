function CheckInConfirmation(id, bookCode) {
  var catalogCheckInformation =
  {
    LibraryCatalogInformationId: id,
    BookCode: bookCode,
    Action: window.catalogPublicCheckInAction
  };
  openLightBox("divCatalogCheckInConfirmation", null, window.loadCatalogCheckInConfirmationUrl, "", JSON.stringify({ checkInConfirmationViewModel: catalogCheckInformation }));
}

function CheckIn(id, bookCode) {
  if (id > 0) {
    $.ajax({
      type: "POST",
      cache: false,
      url: window.updateCheckInStatusUrl,
      data: addRequestVerificationToken({ id: id, bookCode: bookCode }),
      dataType: "json",
      success: function (data) {
        if (data.success) {
          $("#successCheckIn").show();
          $("#checkInMessage").text(window.checkInSuccess);
        } else {
          $("#successCheckIn").show();
          $("#checkInMessage").text(window.alreadyCheckIn);
        }
        closeAllLightBox();
      },
      error: function (xhr, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function CloseCheckInConfirmation() {
  closeAllLightBox();
}