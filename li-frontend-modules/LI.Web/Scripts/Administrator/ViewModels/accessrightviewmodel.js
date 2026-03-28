var noAccessCode = '';
var allAccessCode = '';
var partialAccessCode = '';
var noAccessCodeText = '';
var allAccessCodeText = '';
var partialAccessCodeText = '';
var publisherContractText = '';
var noAccessCodeAssignmentText = '';
var getAccessCodesByPublisherUrl = '';
var getProfilesByPublisherUrl = '';
var saveAccessRightProfileUrl = '';
var deleteAccessRightProfileUrl = '';
var accessRightTextMaxLength = 0;
var accessRightMaxAllowedTitles = 0;
var saveAccessCodesUrl = '';
var saveUserDeviationAccessCodeUrl = '';
var accessRightProfileDetailsUrl = '';
var generateWoltersKluwerAccessRightsDeviationReportUrl = '';
var accessCodePublishers = '';
var singleSelection = '';
var accessSelection = '';
var excludeSelection = '';
var userSelection = '';
var siteSelection = '';
var allSelection = '';
var invoiceType = [];

$(document).keyup(function (event) {
  if (event.keyCode == 13) {
    var obj = event.target.id.replace('searchText_', 'searchSubmit_');
    $('#' + obj).click();
  }
});


var accessRightVM = {
  selectedPublishers: ko.observableArray([]),
  publisherId: ko.observable(0),
  position: ko.observable(0),
  isUserMode: ko.observable(false),
  publishers: ko.observableArray([]),
  accessCodeItems: ko.observable(''),
  getAccessCodesByPublisher: function (publisherItem, index) {
    var vm = accessRightVM;
    var publisherId = null;
    if (publisherItem.Id !== 0) {
      publisherId = publisherItem.Id;
    }
    vm.selectedPublishers.push(publisherItem.Id);
    if (vm.publishers()[index].AccessCodes().length === 0) {
      var getAccessCodes = true;
      if (publisherItem.AccessCount > window.accessRightMaxAllowedTitles) {
        getAccessCodes = false;
      }
      if (getAccessCodes) {
        displayLoader();
        $.ajax({
          type: 'GET',
          url: window.getAccessCodesByPublisherUrl,
          cache: false,
          data: { id: publisherId, searchText: '' },
          success: function (result) {
            if (result) {
              bindAccessCode(result, vm, index);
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
    }
    if (vm.publishers()[index].AccessRightProfiles().length === 0) {
      $.ajax({
        type: 'GET',
        url: window.getProfilesByPublisherUrl,
        cache: false,
        data: { id: publisherId },
        success: function (result) {
          if (result) {
            vm.publishers()[index].AccessRightProfiles(result);
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }
  },
  getAccessCodesBySearchText: function (publisherItem, index) {
    var vm = accessRightVM;
    var publisherId = null;
    if (publisherItem.Id !== 0) {
      publisherId = publisherItem.Id;
    }
    displayLoader();
    $.ajax({
      type: 'GET',
      url: window.getAccessCodesByPublisherUrl,
      cache: false,
      data: { id: publisherId, searchText: removeUnsafeCharacter(publisherItem.SearchText()) },
      success: function (result) {
        if (result) {
          bindAccessCode(result, vm, index);
        }
      },
      complete: function () {
        hideLoader();
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  syncAccessRights: function (publisherItem, index) {
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.generateWoltersKluwerAccessRightsDeviationReportUrl,
      cache: false,
      data: addRequestVerificationToken({}),
      dataType: 'json',
      success: function(result) {
        if (result.toLowerCase() === 'success') {
          $(".validation-summary-errors").hide();
          accessRightVM.getAccessCodesBySearchText(publisherItem, index);
          $("html, body").animate({ scrollTop: 0 }, 1000);
          showSuccessMessage(window.accessRightsSyncRightsMailSentMessage);
        }
      },
      complete: function() {
        hideLoader();
      },
      error: function(xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  saveAccessRightProfile: function (publisherItem, index) {
    var isAccessCodeChecked = false;
    accessRightVM.position = index;
    var accessRightsProfileViewModel = {
      Id: null,
      PublisherId: publisherItem.Id,
      SiteId: null,
      AccessRightProfileDetailViewModel: []
    };
    ko.utils.arrayForEach(publisherItem.AccessCodes(), function (item) {
      if (item.HasAccess() || item.IsExcluded()) {
        var accessRightsProfileDetailsViewModelData =
         {
           AccessCodePublicationTitleId: 0,
           IsAccessToAllUsers: null,
           IsExcluded: false
         };
        isAccessCodeChecked = true;
        if (item.HasAccessToAll()) {
          accessRightsProfileDetailsViewModelData.IsAccessToAllUsers = true;
          accessRightsProfileDetailsViewModelData.IsExcluded = false;
        } else {
          accessRightsProfileDetailsViewModelData.IsAccessToAllUsers = false;
          accessRightsProfileDetailsViewModelData.IsExcluded = false;
        }
        if (item.IsExcluded()) {
          accessRightsProfileDetailsViewModelData.IsAccessToAllUsers = false;
          accessRightsProfileDetailsViewModelData.IsExcluded = true;
        }
        accessRightsProfileDetailsViewModelData.AccessCodePublicationTitleId = item.Id;
        accessRightsProfileViewModel.AccessRightProfileDetailViewModel.push(accessRightsProfileDetailsViewModelData);
      }
    });
    if (isAccessCodeChecked) {
      openLightBox("divAddAccessRight", null, window.saveAccessRightProfileUrl, "", JSON.stringify({ accessRightProfileViewModel: accessRightsProfileViewModel }));
    }
  },
  deleteAccessRightProfile: function (publisherItem, index) {
    var accessRightsProfileViewModelData = [];
    accessRightVM.publisherId = publisherItem.Id;
    accessRightVM.position = index;
    ko.utils.arrayForEach(publisherItem.AccessRightProfiles(), function (item) {
      if ($("#ap_" + item.Id).is(":checked")) {
        var accessRightsProfileViewModel = {
          Id: item.Id,
          Name: item.Name
        };
        accessRightsProfileViewModelData.push(accessRightsProfileViewModel);
      }
    });
    if (accessRightsProfileViewModelData != "") {
      openLightBox("divDelete", null, window.deleteAccessRightProfileUrl, "", JSON.stringify({ accessRightProfileViewModels: accessRightsProfileViewModelData }));
      }
  },
  saveAccessCodes: function () {
    var saveAccessRightRequestViewModel = {
      UserAccessCodes: [],
      CompanyAccessCodes: [],
      PublisherIds: [],
      Invoices: [],
      AccessCodeIds: [],
      SelectedPublisherIds: [],
      Publishers: [],
    };
    var vm = accessRightVM;
    if (vm.publishers() !== null && vm.publishers().length > 0) {
      ko.utils.arrayForEach(vm.publishers(), function (item) {
        var publisherObj = item;
        if (vm.isUserMode()) {
          if (vm.selectedPublishers().length > 0) {
            saveAccessRightRequestViewModel.PublisherIds = vm.selectedPublishers();
          }
        } else {
          if (publisherObj.AccessStatus() === window.noAccessCode) {
            saveAccessRightRequestViewModel.PublisherIds.push(publisherObj.Id);
          }
        }
        if (vm.selectedPublishers().length > 0) {
          saveAccessRightRequestViewModel.SelectedPublisherIds = vm.selectedPublishers();
        }
        // fill publishers ids
        if (publisherObj.AccessCodes().length > 0) {
          // fill invoice 
          if (vm.isUserMode()) {
            //user mode
            if (publisherObj.Remark() !== '' && publisherObj.Remark() !== null) {
              saveAccessRightRequestViewModel.Invoices.push({ PublisherId: publisherObj.Id, Remarks: publisherObj.Remark() });
            }
          } else {
            // company mode
            if ((publisherObj.Remark() !== '' && publisherObj.Remark() !== null) || publisherObj.InvoicingMethod() !== '-1' || (publisherObj.ContactEmailAddress() !== '' && publisherObj.ContactEmailAddress() !== null)) {
              var remark = '';
              var invoiceType = '';
              var contactEmailAddress = '';

              if (publisherObj.InvoicingMethod() !== '-1') {
                invoiceType = publisherObj.InvoicingMethod();
              }
              if (publisherObj.Remark() !== '' && publisherObj.Remark() !== null) {
                remark = publisherObj.Remark();
              }
              if (publisherObj.ContactEmailAddress() !== '' && publisherObj.ContactEmailAddress() !== null) {
                contactEmailAddress = publisherObj.ContactEmailAddress();
              }
              saveAccessRightRequestViewModel.Invoices.push({ PublisherId: publisherObj.Id, Remarks: remark, InvoiceMethod: invoiceType, CompanyId: 0, ContactEmailAddress: contactEmailAddress });
            }
          }
          if (publisherObj.AccessCodes() !== null && publisherObj.AccessCodes().length > 0) {
            ko.utils.arrayForEach(publisherObj.AccessCodes(), function (accessCodesObj) {
              var accessCodeItem = accessCodesObj;
              saveAccessRightRequestViewModel.AccessCodeIds.push(accessCodeItem.Id);
              var subSiteIds = [];
              if (vm.isUserMode() && accessCodeItem.HasAccess()) {
                if (accessCodeItem.InternalKnowhowAccessCode() === false) {
                  if (accessCodeItem.SubSites !== null && publisherObj.SubSiteCount == 1) {
                    ko.utils.arrayForEach(accessCodeItem.SubSites, function (subSiteItem) {
                      subSiteIds.push(subSiteItem.Id);
                    });
                  } else {
                    ko.utils.arrayForEach(accessCodeItem.SubSites, function (subSiteItem) {
                      if (subSiteItem.IsChecked()) {
                        subSiteIds.push(subSiteItem.Id);
                      }
                    });
                  }
                }
              } else {
                // company level
                if (accessCodeItem.InternalKnowhowAccessCode() === false) {
                  if (accessCodeItem.HasAccess() || accessCodeItem.IsExcluded()) {
                    if (accessCodeItem.SubSites !== null && publisherObj.SubSiteCount == 1) {
                      ko.utils.arrayForEach(accessCodeItem.SubSites, function (subSiteItem) {
                        subSiteIds.push(subSiteItem.Id);
                      });
                    } else {
                      ko.utils.arrayForEach(accessCodeItem.SubSites, function (subSiteItem) {
                        if (subSiteItem.IsChecked()) {
                          subSiteIds.push(subSiteItem.Id);
                        }
                      });
                    }
                  }
                }
              }
              if (subSiteIds.length > 0) {
                ko.utils.arrayForEach(subSiteIds, function (subSiteid) {
                  if (vm.isUserMode()) {
                    saveAccessRightRequestViewModel.UserAccessCodes.push({ Id: accessCodeItem.Id, UserId: 0, IsAccess: true, SubSiteId: subSiteid, PublicationTitleName: accessCodeItem.Title, PublisherName: publisherObj.Name });
                  } else {
                    saveAccessRightRequestViewModel.CompanyAccessCodes.push({ Id: accessCodeItem.Id, CompanyId: 0, HasAccessToAll: accessCodeItem.HasAccessToAll(), IsExcluded: accessCodeItem.IsExcluded(), SubSiteId: subSiteid, PublicationTitleName: accessCodeItem.Title, PublisherName: publisherObj.Name });
                  }
                  
                });
              }
              saveAccessRightRequestViewModel.Publishers.push({ AccessCodeId: accessCodeItem.Id, PublicationTitleName: accessCodeItem.Title, PublisherName: publisherObj.Name });
            });
          }
        }
      });
    }
    var form = $("#frmLightBox");
    $("#errorActionMessageBar").hide();
    $("#successActionMessageBar").hide();
    if (!form.valid()) {
      $(".validation-summary-errors").show();
      return;
    }
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.saveAccessCodesUrl,
      cache: false,
      data: addRequestVerificationToken({ saveRequestViewModel: saveAccessRightRequestViewModel }),
      dataType: 'json',
      success: function (result) {
        if (result.Status.toLowerCase() === 'success') {
          if (result.FrontEndActionMessageViewModel !== null) {
            showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
            $("html, body").animate({ scrollTop: 0 }, 1000);
          }
        } else if (result.Status.toLowerCase() === 'access_code_deviation') {
          if (result.AccessCodes !== null && result.AccessCodes.length > 0) {
            vm.accessCodeItems(concatinateAccessCodes(result.AccessCodes));
          }
          openDialog("user-deviation");
        }
      },
      complete: function () {
        hideLoader();
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  saveDeviationAccessCodes: function () {
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.saveUserDeviationAccessCodeUrl,
      cache: false,
      data: addRequestVerificationToken({}),
      dataType: 'json',
      success: function (result) {
        if (result.toLowerCase() === 'success') {
          accessRightVM.closePopupWindow();
          var url = window.location.href;
          window.location.href = url;
        }
      },
      complete: function () {
        hideLoader();
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  getAccessRightProfileDetails: function (publisherItem) {
    var requestData = [];
    ko.utils.arrayForEach(publisherItem.AccessRightProfiles(), function (item) {
      if ($("#ap_" + item.Id).is(":checked")) {
        requestData.push(item.Id);
      }
    });
    displayLoader();
    $.ajax({
      type: 'GET',
      traditional: true,
      url: window.accessRightProfileDetailsUrl,
      cache: false,
      data: { profileIds: requestData },
      success: function (result) {
        if (result) {
          ko.utils.arrayForEach(result, function (item) {
            var accessCodeObj = ko.utils.arrayFirst(publisherItem.AccessCodes(), function (accessCodeItem) {
              return accessCodeItem.Id === item.AccessCodeId;
            });
            if (accessCodeObj) {
              if ((item.IsAccessToAllUsers && item.IsExcluded === false) || (item.IsAccessToAllUsers === false && item.IsExcluded)) {
                accessCodeObj.HasAccessToAll(item.IsAccessToAllUsers);
                accessCodeObj.IsExcluded(item.IsExcluded);
                accessCodeObj.HasAccess(item.IsAccessToAllUsers);
              }
              else if (item.IsAccessToAllUsers === false && item.IsExcluded === false) {
                accessCodeObj.HasAccessToAll(item.IsAccessToAllUsers);
                accessCodeObj.IsExcluded(item.IsExcluded);
                accessCodeObj.HasAccess(true);
              }
            }
          });
          if (publisherItem.AccessCodes() != null && publisherItem.AccessCodes().length > 0) {
            ko.utils.arrayForEach(publisherItem.AccessCodes(), function (item) {
              if (item.HasAccess()) {
                publisherItem.IsEnableProfile(true);
              }
            });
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
  },
  closePopupWindow: function () {
    $(".popup").hide();
    $("#fade").hide();
  }
};

ko.applyBindings(accessRightVM);

function Publisher(id, name, accessStatus, isContractDefined, invoicingMethod, remark, isActive, accessCount, subSiteCount, isValidForSyncRights, contactEmailAddress, isShowContactEmailAddress) {
  this.Id = id;
  this.Name = name;
  this.AccessStatus = ko.observable(accessStatus);
  this.IsContractDefined = isContractDefined;
  this.InvoicingMethod = ko.observable(invoicingMethod);
  this.Remark = ko.observable(remark);
  this.ContactEmailAddress = ko.observable(contactEmailAddress);
  this.IsShowContactEmailAddress = ko.observable(isShowContactEmailAddress);
  this.IsActive = isActive;
  this.AccessCount = accessCount;
  this.SubSiteCount = subSiteCount;
  this.AccessCodes = ko.observableArray([]);
  this.AccessRightProfiles = ko.observableArray([]);
  this.AllAccess = ko.observable(false);
  this.AllExcluded = ko.observable(false);
  this.AllUserDefault = ko.observable(false);
  this.SearchText = ko.observable('');
  this.IsEnableProfile = ko.observable(false);
  this.IsValidForSyncRights = isValidForSyncRights;
  this.AccessStatus.subscribe(function () {
    getStatus(accessStatus, isContractDefined);
  });
  this.IsDeleteProfile = ko.observable(false);
}

function AccessCode(id, code, hasAccess, hasAccessToAll, isExcluded, contractMessage, subSites, sources, internalKnowhowAccessCode) {
  this.Id = id;
  this.Code = code;
  this.HasAccess = ko.observable(hasAccess);
  this.HasAccessToAll = ko.observable(hasAccessToAll);
  this.IsExcluded = ko.observable(isExcluded);
  this.SubSites = subSites;
  this.Sources = sources;
  this.ContractMessage = contractMessage;
  this.IsSourceActive = ko.observable(true);
  this.Title = ko.observable('');
  this.InactiveTitle = ko.observable('');
  this.Description = ko.observable('');
  this.InternalKnowhowAccessCode = ko.observable(internalKnowhowAccessCode);
}

function SubSite(id, isDefault, hasAccess, isExclude, subSiteCode, isChecked) {
  this.Id = id;
  this.IsDefault = isDefault;
  this.HasAccess = hasAccess;
  this.IsExclude = isExclude;
  this.SubSiteCode = subSiteCode;
  this.IsChecked = ko.observable(isChecked);
}

function loadPublishers() {
  if (window.accessCodePublishers !== '') {
    var vm = accessRightVM;
    var tempPublishers = JSON.parse(window.accessCodePublishers);
    if (tempPublishers) {
      var pub = null; 
      var arr = [];
      for (var i = 0, len = tempPublishers.length; i < len; i++) {
        if (tempPublishers[i].Id === 0) {
          pub = tempPublishers[i];
          pub.Name = window.noAccessCodeAssignmentText;
        } else {
          arr.push(new Publisher(tempPublishers[i].Id, tempPublishers[i].Name, tempPublishers[i].AccessStatus, tempPublishers[i].IsContractDefined, tempPublishers[i].InvoicingMethod, tempPublishers[i].Remark, tempPublishers[i].IsActive, tempPublishers[i].AccessCount, tempPublishers[i].SubSiteCount, tempPublishers[i].IsValidForSyncRights, tempPublishers[i].ContactEmailAddress, tempPublishers[i].IsShowContactEmailAddress));
        }
      }
      if (pub !== null) {
        arr.push(new Publisher(pub.Id, pub.Name, pub.AccessStatus, pub.IsContractDefined, pub.InvoicingMethod, pub.Remark, pub.IsActive, pub.AccessCount, pub.SubSiteCount, pub.IsValidForSyncRights, pub.ContactEmailAddress, pub.IsShowContactEmailAddress));
      }
      vm.publishers(arr);
    }
  }
}

function bindTitle(source) {
  var title = '';
  var inactiveTitle = '';
  var arr = [];
  var isActive = true;
  if (source !== null && source !== undefined) {
    if (source.length == 1) {
      isActive = source[0].IsActive;
      if (isActive) {
        title = getTitle(source[0].Name, source[0].DisplayCode);
      } else {
        inactiveTitle = getTitle(source[0].Name, source[0].DisplayCode);
      } 
    } else {
      var sourceCount = source.length;
      var inactiveCount = 0;
      for (var i = 0; i < sourceCount; i++) {
        var t = getTitle(source[i].Name, source[i].DisplayCode);
        if (source[i].IsActive) {
          if (t !== '') {
            if (title === '') {
              title = t;
            } else {
              title = title + '; ' + t;
            }
          }
        }
        else {
          if (t !== '') {
            if (inactiveTitle === '') {
              inactiveTitle = t;
            } else {
              inactiveTitle = inactiveTitle + '; ' + t;
            }
          }
          inactiveCount++;
        }
      }
      if (inactiveCount == sourceCount) {
        isActive = false;
      }
    }
    arr.push(title);
    arr.push(inactiveTitle);
    arr.push(isActive);
  }
  return arr;
}

function getTitle(name, displayCode) {
  var title = '';
  if (name !== null && displayCode !== null) {
      if (name.toLowerCase() !== displayCode.toLowerCase()) {
      title = displayCode + ' - ' + name;
    } else {
      title = displayCode ;
    }
  } else if (name === null && displayCode !== null) {
    title = displayCode;
  } else if (name !== null && displayCode === null) {
    title = name;
  }
  return title;
}

function getStatus(status, isContractDefined) {
  var temp = ko.isObservable(status) ? status() : status;
  var companyStatus = '';
  if (temp == window.noAccessCode) {
    companyStatus = window.noAccessCodeText;
  } else if (temp == window.allAccessCode) {
    companyStatus = window.allAccessCodeText;
  } else if (temp == window.partialAccessCode) {
    companyStatus = window.partialAccessCodeText;
  }
  if (isContractDefined) {
    return companyStatus + ' (' + window.publisherContractText + ') ';
  }
  return companyStatus;
}

function trimText(value) {
  var textMaxLength = window.accessRightTextMaxLength;
  if (typeof textMaxLength !== 'number') {
    textMaxLength = 100;
  }
  if (value() !== null && value().length > textMaxLength) {
    return value().substring(0, (textMaxLength - 1)) + ' [...] ';
  }
  return value();
}

function siteAccessChecked(accessCodeItem, subSiteItem) {
  var vm = accessRightVM;
  var isAccess = false;
  if ((accessCodeItem.HasAccess && subSiteItem.HasAccess) || (accessCodeItem.IsExcluded && subSiteItem.IsExclude)) {
      isAccess = true;
  } else if (vm.isUserMode() === false && !accessCodeItem.HasAccess) {
    isAccess = subSiteItem.IsDefault;
  }
  return isAccess;
}

function update(publisherItem, action, mode, accessCodeItem, event) {
  var tog = $(event.target).prop('checked');
  var count = 0;
  if (action.toLowerCase() === 'all') {
    var pub = accessCodeItem;
    if (mode.toLowerCase() === 'access') {
      if (pub.AccessCodes().length > 0) {
        ko.utils.arrayForEach(pub.AccessCodes(), function (item) {
          if (item.InternalKnowhowAccessCode() === false) {
            item.HasAccess(tog);
            item.HasAccessToAll(tog);
            if (item.IsExcluded()) {
              item.IsExcluded(false);
            }
          }

        });
      }
      pub.IsEnableProfile(false);
      pub.AllAccess(tog);
      pub.AllUserDefault(tog);
      if (tog) {
        count++;
        pub.AccessStatus(window.allAccessCode);
      } else {
        pub.AccessStatus(window.noAccessCode);
      }
    }
    if (mode.toLowerCase() === 'exclude') {
      if (pub.AccessCodes().length > 0) {
        ko.utils.arrayForEach(pub.AccessCodes(), function (item) {
          if (item.InternalKnowhowAccessCode() === false) {
            if (!item.HasAccess()) {
              item.IsExcluded(tog);
            }
          }
        });
      }
    }
    if (mode.toLowerCase() === 'user') {
      if (pub.AccessCodes().length > 0) {
        ko.utils.arrayForEach(pub.AccessCodes(), function (item) {
          if (item.InternalKnowhowAccessCode() === false) {
            if (item.HasAccess()) {
              item.HasAccessToAll(tog);
            }
          }
        });
      }
    }
    if (count > 0) {
      pub.IsEnableProfile(true);
    }

  } else {
    var len = publisherItem.AccessCodes().length;
    var totCheck = getCount(publisherItem, mode);
    if (mode.toLowerCase() === 'access') {
      publisherItem.AllAccess((totCheck === len));
      if (accessCodeItem.IsExcluded()) {
        accessCodeItem.IsExcluded(false);
      }
      count = totCheck;
      accessCodeItem.HasAccessToAll(tog);
      if (totCheck === len) {
        publisherItem.AccessStatus(window.allAccessCode);
      }
      else if (totCheck > 0) {
        publisherItem.AccessStatus(window.partialAccessCode);
      }
      else {
        publisherItem.AccessStatus(window.noAccessCode);
      }
      publisherItem.IsEnableProfile(false);
    }
    if (mode.toLowerCase() === 'exclude') {
      publisherItem.AllExcluded((totCheck === len));
      accessCodeItem.IsExcluded(tog);
    }
    if (mode.toLowerCase() === 'user') {
      publisherItem.AllUserDefault((totCheck === len));
      accessCodeItem.HasAccessToAll(tog);
      count = totCheck;
    }
    if (count > 0) {
      publisherItem.IsEnableProfile(true);
    }
  }
  return true;
}

function getCount(publisherItem, mode) {
  var count = 0;
  for (var i = 0, len = publisherItem.AccessCodes().length; i < len; i++) {
    var obj = publisherItem.AccessCodes()[i];
    if (mode.toLowerCase() === 'access') {
      if (obj.HasAccess()) {
        count++;
      }
    }
    if (mode.toLowerCase() === 'exclude') {
      if (obj.IsExcluded()) {
        count++;
      }
    }
    if (mode.toLowerCase() === 'user') {
      if (obj.HasAccessToAll()) {
        count++;
      }
    }
  }
  return count;
}

function bindAccessCode(result, vm, index) {
  var arr = [];
  var vmObj = vm.publishers()[index];
  var hasAccessCount = 0; var hasAccessToAllCount = 0; var isExcludedCount = 0;
  var isEnable = false;
  for (var i = 0, len = result.length; i < len; i++) {
    var t = bindTitle(result[i].Sources);
    var subSite = [];
    for (var j = 0, sLen = result[i].SubSites.length; j < sLen; j++) {
      var obj = result[i].SubSites[j];
      subSite.push(new SubSite(obj.SubSiteId, obj.IsDefault, obj.HasAccess, obj.IsExclude, obj.SubSiteCode, siteAccessChecked(result[i], obj)));
    }
    subSite.sort(sort_by('SubSiteCode', false, function (a) { return ko.isObservable(a) ? a().toUpperCase() : a.toUpperCase(); }));
    if (result[i].HasAccess) {
      hasAccessCount = hasAccessCount + 1;
      isEnable = true;
    }
    if (result[i].HasAccessToAll) {
      hasAccessToAllCount = hasAccessToAllCount + 1;
    }
    if (result[i].IsExcluded) {
      isExcludedCount = isExcludedCount + 1;
    }
    arr.push(new AccessCode(result[i].Id, result[i].Code, result[i].HasAccess, result[i].HasAccessToAll, result[i].IsExcluded, result[i].ContractMessage, subSite, result[i].Sources, result[i].InternalKnowhowAccessCode));
    if (arr[i].InternalKnowhowAccessCode() === false) {
      arr[i].Title(t[0]);
      arr[i].InactiveTitle(t[1]);
      if (!t[2]) {
        arr[i].IsSourceActive(false);
      }
    }
    if (arr[i].Sources !== null && arr[i].Sources.length === 1) {
      arr[i].Description(arr[i].Sources[0].Description);
    }
  }
  vmObj.AllAccess((hasAccessCount === arr.length));
  vmObj.AllExcluded((isExcludedCount === arr.length));
  vmObj.AllUserDefault((hasAccessToAllCount === arr.length));
  vmObj.IsEnableProfile(hasAccessCount === arr.length || isEnable);
  if (vmObj.Id === 0) {
    arr.sort(sort_by('Code', false, function (a) { return ko.isObservable(a) ? a().toUpperCase() : a.toUpperCase(); }));
  } else {
    arr.sort(sort_by('Title', false, function (a) { return ko.isObservable(a) ? a().toUpperCase() : a.toUpperCase(); }));
  }
  vmObj.AccessCodes(arr);
}

function deleteAccessRightProfile() {
  var form = $("#formdeleteLightBox");
  var deleteAccessRightProfileUrl = form[0].action;
  var profileIds = [];
  var accessrightViewModel = window.accessRightProfileModel;
  ko.utils.arrayForEach(accessrightViewModel, function (item) {
    profileIds.push(item.Id);
  });
  $.ajax({
    type: 'POST',
    url: deleteAccessRightProfileUrl,
    cache: false,
    data: addRequestVerificationToken({ profileIds: profileIds, publisherId: accessRightVM.publisherId }),
    dataType: 'json',
    success: function (result) {
      if (!result) {
        $("#errorActionMessageBar").show();
        $("#errorActionMessageBar").find("span").text(window.profileAccessRightNotFoundMessage);
        $(".validation-summary-errors").hide();
      } else {
        accessRightVM.closePopupWindow();
        getProfileByPublisher(accessRightVM.publisherId, accessRightVM.position);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function getProfileByPublisher(publisherId, index) {
  $.ajax({
    type: 'GET',
    url: window.getProfilesByPublisherUrl,
    cache: false,
    data: { id: publisherId },
    success: function (result) {
      if (result) {
        accessRightVM.publishers()[index].AccessRightProfiles(result);
        enableDeleteProfile(accessRightVM.publishers()[index]);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function getProfileDetailsByPublisher(publisherId, index) {
  $.ajax({
    type: 'GET',
    url: window.getProfilesByPublisherUrl,
    cache: false,
    data: { id: publisherId },
    success: function (result) {
      if (result) {
        accessRightVM.publishers()[index].AccessRightProfiles(result);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function getAccessCodeByPublisher(publisherId, index) {
  $.ajax({
    type: 'GET',
    url: window.getAccessCodesByPublisherUrl,
    cache: false,
    data: { id: publisherId, searchText: '' },
    success: function (result) {
      if (result) {
        bindAccessCode(result, accessRightVM, index);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function openDialog(lightBoxId, lightBoxWidth) {
  var dlgWidth = 450;
  if (lightBoxWidth != "" && typeof (lightBoxWidth) != "undefined") {
    dlgWidth = lightBoxWidth;
  }
  if (lightBoxWidth > 0) {
    if (!isMobileView()) {
      $("#" + lightBoxId).width(dlgWidth);
    }
  }
  $("#" + lightBoxId).show();
  $("#fade").show();
  // Enable client side validation
  $.validator.unobtrusive.parse($("#" + lightBoxId));
  // Setup the ajax submit logic
  wireUpForm(lightBoxId);
  var wH = $(window).height();
  var lH = $("#" + lightBoxId).height();
  var scrollTop = $(window).scrollTop();
  var lTop;
  lTop = scrollTop;
  $("#" + lightBoxId).css("top", lTop);
  if (wH >= lH) {
    lTop = ($(window).height() / 2 - $("#" + lightBoxId).height() / 2 + scrollTop);
    $("#" + lightBoxId).css("top", lTop);
  }
  else if (wH < scrollTop) {
    lTop = scrollTop;
    $("#" + lightBoxId).css("top", lTop);
  }
  if (!isMobileView()) {
    $("#" + lightBoxId).css("left", ($(window).width() / 2 - $("#" + lightBoxId).width() / 2));
  }
  hideLoader();
}

function concatinateAccessCodes(source) {
  var title = '';
  for (var i = 0, len = source.length; i < len; i++) {
    var t = source[i];
    if (t !== '') {
      if (title === '') {
        title = t;
      } else {
        title = title + ', ' + t;
      }
    }
  }
  return title;
}

function enableDeleteProfile(publisherItem) {
  publisherItem.IsDeleteProfile(false);
  if (publisherItem.AccessRightProfiles() != null && publisherItem.AccessRightProfiles().length > 0) {
    for (var i = 0; i < publisherItem.AccessRightProfiles().length; i++) {
      if ($("#ap_" + publisherItem.AccessRightProfiles()[i].Id).is(":checked")) {
        publisherItem.IsDeleteProfile(true);
        break;
      }
    }
  }
  return true;
}

var sort_by = function (field, reverse, primer) {
  var key = primer ? function (x) { return primer(x[field]); } : function (x) { return x[field]; };
  reverse = !reverse ? 1 : -1;
  return function (a, b) {
    a = key(a);
    b = key(b);
    return reverse * ((a > b) - (b > a));
  };
};

