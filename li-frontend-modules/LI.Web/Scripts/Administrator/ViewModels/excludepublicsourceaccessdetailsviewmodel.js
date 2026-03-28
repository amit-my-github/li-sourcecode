var urlPath = window.location.pathname;
var singleSelection = '';
var excludeSelection = '';
var allSelection = '';
var accessRightsProfileForPublicSourceUrl = '';
var noSelectionText = '';
var excludePublicSourceAccesseUrl = '';
var excludePublicSourcePartialAccess = '';
var excludePublicSourceFullAccess = '';
var excludePublicSourceNoAccess = '';
var saveUrl = '';
var successMessage = '';
var invalidMessage = '';
var successResponse = '';
var invalidResponse = '';
var loadAccessRightProfileUrl = '';

function Publisher(publisherId, publisherName, excludePublicSourceAccess) {
  this.PublisherId = publisherId;
  this.PublisherName = publisherName;
  var isExcludedCount = 0;
  var arr = [];
  for (var i = 0, len = excludePublicSourceAccess.length; i < len; i++) {
    arr.push(new ExcludePublicSourceAccesses(excludePublicSourceAccess[i].TitleId, excludePublicSourceAccess[i].TitleName, excludePublicSourceAccess[i].IsExcluded));
    if (excludePublicSourceAccess[i].IsExcluded) {
      isExcludedCount = isExcludedCount + 1;
    }
  }
  this.excludePublicSourceAccesses = ko.observableArray(arr);
  this.AllExcluded = ko.observable(isExcludedCount === excludePublicSourceAccess.length);
  this.Status = ko.observable('');
  if (isExcludedCount === excludePublicSourceAccess.length) {
    this.Status(window.excludePublicSourceNoAccess);
  }
  else if (isExcludedCount > 0) {
    this.Status(window.excludePublicSourcePartialAccess);
  } else {
    this.Status(window.excludePublicSourceFullAccess);
  }
}

function ExcludePublicSourceAccesses(titleId, titleName, isExcluded) {
  this.TitleId = titleId;
  this.TitleName = titleName;
  this.IsExcluded = ko.observable(isExcluded);
}

var excludedPublicSourceAccessListVM = {
  profiles: ko.observableArray([{ Name: window.noSelectionText, Id: 0 }]),
  selectedProfile: ko.observable(0),
  excludedPublicSources: ko.observableArray([]),
  isEnableProfile: ko.observable(false),
  getProfileList: function (name, id) {
    var vm = excludedPublicSourceAccessListVM;
    hideValidationSummary();
    function onSuccess(result) {
      if (result != null) {
        vm.profiles(result);
        if (name != undefined) {
          for (var i = 0, len = result.length; i < len; i++) {
            if (result[i].Name === name) {
              vm.selectedProfile(result[i].Id);
              break;
            }
          }
        } else if (id != undefined) {
          vm.selectedProfile(id);
        }
      }
    }
    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }
    ajaxRequest("get", window.accessRightsProfileForPublicSourceUrl + "?subSiteId=" + $("#SubSiteId").val())
      .done(onSuccess)
      .fail(onFailed);
  },
  getexcludePublicSourceAccess: function () {
    clearActionMessages();
    var vm = excludedPublicSourceAccessListVM;
    hideValidationSummary();
    function onSuccess(result) {
      if (result != null) {
        var tempExcludedPublicSourceAccesses = result.response;
        if (tempExcludedPublicSourceAccesses) {
          var arr = [];
          for (var i = 0, len = tempExcludedPublicSourceAccesses.length; i < len; i++) {
            arr.push(new Publisher(tempExcludedPublicSourceAccesses[i].PublisherId, tempExcludedPublicSourceAccesses[i].PublisherName, tempExcludedPublicSourceAccesses[i].ExcludePublicSourceAccessDetailViewModels));
          }
          var isSaveEnableProfile = false;
          for (var j = 0, lenAccess = tempExcludedPublicSourceAccesses.length; j < lenAccess; j++) {
            for (var k = 0, lenAccessDetail = tempExcludedPublicSourceAccesses[j].ExcludePublicSourceAccessDetailViewModels.length; k < lenAccessDetail; k++) {
              if (tempExcludedPublicSourceAccesses[j].ExcludePublicSourceAccessDetailViewModels[k].IsExcluded) {
                isSaveEnableProfile = true;
                break;
              }
            }
            if (isSaveEnableProfile) {
              break;
            }
          }
          vm.isEnableProfile(isSaveEnableProfile);
          vm.excludedPublicSources(arr);
          for (var l = 0, templen = tempExcludedPublicSourceAccesses.length; l < templen; l++) {
            if (tempExcludedPublicSourceAccesses[l].ExcludePublicSourceAccessDetailViewModels.length == 1) {
              $('#bottom-table-row' + l).hide();
            }
          }
        }
        $(".accordion-block .accordion-title a").click(function (e) {
          e.preventDefault();
          $(this).parent(".accordion-title").toggleClass("active");
          $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
        });
      }
      hideLoader();
    }
    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }
    displayLoader();
    var profileId = null;
    if ($("#profile-id").val() > 0) {
      profileId = $("#profile-id").val();
    }
    ajaxRequest("get", window.excludePublicSourceAccesseUrl + "?subSiteId=" + $("#SubSiteId").val() + "&profileId=" + profileId)
     .done(onSuccess)
     .fail(onFailed);
  },
  save: function () {
    var excludePublicSourceAccessRequest = {
      SubSiteId: $("#SubSiteId").val(),
      PublicationTitleIds: []
    };
    var vm = excludedPublicSourceAccessListVM;
    if (vm.excludedPublicSources() !== null && vm.excludedPublicSources().length > 0) {
      ko.utils.arrayForEach(vm.excludedPublicSources(), function (item) {
        var excludedPublicSourcesObj = item;
        if (excludedPublicSourcesObj.excludePublicSourceAccesses() !== null && excludedPublicSourcesObj.excludePublicSourceAccesses().length > 0) {
          ko.utils.arrayForEach(excludedPublicSourcesObj.excludePublicSourceAccesses(), function (innerItem) {
            var excludePublicSourceAccessObj = innerItem;
            if (excludePublicSourceAccessObj.IsExcluded()) {
              excludePublicSourceAccessRequest.PublicationTitleIds.push(excludePublicSourceAccessObj.TitleId);
            }
          });
        }
      });
      displayLoader();
      $.ajax({
        type: 'POST',
        url: window.saveUrl,
        cache: false,
        data: addRequestVerificationToken({ excludePublicSourceAccessRequest: excludePublicSourceAccessRequest }),
        dataType: 'json',
        success: function (result) {
          hideLoader();
          $("html, body").animate({ scrollTop: 0 }, 1000);
          vm.selectedProfile(0);
          if (result == window.successResponse) {
            showSuccessMessage(window.successMessage);
          }
          else if (result == window.invalidResponse) {
            showErrorMessage(window.invalidMessage);
          }
          else {
            showErrorMessage(result);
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
  },
  loadAccessRightProfile: function () {
    var isAccessCodeChecked = false;
    var accessRightsProfileViewModel = {
      Id: null,
      PublisherId: null,
      SubSiteId: $("#SubSiteId").val(),
      AccessRightProfileDetailViewModel: []
    };
    var vm = excludedPublicSourceAccessListVM;
    if (vm.excludedPublicSources() !== null && vm.excludedPublicSources().length > 0) {
      ko.utils.arrayForEach(vm.excludedPublicSources(), function (item) {
        var excludedPublicSourcesObj = item;
        if (excludedPublicSourcesObj.excludePublicSourceAccesses() !== null && excludedPublicSourcesObj.excludePublicSourceAccesses().length > 0) {
          ko.utils.arrayForEach(excludedPublicSourcesObj.excludePublicSourceAccesses(), function (innerItem) {
            var accessRightsProfileDetailsViewModelData =
            {
              AccessCodePublicationTitleId: 0,
              IsAccessToAllUsers: null,
              IsExcluded: false
            };
            isAccessCodeChecked = true;
            if (innerItem.IsExcluded()) {
              accessRightsProfileDetailsViewModelData.IsAccessToAllUsers = false;
              accessRightsProfileDetailsViewModelData.IsExcluded = false;
              accessRightsProfileDetailsViewModelData.AccessCodePublicationTitleId = innerItem.TitleId;
              accessRightsProfileViewModel.AccessRightProfileDetailViewModel.push(accessRightsProfileDetailsViewModelData);
            }
          });
        }
      });
    }
    if (isAccessCodeChecked) {
      openLightBox("divAddAccessRight", null, window.loadAccessRightProfileUrl, "", JSON.stringify({ accessRightProfileViewModel: accessRightsProfileViewModel }));
    }
  }
};

ko.applyBindings(excludedPublicSourceAccessListVM);

function subSiteInformationChange() {
  excludedPublicSourceAccessListVM.getProfileList();
  excludedPublicSourceAccessListVM.getexcludePublicSourceAccess();
}

function profileChange() {
  excludedPublicSourceAccessListVM.getexcludePublicSourceAccess();
}

function update(excludePublicSourcesAccessItem, action, index, excludePublicSourcesAccessDetailItem, event) {
  var tog = $(event.target).prop('checked');
  if (action.toLowerCase() === 'all') {
    var pub = excludePublicSourcesAccessDetailItem;
    if (pub.excludePublicSourceAccesses().length > 0) {
      ko.utils.arrayForEach(pub.excludePublicSourceAccesses(), function (item) {
        item.IsExcluded(tog);
      });
      if (tog) {
        excludePublicSourcesAccessItem.excludedPublicSources()[index].Status(window.excludePublicSourceNoAccess);
      } else {
        excludePublicSourcesAccessItem.excludedPublicSources()[index].Status(window.excludePublicSourceFullAccess);
      }
    }
  } else {
    var len = excludePublicSourcesAccessItem.excludePublicSourceAccesses().length;
    var totCheck = getCount(excludePublicSourcesAccessItem);
    excludePublicSourcesAccessItem.AllExcluded(totCheck === len);
    excludePublicSourcesAccessDetailItem.IsExcluded(tog);
    if (totCheck === len) {
      excludePublicSourcesAccessItem.Status(window.excludePublicSourceNoAccess);
    }
    else if (totCheck > 0) {
      excludePublicSourcesAccessItem.Status(window.excludePublicSourcePartialAccess);
    } else {
      excludePublicSourcesAccessItem.Status(window.excludePublicSourceFullAccess);
    }
  }
  var isSaveEnableProfile = false;
  var vm = excludedPublicSourceAccessListVM;
  var tempExcludedPublicSourceAccesses = vm.excludedPublicSources();
  for (var j = 0, lenAccess = tempExcludedPublicSourceAccesses.length; j < lenAccess; j++) {
    for (var k = 0, lenAccessDetail = tempExcludedPublicSourceAccesses[j].excludePublicSourceAccesses().length; k < lenAccessDetail; k++) {
      if (tempExcludedPublicSourceAccesses[j].excludePublicSourceAccesses()[k].IsExcluded()) {
        isSaveEnableProfile = true;
        break;
      }
    }
    if (isSaveEnableProfile) {
      break;
    }
  }
  vm.isEnableProfile(isSaveEnableProfile);
  return true;
}

function getCount(excludePublicSourcesAccessItem) {
  var count = 0;
  for (var i = 0, len = excludePublicSourcesAccessItem.excludePublicSourceAccesses().length; i < len; i++) {
    var obj = excludePublicSourcesAccessItem.excludePublicSourceAccesses()[i];
    if (obj.IsExcluded()) {
      count++;
    }
  }
  return count;
}

function onFailedShowMessage(xhr) {
  $("#top-content").show();
  $("#page-content").show();
  hideValidationSummary();
  hideLoader();
  if (!sessionTimeOutErrorHandler(xhr)) {
    displayValidationSummary(getApplicationErrorMessage(xhr));
  }
}