var urlPath = window.location.pathname;
var request = "";
var publisher = "";
var saveLibraryBookCollectionAccessUrl = "";
var libraryBookCollectionAccessUrl = "";
var libraryCollectionAccessLicenseExtendMessage = "";
var libraryBookCollectionAccessViewModel = {
  libraryBookCollectionAccesses: ko.observableArray([]),
  getLibraryBookCollections: function () {
    $.ajax({
      type: "POST",
      url: window.libraryBookCollectionAccessUrl,
      cache: false,
      data: {
        publisher: request.Publisher,
        companyId: request.CompanyId
      },
      headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
      success: function (result) {
        displayLoader();
        if (result.LibraryBookCollectionsAccess.length > 0) {
          var arr = [];
          for (var i = 0, len = result.LibraryBookCollectionsAccess.length; i < len; i++) {
            arr.push(new CollectionAccess(result.LibraryBookCollectionsAccess[i].PublicationTitleId, result.LibraryBookCollectionsAccess[i].IsPublicationTitleActive, result.LibraryBookCollectionsAccess[i].AccessCode, result.LibraryBookCollectionsAccess[i].IsAccess, result.LibraryBookCollectionsAccess[i].Name, result.LibraryBookCollectionsAccess[i].SubSiteAccesses, result.LibraryBookCollectionsAccess[i].License));
          }
          libraryBookCollectionAccessViewModel.libraryBookCollectionAccesses(arr);
        } else if (result.FrontEndActionMessageViewModel != null) {
          libraryBookCollectionAccessViewModel.libraryBookCollectionAccesses([]);
          $("#libraryBookCollectionAccessMessageBar").show();
          $("#libraryBookCollectionAccessMessageBar").find("span").html(result.FrontEndActionMessageViewModel.Message);
        }
        hideLoader();
      },
      error: function (xhr, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  showMessage: function (d,e) {
    if (e.target.checked) {
      $("#libraryBookCollectionAccessMessageBar").show();
      $("#libraryBookCollectionAccessMessageBar").find("span").html(window.libraryCollectionAccessLicenseExtendMessage);
    } else {
      $("#libraryBookCollectionAccessMessageBar").hide();
    }
    return true;
  }
};

function saveLibraryBookCollectionAccess() {
  var regex = /^[0-9\s]*$/;
  var isValid = true;
  displayLoader();
  var saveAccessRightRequestViewModel = {
    Publisher,
    LibraryCollectionsAccess: []
  };
  $("#libraryBookCollectionAccessMessageBar").hide();
  if (libraryBookCollectionAccessViewModel.libraryBookCollectionAccesses() !== null && libraryBookCollectionAccessViewModel.libraryBookCollectionAccesses().length > 0) {
    ko.utils.arrayForEach(libraryBookCollectionAccessViewModel.libraryBookCollectionAccesses(),
      function (item) {
        if (item.IsAccess) {
          if (item.SubSiteAccesses !== null && item.SubSiteAccesses.length > 0) {
            ko.utils.arrayForEach(item.SubSiteAccesses,
              function (subSiteItem) {
                if (item.SubSiteAccesses.length === 1) {
                  saveAccessRightRequestViewModel.LibraryCollectionsAccess.push({
                    PublicationTitleId: item.PublicationTitleId,
                    SiteId: subSiteItem.SubSiteId,
                    License: item.License(),
                    IsExtendLicense: item.IsExtendLicense
                  });
                } else {
                  if (subSiteItem.IsAccess) {
                    saveAccessRightRequestViewModel.LibraryCollectionsAccess.push({
                      PublicationTitleId: item.PublicationTitleId,
                      SiteId: subSiteItem.SubSiteId,
                      License: item.License(),
                      IsExtendLicense: item.IsExtendLicense
                    });
                  }
                }
                

              });
          } 
          if (!(regex.test(item.License()) && parseInt(item.License()) > 0)) {
            isValid = false;
          }
        }
      });
    saveAccessRightRequestViewModel.Publisher = request.Publisher;
  }
  if (!isValid) {
    $("#libraryBookCollectionAccessMessageBar").show();
    $("#libraryBookCollectionAccessMessageBar").find("span").html(window.licenseValueMessage);
    hideLoader();

  } else {
    $.ajax({
      type: 'POST',
      url: window.saveLibraryBookCollectionAccessUrl,
      cache: false,
      data: addRequestVerificationToken({ saveRequestViewModel: saveAccessRightRequestViewModel }),
      dataType: 'json',
      success: function (response) {
        if (response.Status === "SUCCESS") {
          hideLoader();
          closeLightBox("divLibraryBookCollectionAccess");
          location.reload();
        } else {
          if (response.FrontEndActionMessageViewModel !== null) {
            $("#libraryBookCollectionAccessMessageBar").show();
            $("#libraryBookCollectionAccessMessageBar").find("span")
              .html(response.FrontEndActionMessageViewModel.Message);
          }
          hideLoader();
        }
      },
      error: function (xhr, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
        closeLightBox("library-book-collection-access");
        hideLoader();
      }
    });
  }
}

function CollectionAccess(publicationTitleId, isPublicationTitleActive, accessCode, isAccess, name, subSiteAccesses, license) {
  this.Name = name;
  this.PublicationTitleId = publicationTitleId;
  this.IsPublicationTitleActive = isPublicationTitleActive;
  this.IsAccess = isAccess;
  this.AccessCode = accessCode;
  this.License = ko.observable(license);
  this.SubSiteAccesses = subSiteAccesses;
  this.IsExtendLicense = false;
}
