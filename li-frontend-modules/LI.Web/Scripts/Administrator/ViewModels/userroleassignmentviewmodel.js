var checkedGroups = [];
for (var i = 0; i < roles.length; i++) {
  if (roles[i].IsAssigned) {
    if ($.inArray(roles[i].Code, superAdministartors) > -1) {
      checkedGroups.push("1");
    }
    else if ($.inArray(roles[i].Code, companyAdministrators) > -1) {
      checkedGroups.push("2");
    }
    else if (roles[i].Code === window.academicEBookshopAdminRole) {
      checkedGroups.push("3");
    }
    else if (roles[i].Code === window.ssoAdministratorRole) {
      checkedGroups.push("4");
    }
    else {
      checkedGroups.push("0");
    }
  } 
}
var checkGroupsList = [];
var userRoleListVM = {
  checkGroupsList: ko.observableArray(checkedGroups),
  disableSuperAdminGroup: ko.observable(false),
  disableCompanyAdminGroup: ko.observable(false),
  disableAcademicEBookshopAdminGroup: ko.observable(false),
  disableOtherGroup: ko.observable(false),
  disableSsoAdmin: ko.observable(false)
};
ko.applyBindings(userRoleListVM);
userRoleListVM.checkGroupsList.subscribe(function () {
  checkGroupDisabled();
});
function checkGroupDisabled() {
  if (userRoleListVM.checkGroupsList().length == 0) {
    userRoleListVM.disableSuperAdminGroup(false);
    userRoleListVM.disableCompanyAdminGroup(false);
    userRoleListVM.disableAcademicEBookshopAdminGroup(false);
    userRoleListVM.disableOtherGroup(false);
    userRoleListVM.disableSsoAdmin(false);
  }
  else if ($.inArray('3', userRoleListVM.checkGroupsList()) > -1 && userRoleListVM.checkGroupsList().length == 1) {
    userRoleListVM.disableSuperAdminGroup(true);
    userRoleListVM.disableCompanyAdminGroup(true);
    userRoleListVM.disableOtherGroup(true);
    userRoleListVM.disableSsoAdmin(true);
  }
  else if ($.inArray('4', userRoleListVM.checkGroupsList()) > -1 && userRoleListVM.checkGroupsList().length == 1) {
    userRoleListVM.disableSuperAdminGroup(true);
    userRoleListVM.disableCompanyAdminGroup(true);
    userRoleListVM.disableOtherGroup(true);
    userRoleListVM.disableAcademicEBookshopAdminGroup(true);
  }
  else {
    userRoleListVM.disableOtherGroup(false);
    userRoleListVM.disableAcademicEBookshopAdminGroup(true);
    userRoleListVM.disableSsoAdmin(true);
    ($.inArray('2', userRoleListVM.checkGroupsList()) > -1) ? userRoleListVM.disableSuperAdminGroup(true) : userRoleListVM.disableSuperAdminGroup(false);
    ($.inArray('1', userRoleListVM.checkGroupsList()) > -1) ? userRoleListVM.disableCompanyAdminGroup(true) : userRoleListVM.disableCompanyAdminGroup(false);
  }
}
function manipulateCheckboxesState(roleDetails) {
  var group = roleDetails.attributes['data-group'].value;
  var id = roleDetails.id;
  if (roleDetails.checked) {
    checkedGroups.push(group);
  }
  else {
    $.each(checkedGroups, function (idx, item) {
      if (item == group) {
        checkedGroups.splice(idx, 1);
        return false;
      }
    });
  }
  changeViewModelData(id, roleDetails.checked);
  userRoleListVM.checkGroupsList(checkedGroups);
}