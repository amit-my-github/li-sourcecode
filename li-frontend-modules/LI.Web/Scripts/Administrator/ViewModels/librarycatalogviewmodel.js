$(function () {
  ko.applyBindings(libraryCatalogVM);
});

var libraryCatalogVM = {
  libraryCatalogInformation: ko.observableArray([]),
  materials: ko.observableArray([]),
  add: function () {
    libraryCatalogVM.libraryCatalogInformation.push({ "Id": null, "PlaceCode": null, "BookCode": null, "Material": null, "Location": null, "Place": null, "Depot": false, "BorrowedOn": null, "UserName": null });
  },
  delete: function (data) {
    var selectedIndexId = libraryCatalogVM.libraryCatalogInformation.indexOf(data);
    if (selectedIndexId > -1) {
      libraryCatalogVM.libraryCatalogInformation.splice(selectedIndexId, 1);
    }
  },
  CheckInConfirmation: function (data) {
    displayLoader();
    var catalogCheckInformation =
    {
      LibraryCatalogInformationId: data.Id,
      Action: window.catalogAdminInformation
    };
    openLightBox("divCatalogCheckInConfirmation", null, window.loadCatalogCheckInConfirmationUrl, "", JSON.stringify({ checkInConfirmationViewModel: catalogCheckInformation }));
  },
  checkout: function (data) {
    $.ajax({
      type: "GET",
      cache: false,
      url: window.checkoutIdUrl,
      headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
      data: { id: data.Id },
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
          var userSelectionViewModel =
          {
            Id: data.Id,
            DocumentId: data.DocumentId,
            CompanyId: window.companyId
          };
          openLightBox("divCatalogUserInfo", null, window.loadCatalogUserSelectionUrl, "", JSON.stringify({ libraryCatalogUserSelectionViewModel: userSelectionViewModel }));
        }
      },
      error: function (xhr, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
        hideLoader();
      }
    });
  }
};
