var saveIpAddressAccessUrl = "";
var savePublisherAccessUrl = "";
var grantedContentApiPublishers = "";
var grantedContentApiIpAccess = "";
var ipRegex = "";
var duplicateContentApiIpAccessCheckUrl = "";
var ipAddressRequired = "";
var ipExists = "";
var invalidIpAddress = "";
var getPublishersUrl = "";
var getIpAddressUrl = "";

var contentApiAccessRightsVM = {
  customerIp: ko.observable(""),
  publishers: ko.observableArray([]),
  whitelistedIpAddress: ko.observableArray([]),
  showInputValidation: ko.observable(false),
  ipAddressHandler: function (data, event) {
    var isExist = false;
    window.clearActionMessages();
    contentApiAccessRightsVM.showInputValidation(false);
    if (event.currentTarget.id === "delete") {
      if (contentApiAccessRightsVM.whitelistedIpAddress().length > 0) {
        contentApiAccessRightsVM.whitelistedIpAddress.remove(data);
      }
      return true;
    }
    if (event.currentTarget.id === "cancel") {
      data.IpAddress(data.EditValue);
      data.IsVisible(false);
      return true;
    }
    if (event.currentTarget.id === "edit") {
      data.IsEdit(false);
      data.IsVisible(true);
      return true;
    }
    if (event.currentTarget.id === "save") {
      data.ShowInputValidation(false);
      data.IsEdit(true);
      duplicateCheck(data, successfulCallback, unsuccessfulCallback);
    }
    if (event.currentTarget.id === "add-new") {
      if (contentApiAccessRightsVM.customerIp() === "") {
        contentApiAccessRightsVM.showInputValidation(true);
        showErrorMessage(window.ipAddressRequired);
        return false;
      }
      duplicateCheck(new ContentApiIpAccess(contentApiAccessRightsVM.customerIp(), false, false, false),
        successfulCallback,
        unsuccessfulCallback);
    }

    function successfulCallback(ipObject) {
      if (ipObject.IsEdit()) {
        ipObject.ShowInputValidation(false);
        ipObject.IsVisible(false);
        ipObject.EditValue = ipObject.IpAddress();
      } else {
        contentApiAccessRightsVM.whitelistedIpAddress.push(ipObject);
        contentApiAccessRightsVM.customerIp("");
      }
    }

    function unsuccessfulCallback(ipObject) {
      if (ipObject.IsEdit()) {
        ipObject.ShowInputValidation(true);
        ipObject.IsVisible(true);
      } else {
        contentApiAccessRightsVM.showInputValidation(true);
      }
      showErrorMessage(window.ipExists);
    }

    function duplicateCheck(ipObject, successful, unsuccessful) {
      if (contentApiAccessRightsVM.whitelistedIpAddress().length > 0) {
        for (var i = 0; i < contentApiAccessRightsVM.whitelistedIpAddress().length; i++) {
          isExist = contentApiAccessRightsVM.whitelistedIpAddress()[i].EditValue.trim() === ipObject.IpAddress().trim();
        }
      }
      if (isExist) {
        unsuccessful(ipObject);
        return true;
      }
      if (!contentApiAccessRightsVM.validateIpAddress(ipObject.IpAddress().trim())) {
        contentApiAccessRightsVM.showInputValidation(true);
        window.showErrorMessage(window.invalidIpAddress);
        return false;
      }

      $.ajax({
        type: "POST",
        url: window.duplicateContentApiIpAccessCheckUrl,
        cache: false,
        data: addRequestVerificationToken({ ipAddress: ipObject.IpAddress().trim() }),
        dataType: "json",
        success: function (result) {
          if (result.response === true) {
            unsuccessful(ipObject);
          } else {
            successful(ipObject);
          }
        },
        error: function (xhr, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
      return true;
    }

    return true;
  },
  saveIpAccess: function () {
    var isValid = true;
    window.clearActionMessages();
    if (window.grantedContentApiIpAccess === "" && contentApiAccessRightsVM.whitelistedIpAddress().length === 0) {
      window.showErrorMessage(window.ipAddressRequired);
      return false;
    }
    var saveRequest = {
      IpAddress: []
    }
    for (var i = 0; i < contentApiAccessRightsVM.whitelistedIpAddress().length; i++) {
      if (!contentApiAccessRightsVM.validateIpAddress(contentApiAccessRightsVM.whitelistedIpAddress()[i].IpAddress())) {
        isValid = false;
        break;
      }
      saveRequest.IpAddress.push(contentApiAccessRightsVM.whitelistedIpAddress()[i].IpAddress());
    }
    if (!isValid) {
      contentApiAccessRightsVM.showInputValidation(false);
      window.showErrorMessage(window.invalidIpAddress);
      return false;
    }
    displayLoader();
    $.ajax({
      type: "POST",
      url: window.saveIpAddressAccessUrl,
      cache: false,
      data: addRequestVerificationToken({ request: saveRequest }),
      dataType: "json",
      success: function (result) {
        if (result.Status.toLowerCase() === "success") {
          if (result.FrontEndActionMessageViewModel !== null) {
            window.showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
            $("html, body").animate({ scrollTop: 0 }, 1000);
          }
        } else {
          if (result.FrontEndActionMessageViewModel !== null) {
            window.showErrorMessage(result.FrontEndActionMessageViewModel.Message);
            $("html, body").animate({ scrollTop: 0 }, 1000);
          }
        }
      },
      error: function (xhr, errorThrown) {
        window.showAjaxRequestFailMessage(xhr, errorThrown);
      },
      complete: function () {
        window.hideLoader();
        contentApiAccessRightsVM.getIPAddress();
      }
    });
    return true;
  },
  savePublisherAccess: function () {
    var saveRequest = {
      Publishers: []
    }
    for (var i = 0; i < contentApiAccessRightsVM.publishers().length; i++) {
      if (contentApiAccessRightsVM.publishers()[i].HasAccess()) {
        saveRequest.Publishers.push(contentApiAccessRightsVM.publishers()[i].Name);
      }
    }
    window.displayLoader();
    $.ajax({
      type: "POST",
      url: window.savePublisherAccessUrl,
      cache: false,
      data: addRequestVerificationToken({ request: saveRequest }),
      dataType: "json",
      success: function (result) {
        if (result.Status.toLowerCase() === "success") {
          if (result.FrontEndActionMessageViewModel !== null) {
            window.showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
            $("html, body").animate({ scrollTop: 0 }, 1000);
          }
        } else {
          if (result.FrontEndActionMessageViewModel !== null) {
            window.showErrorMessage(result.FrontEndActionMessageViewModel.Message);
            $("html, body").animate({ scrollTop: 0 }, 1000);
          }
        }
      },
      error: function (xhr, errorThrown) {
        window.showAjaxRequestFailMessage(xhr, errorThrown);
      },
      complete: function () {
        window.hideLoader();
        contentApiAccessRightsVM.getPublishers();
      }
    });
  },
  getPublishers: function () {
    window.displayLoader();
    $.ajax({
      type: "GET",
      url: window.getPublishersUrl,
      cache: false,
      success: function (result) {
        if (result != null && result.Publishers.length > 0) {
          window.grantedContentApiPublishers = "";
          window.grantedContentApiPublishers = JSON.stringify(result.Publishers);
        } 
      },
      complete: function () {
        hideLoader();
        contentApiAccessRightsVM.bindData();
      },
      error: function (xhr, errorThrown) {
        window.showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
    return true;
  },
  getIPAddress: function () {
    window.displayLoader();
    $.ajax({
      type: "GET",
      url: window.getIpAddressUrl,
      cache: false,
      success: function (result) {
        if (result != null && result.WhitelistIpAddress.length > 0) {
          window.grantedContentApiIpAccess = "";
          window.grantedContentApiIpAccess = JSON.stringify(result.WhitelistIpAddress);
        } else {
          window.grantedContentApiIpAccess = "";
        }
      },
      complete: function () {
        hideLoader();
        contentApiAccessRightsVM.bindData();
      },
      error: function (xhr, errorThrown) {
        window.showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
    return true;
  },
  bindData: function () {
    var tData = "";
    var tArr = [];
    if (window.grantedContentApiPublishers !== "") {
      tData = ko.utils.parseJson(window.grantedContentApiPublishers);
      if (tData !== "") {
        for (var j = 0; j < tData.length; j++) {
          tArr.push(new Publisher(tData[j].Publisher, tData[j].HasAccess, tData[j].IsAccessExcluded));
        }
        contentApiAccessRightsVM.publishers(tArr);
      }
    }
    if (window.grantedContentApiIpAccess !== "") {
      tData = ko.utils.parseJson(window.grantedContentApiIpAccess);
      if (tData !== "") {
        tArr = [];
        for (var i = 0; i < tData.length; i++) {
          tArr.push(new ContentApiIpAccess(tData[i], false, false, false));
        }
        contentApiAccessRightsVM.whitelistedIpAddress(tArr);
      }
    }

  },
  validateIpAddress: function (ipItem) {
    if (ipItem.trim().indexOf("/") >= 0) {
      var ip = ipItem.trim().split("/");
      for (var j = 0; j < ip.length; j++) {
        var ipAdd = ip[j].match(window.ipRegex);
        if (ipAdd == null) {
          return false;
        }
      }
    } else {
      var ans = ipItem.trim().match(window.ipRegex);
      if (ans == null) {
        return false;
      }
    }
    return true;
  }

};
ko.applyBindings(contentApiAccessRightsVM);

function Publisher(name, hasAccess, isAccessExcluded) {
  this.Name = name;
  this.HasAccess = ko.observable(hasAccess);
  this.IsAccessExcluded = isAccessExcluded;
}

function ContentApiIpAccess(ip, display, show, editMode) {
  this.IpAddress = ko.observable(ip);
  this.IsVisible = ko.observable(display);
  this.ShowInputValidation = ko.observable(show);
  this.IsEdit = ko.observable(editMode);
  this.EditValue = ip;
}











