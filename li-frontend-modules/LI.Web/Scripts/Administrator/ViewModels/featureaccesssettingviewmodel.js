var selectedFeature;
var featureAccessWidgets = {
  Company: window.featureAccessCompanyWidgets,
  User: window.featureAccessUserWidgets,
  Role: window.featureAccessRoleWidgets
};
$(function () {
  ko.applyBindings(featureAccessSettingVM);
});

var featureAccessSettingVM = {
  featureList: ko.observableArray([]),
  featureAccessCompaniesList: ko.observableArray([]),
  featureAccessCompaniesTotalCount: ko.observable(0),
  isFeatureAccessCompaniesListLoaded: ko.observable(false),
  featureAccessUserList: ko.observableArray([]),
  featureAccessUserTotalCount: ko.observable(0),
  isFeatureAccessUserListLoaded: ko.observable(false),
  featureAccessRolesList: ko.observableArray([]),
  featureAccessRolesTotalCount: ko.observable(0),
  isFeatureAccessRolesListLoaded: ko.observable(false),
  getFeaturesList: function (param, callback) {
    displayLoader();
    var vm = featureAccessSettingVM;
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          if (result.response != null && result.response.length > 0) {
            vm.featureList(result.response);
          }
          if (callback != null) {
            callback(param);
          }
        } else {
          vm.featureList([]);
          showTemplateErrorMessage(window.noFeatureFound);
        }
      } else {
        vm.templateList([]);
        showTemplateErrorMessage(window.noFeatureFound);
      }
      hideLoader();
    }
    function onFailed(xhr) {
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    ajaxRequest("post", window.getFeaturesAccessListUrl)
      .done(onSuccess)
      .fail(onFailed);
  },
  editFeatureAccess: function (feature) {
    var featureAccessSettingViewModel = { Id: feature.Id, Code: feature.FeatureCode, Name: feature.FeatureName, Remarks: feature.Remarks, Enabled: feature.IsEnabled, ActivateForAllUsers: feature.ActivateForAllUsers };
    openLightBox("light-box-feature", 0, window.loadEditFeatureAccessUrl, null, JSON.stringify({ featureAccessSettingViewModel: featureAccessSettingViewModel }));
  },
  getStatus: function (isEnabled) {
    return isEnabled == true ? window.featureEnabledYes : window.featureEnabledNo;
  },
  featureToggleExpandCollapse: function (feature) {
    var selectedIndexId = featureAccessSettingVM.featureList.indexOf(feature);
    featureToggleExpandCollapseSection("div-feature_" + selectedIndexId);
    selectedFeature = feature;
  },
  getFeaturesAccessCompanyList: function (param, callback) {
    var self = this;
    displayLoader();
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideLoader();
          if (result.response != null && result.response.length > 0) {
            self.featureAccessCompaniesList(result.response);
          } else {
            self.featureAccessCompaniesList([]);
          }
          var totalCount = 0;
          $.each(result.response, function (i, obj) {
            totalCount = totalCount + (obj.NewResultCount);
          });
          self.featureAccessCompaniesTotalCount(totalCount);
          self.isFeatureAccessCompaniesListLoaded(true);
        } else {
          self.featureAccessCompaniesList([]);
          hideLoader();
          self.featureAccessCompaniesTotalCount(0);
        }
      } else {
        self.featureAccessCompaniesList([]);
      }
      if (callback != null) {
        callback(param);
      }
    }
    function onFailed(xhr) {
      self.featureAccessCompaniesList([]);
      hideLoader();
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    }
    ajaxRequest("post", window.getFeatureAccessCompaniesListUrl, JSON.stringify({ featureId: selectedFeature.Id }))
      .done(onSuccess)
      .fail(onFailed);
  },
  getFeaturesAccessUsersList: function (param, callback) {
    var self = this;
    displayLoader();
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideLoader();
          if (result.response != null && result.response.length > 0) {
            self.featureAccessUserList(result.response);
          } else {
            self.featureAccessUserList([]);
          }
          var totalCount = 0;
          $.each(result.response, function (i, obj) {
            totalCount = totalCount + (obj.NewResultCount);
          });
          self.featureAccessUserTotalCount(totalCount);
          self.isFeatureAccessUserListLoaded(true);
        } else {
          self.featureAccessUserList([]);
          hideLoader();
          self.featureAccessUserTotalCount(0);
        }
      } else {
        self.featureAccessUserList([]);
      }
      if (callback != null) {
        callback(param);
      }
    }
    function onFailed(xhr) {
      self.featureAccessUserList([]);
      hideLoader();
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    }
    ajaxRequest("post", window.getFeatureAccessUsersListUrl, JSON.stringify({ featureId: selectedFeature.Id }))
        .done(onSuccess)
        .fail(onFailed);
  },
  getFeaturesAccessRolesList: function (param, callback) {
    var self = this;
    displayLoader();
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideLoader();
          if (result.response != null && result.response.length > 0) {
            self.featureAccessRolesList(result.response);
          } else {
            self.featureAccessRolesList([]);
          }
          var totalCount = 0;
          $.each(result.response, function (i, obj) {
            totalCount = totalCount + (obj.NewResultCount);
          });
          self.featureAccessRolesTotalCount(totalCount);
          self.isFeatureAccessRolesListLoaded(true);
        } else {
          self.featureAccessRolesList([]);
          hideLoader();
          self.featureAccessRolesTotalCount(0);
        }
      } else {
        self.featureAccessRolesList([]);
      }
      if (callback != null) {
        callback(param);
      }
    }
    function onFailed(xhr) {
      self.featureAccessRolesList([]);
      hideLoader();
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    }
    ajaxRequest("post", window.getFeatureAccessRolesListUrl, JSON.stringify({ featureId: selectedFeature.Id }))
        .done(onSuccess)
        .fail(onFailed);
  },
  deleteFeatureAccessCompany: function (company) {
    var featureAccessDeleteViewModel = { Id: company.Id, Name: company.CompanyName, DeleteType: featureAccessWidgets.Company };
    openLightBox("divDelete", null, window.deleteFeatureAccessUrl, "", JSON.stringify({ featureAccessDeleteViewModel: featureAccessDeleteViewModel }));
  },
  deleteFeatureAccessUser: function (user) {
    var featureAccessDeleteViewModel = { Id: user.Id, Name: user.UserName, DeleteType: featureAccessWidgets.User };
    openLightBox("divDelete", null, window.deleteFeatureAccessUrl, "", JSON.stringify({ featureAccessDeleteViewModel: featureAccessDeleteViewModel }));
  },
  deleteFeatureAccessRole: function (role) {
    var featureAccessDeleteViewModel = { Id: role.Id, Name: role.Role, DeleteType: featureAccessWidgets.Role };
    openLightBox("divDelete", null, window.deleteFeatureAccessUrl, "", JSON.stringify({ featureAccessDeleteViewModel: featureAccessDeleteViewModel }));
  },
  openAddFeatureCompanyAccessLightBox: function () {
    var featureCompanyAccessViewModel = {
      Id: 0,
      FeatureId: selectedFeature.Id,
      CompanyId: 0,
      FeatureName: selectedFeature.FeatureName,
      CompaniesData: []
    };
    displayLoader();
    openLightBox("divAddFeatureAccessCompany", 0, window.AddFeatureCompanyAccessUrl, "", JSON.stringify({ featureCompanyAccessViewModel: featureCompanyAccessViewModel }));
  },
  openAddFeatureRoleAccessLightBox: function () {
    var featureRoleAccessViewModel = {
      Id: 0,
      FeatureId: selectedFeature.Id,
      CompanyId: null,
      FeatureName: selectedFeature.FeatureName,
      CompaniesData: [],
      Roles:[],
      Role : ""
    };
    displayLoader();
    openLightBox("divAddFeatureAccessRole", 0, window.addFeatureRoleAccessUrl, "", JSON.stringify({ featureRoleAccessViewModel: featureRoleAccessViewModel }));
  },
  openAddFeatureUserAccessLightBox: function () {
    var featureUserAccessViewModel = {
      Id: 0,
      FeatureId: selectedFeature.Id,
      CompanyId: 0,
      UserId: 0,
      FeatureName: selectedFeature.FeatureName,
      CompaniesData: [],
      UsersData: []
    };
    displayLoader();
    openLightBox("divAddFeatureAccessUser", 0, window.addFeatureUserAccessUrl, "", JSON.stringify({ featureUserAccessViewModel: featureUserAccessViewModel }));
  }
}
function featureToggleExpandCollapseSection(controlId) {
  collapseAllFeatureContentBlock();
  var isExapanded = $("#" + controlId).hasClass("active-arrow");
  $("div[t-type='block']").slideUp();
  $("a[t-type='main']").removeClass("active-arrow");
  if (!isExapanded) {
    $("div[parentMainId='" + controlId + "']").slideDown();
    $("#" + controlId).addClass("active-arrow");
  }
}
function collapseAllFeatureContentBlock() {
  $(".expand-link").removeClass("active-arrow");
  $(".child-block").slideUp();
}
function featureAccessToggleExpandCollapse(controlId, widgetId) {
  var isExapanded = $("#" + controlId).hasClass("active-arrow");
  if (!isExapanded) {
    loadSelectedFeatureAccess(widgetId, controlId, featureAccessContentToggleExpandCollapseCallback);
  } else {
    featureAccessContentToggleExpandCollapseCallback(controlId);
  }
}
function featureAccessContentToggleExpandCollapseCallback(controlId) {
  $("div[parentId='" + controlId + "']").slideToggle();
  $("#" + controlId).toggleClass("active-arrow");
}
function loadSelectedFeatureAccess(widgetId, param, callback) {
  var vm = featureAccessSettingVM;
  if (widgetId == featureAccessWidgets.Company) {
    vm.getFeaturesAccessCompanyList(param, callback);
  }
  else if (widgetId == featureAccessWidgets.User) {
    vm.getFeaturesAccessUsersList(param, callback);
  }
  else if (widgetId == featureAccessWidgets.Role) {
    vm.getFeaturesAccessRolesList(param, callback);
  }
}
function deleteFeatureAccess() {
  var form = $("#frmLightBox");
  var deleteFeatureAccessUrl = form[0].action;
  var type = $("#DeleteType").val();
  $.ajax({
    type: 'POST',
    cache: false,
    url: deleteFeatureAccessUrl,
    data: addRequestVerificationToken({ id: $("#Id").val(), type: type }),
    dataType: 'json',
    success: function () {
      closeAllLightBox();
      if (type == featureAccessWidgets.Company) {
        featureAccessSettingVM.getFeaturesAccessCompanyList();
      }else if (type == featureAccessWidgets.User) {
        featureAccessSettingVM.getFeaturesAccessUsersList();
      } else if (type == featureAccessWidgets.Role) {
        featureAccessSettingVM.getFeaturesAccessRolesList();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}
function addFeatureCompanyAccess() {
  var form = $("#formLightBoxFeatureCompanyAccess");
  $("#feature-error-message-bar").hide();
  $(".validation-summary-errors").show();
  var addFeatureCompanyAccessUrl = form[0].action;
  $.ajax({
    type: 'POST',
    cache: false,
    url: addFeatureCompanyAccessUrl,
    data: addRequestVerificationToken({
      Id: 0,
      FeatureId: $("#FeatureId").val(),
      CompanyId: $("#CompanyId").val(),
      FeatureName: "",
      CompaniesData: []
    }),
    headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
    dataType: 'json',
    success: function (response) {
      if (response.success) {
        closeAllLightBox();
        featureAccessSettingVM.getFeaturesAccessCompanyList();
        featureAccessSettingVM.getFeaturesAccessUsersList();
      } else if (!response.success) {
        $("#feature-error-message-bar").show();
        $("#feature-error-message-bar").find("span").text(response.response.Message);
        $(".validation-summary-errors").hide();
        return false;
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}
function addFeatureRoleAccess() {
  var form = $("#formLightBoxFeatureRoleAccess");
  $("#feature-error-message-bar").hide();
  $(".validation-summary-errors").show();
  var addFeatureRoleAccessUrl = form[0].action;
  $.ajax({
    type: 'POST',
    cache: false,
    url: addFeatureRoleAccessUrl,
    data: addRequestVerificationToken({
      Id: 0,
      FeatureId: $("#FeatureId").val(),
      CompanyId: $("#CompanyId").val(),
      FeatureName: "",
      CompaniesData: [],
      Role: $("#RoleCode").val()
    }),
    headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
    dataType: 'json',
    success: function (response) {
      if (response.success) {
        closeAllLightBox();
        featureAccessSettingVM.getFeaturesAccessRolesList();
      } else if (!response.success) {
        $("#feature-error-message-bar").show();
        $("#feature-error-message-bar").find("span").text(response.response.Message);
        $(".validation-summary-errors").hide();
        return false;
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });

}
function addFeatureUserAccess() {
  var form = $("#formLightBoxFeatureUserAccess");
  $("#feature-error-message-bar").hide();
  $(".validation-summary-errors").show();
  $("#txtUserAutocomplete").removeClass("input-validation-error");
  var addFeatureUserAccessUrl = form[0].action;
  if ($("#SelectedData").val() == null || $("#SelectedData").val() == "" || $("#SelectedData").val() == undefined) {
    $("#txtUserAutocomplete").addClass("input-validation-error");
    $("#feature-error-message-bar").show();
    $("#feature-error-message-bar").find("span").text(window.userRequiredValidationMessage);
    $(".validation-summary-errors").hide();
    return false;
  }
  $.ajax({
    type: 'POST',
    cache: false,
    url: addFeatureUserAccessUrl,
    data: addRequestVerificationToken({
      Id: 0,
      FeatureId: $("#FeatureId").val(),
      CompanyId: $("#CompanyId").val(),
      FeatureName: "",
      CompaniesData: [],
      Usersdata: [],
      UserId: $("#SelectedData").val()
    }),
    headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
    dataType: 'json',
    success: function (response) {
      if (response.success) {
        closeAllLightBox();
        featureAccessSettingVM.getFeaturesAccessUsersList();
      } else if (response.response) {
        $("#feature-error-message-bar").show();
        $("#feature-error-message-bar").find("span").text(response.response.Message);
        $(".validation-summary-errors").hide();
        return false;
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}
function userSelectionKeyPress(event) {
  if (event.keyCode == 13) {
    event.preventDefault();
  }
}
function autocompleteUser() {
  var options;
  jQuery(function () {
    options = {
      serviceUrl: window.autocompleteUserServiceUrl,
      deferRequestBy: 500, minChars: 2,
      triggerSelectOnValidInput: false,
      isAllowEmptySearch: true,
      autoSelectFirst: true,
      params: { companyId: $("#CompanyId").val(), featureId: $("#FeatureId").val() },
      newsletterValue: true,
      onSelect: function (result) {
        $("#SelectedData").val(result.data);
      }
    };
    $('#txtUserAutocomplete').autocomplete(options);
  });

}