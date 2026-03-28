$(function () {
  ko.applyBindings(userAccessRightsVM, document.getElementById("access-right-main-container"));
});

var userAccessRightsVM = {
  AccessRights: ko.observableArray([]),
  viewAccessRights: function (searchText) {
    var vm = userAccessRightsVM;
    $.ajax({
      type: 'GET',
      url: window.getAccessCodesByUserUrl,
      data: { searchText: removeUnsafeCharacter(searchText) },
      dataType: 'json',
      success: function (result) {
        if (!result) {
          $("#errorActionMessageBar").show();
          $("#errorActionMessageBar").find("span").text(window.accessCodeNotFoundMessage);
          $("#result-data").hide();
          hideLoader();
        }
        else {
          vm.AccessRights(bindData(result));
          $("#errorActionMessageBar").hide();
          $("#result-data").show();
          hideLoader();
        }
      },
      error: function () {
        $("#top-content").show();
        $("#page-content").show();
        hideValidationSummary();
        hideLoader();
        if (!sessionTimeOutErrorHandler(xhr)) {
          displayValidationSummary(getApplicationErrorMessage(xhr));
        }
      }
    });
  }
}

function bindData(result) {
  var arr = [];
  for (var i = 0, len = result.length; i < len; i++) {
    var subSite = [];
    for (var j = 0, sLen = result[i].SubSites.length; j < sLen; j++) {
      var obj = result[i].SubSites[j];
      subSite.push(new SubSite(obj.SubSiteId, obj.HasAccess, obj.SubSiteCode, siteAccessChecked(result[i], obj)));
    }
    arr.push(new AccessRight(result[i].Id,
      result[i].AccessCode,
      result[i].HasAccess,
      result[i].PublicationTitle,
      result[i].Publisher,
      subSite));
  }
  return arr;
}

function AccessRight(id, accessCode, hasAccess, publicationTitle, publisher, subSites) {
  this.Id = id;
  this.AccessCode = accessCode;
  this.HasAccess = ko.observable(hasAccess);
  this.SubSites = subSites;
  this.PublicationTitle = ko.observable(publicationTitle);
  this.Publisher = ko.observable(publisher);
}

function SubSite(id, hasAccess, subSiteCode, isChecked) {
  this.SubSiteId = id;
  this.HasAccess = hasAccess;
  this.SubSiteCode = subSiteCode;
  this.IsChecked = ko.observable(isChecked);
}

function siteAccessChecked(accessCodeItem, subSiteItem) {
  var isAccess = false;
  if (accessCodeItem.HasAccess) {
    if (subSiteItem.HasAccess) {
      isAccess = true;
    }
  }
  return isAccess;
}

function searchTextAccessCodeKeyPress(e) {
  if (e.keyCode == 13) {
    $("#successActionMessageBar").hide();
    search();
    e.preventDefault();
  }
}

function searchCode() {
  $("#successActionMessageBar").hide();
  search();
}

function search() {
  var searchText = $("#code-search").val();
  displayLoader();
  userAccessRightsVM.viewAccessRights(searchText);
}

function saveAccess() {
  displayLoader();
  var viewmodel = {
    UserAccessCodes: []
  };
  var vm = userAccessRightsVM;
  if (vm.AccessRights() !== null && vm.AccessRights().length > 0) {
    ko.utils.arrayForEach(vm.AccessRights(), function (item) {
      var obj = item;
      if (obj.SubSites.length > 0) {
        var subSite = [];
        for (var j = 0, sLen = obj.SubSites.length; j < sLen; j++) {
          var newObj = obj.SubSites[j];
          subSite.push(new SubSite(newObj.SubSiteId, newObj.IsChecked, newObj.SubSiteCode));
        }
        viewmodel.UserAccessCodes.push({ Id: obj.Id, AccessCode: obj.AccessCode, HasAccess: obj.HasAccess, PublicationTitle: obj.PublicationTitle, Publisher: obj.Publisher, SubSites: subSite });
      }
      else {
        viewmodel.UserAccessCodes.push({ Id: obj.Id, AccessCode: obj.AccessCode, HasAccess: obj.HasAccess, PublicationTitle: obj.PublicationTitle, Publisher: obj.Publisher });
      }
    });
  }
  $.ajax({
    type: 'POST',
    url: window.saveAccessCodesUrl,
    data: addRequestVerificationToken({ saveRequestViewModel: viewmodel }),
    dataType: 'json',
    success: function (result) {
      if (result.Status.toLowerCase() === 'success') {
        if (result.FrontEndActionMessageViewModel !== null) {
          showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
          $("html, body").animate({ scrollTop: 0 }, 1000);
          search();
        }
      }
    },
    complete: function () {
      hideLoader();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function openAddNewAccessCode() {
  openLightBox("add-access-code-lightbox",null, window.openAddAccessUrl, "");
}





