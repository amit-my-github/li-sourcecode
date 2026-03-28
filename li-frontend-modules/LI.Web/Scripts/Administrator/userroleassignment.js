$(document).ready(function () {
  openUserRoleAssignmentPanel();
  checkGroupDisabled();
});

function openUserRoleAssignmentPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

$('#user-role-assignment input[type="checkbox"]').click(function () {
  clearActionMessages();
});

function changeViewModelData(id, checked) {
  for (var index = 0; index < roles.length; index++) {
    if (roles[index].Code == id) {
      roles[index].IsAssigned = checked;
    }
  }
}
for (var index = 0; index < roles.length; index++) {
  if ($.inArray(roles[index].Code, superAdministartors) > -1) {
    roles[index].Group = 1;
  }
  else if ($.inArray(roles[index].Code, companyAdministrators) > -1) {
    roles[index].Group = 2;
  }
  else if (roles[index].Code === window.academicEBookshopAdminRole) {
    roles[index].Group = 3;
  }
  else if (roles[index].Code === window.ssoAdministratorRole) {
    roles[index].Group = 4;
  }
  else {
    roles[index].Group = 0;
  }
}

function saveUserRoleAssignmentDetails() {
  displayLoader();
  var selectedValues = [];
  $('#user-role-assignment input[type=checkbox]:checked').each(function () {
    selectedValues.push($(this).attr('id'));
  });

  $.ajax({
    type: 'POST',
    url: window.saveUserRoleAssignmentDetailsUrl,
    data: addRequestVerificationToken({ selectedRoles: selectedValues }),
    dataType: 'json',
    success: function (result) {
      hideLoader();
      if (result == window.successResponse) {
        showSuccessMessage(window.successMessage);
      }
      else {
        if (result == window.invalidResponse) {
          showErrorMessage(window.invalidMessage);
        }
        else {
          showErrorMessage(result);
        }
      }
    },
    error: function () {
      hideLoader();
      showErrorMessage(window.applicationErrorMessage);
    },
    complete: function () {
      $("html, body").animate({ scrollTop: 0 }, 500);
    }
  });
}