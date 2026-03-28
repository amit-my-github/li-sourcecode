$(document).ready(function () {
  $(".user-left-mob-display a").removeClass("active");
  openUserListPanel();
  userListHideShow(false);
  $(".user-left-mob-display a").click(function () {
    $(".user-left-mob-display a").toggleClass("active");
    //$(".data-content").toggle();
    $(".data-content").toggleClass("active");
    $(".black-fly").show();
  });

  $("a.mobile-close-btn").click(function () {
    //$(".data-content").toggle();
    $(".data-content").removeClass("active");
    $(".black-fly").hide();
  });
});

function openUserListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function userListHideShow(show) {
  if (show) {
    $("#user-list-details").show();
  } else {
    $("#user-list-details").hide();
  }
}

function selectFilter(filterName) {
  $('#user-list-sorting').val(filterName);
  userListVM.selectedOption(filterName);
  $("#show-all-users").show();
}

function checkSourceGroup(srcGroup) {
  var status = getChkStatus(srcGroup);
  var sourceGroupId = $(srcGroup).attr("id");
  var subGroup;
  if (status == "0") {
    if (sourceGroupId == "chk-all" || sourceGroupId == "chk-all-actions") {
      $('input[type="checkbox"]').not("#" + sourceGroupId).prop("checked", false);
    } else {
      $('input[type="checkbox"][group-type="' + $(srcGroup).attr("group-type") + '"]').prop("checked", false);
    }
    if ($('a[expandable=true]')) {
      subGroup = $('a[name=' + sourceGroupId + ']');
      triStateRemoveClass(subGroup);
      subGroup.addClass("checked0");
    }
  } else {
    if (sourceGroupId == "chk-all" || sourceGroupId == "chk-all-actions") {
      $('input[type="checkbox"]').not("[disabled]").not("#" + sourceGroupId).prop("checked", true);
    } else {
      $('input[type="checkbox"][group-type="' + $(srcGroup).attr("group-type") + '"]').not("[disabled]").prop("checked", true);
    }
    if ($('a[expandable="true"]')) {
      subGroup = $('a[name=' + sourceGroupId + ']');
      triStateRemoveClass(subGroup);
      subGroup.addClass("checked1");
    }
    $('#mso-area').show();
  }
  var selectedUserIds = [];
  var userDetailsViewModels = userListVM.selectedUsers() != null ? userListVM.selectedUsers() : [];
  var selectedDeactivatedUsers = userListVM.deactivatedUsers() != null ? userListVM.deactivatedUsers() : [];
  var selectedBlockedUsers = userListVM.blockedUsers() != null ? userListVM.blockedUsers() : [];
  var selectedCreatePasswordAllowedUsers = userListVM.createPasswordAllowedUsers() != null ? userListVM.createPasswordAllowedUsers() : [];
  if ($("#chk-all").attr('value') == 1) {
    $("[type='checkbox'][class='checkbox children']:checked").each(function(index) {
      var id = $(this).attr('id');
      userDetailsViewModels.forEach(function (result, index) {
        if (result['Id'] === id) {
          userDetailsViewModels.splice(index, 1);
        }
      });
      selectedUserIds.push($(this).attr('id'));
      if ($('input[type="checkbox"][class="checkbox children"][id=' + selectedUserIds[index] + ']:checked').length == 1) {
        userDetailsViewModels.push({ Id: selectedUserIds[index], Name: $(this).attr('data-name'), Email: $(this).attr('data-email'), IsFree: $(this).attr('data-is-free') });
      } else {
        if (userDetailsViewModels.length > 0) {
          userDetailsViewModels.forEach(function(result, index) {
            if (result['Id'] === selectedUserIds[index]) {
              userDetailsViewModels.splice(index, 1);
            }
          });
        }
      }
    });
    if (userListVM.selectedUsers().length > 0) {
      var selectedUserDetails = userListVM.selectedUsers() != null ? userListVM.selectedUsers() : [];
      var alreadyDeactivatedUsers = userListVM.deactivatedUsers() != null ? userListVM.deactivatedUsers() : [];
      var alreadyBlockedUsers = userListVM.blockedUsers() != null ? userListVM.blockedUsers() : [];
      var alreadyCreatePasswordAllowedUsers = userListVM.createPasswordAllowedUsers() != null ? userListVM.createPasswordAllowedUsers() : [];
      for (var i in userListVM.selectedUsers()) {
        $('input[type="checkbox"][class="checkbox children"][data-deactive=true][id=' + selectedUserDetails[i].Id + ']:checked').each(function () {
          var isNewDeactivatedUser = true;
          var deavtivatedUserDetail = {
            UserId: $(this).attr('id'),
            Name: $(this).attr('data-name'),
            CanBeActivated: true,
            CompanyId: companyId
          };
          if (alreadyDeactivatedUsers.length > 0) {
            $.each(alreadyDeactivatedUsers, function (key, value) {
              if (deavtivatedUserDetail.UserId === value.UserId) {
                isNewDeactivatedUser = false;
              }
            });
          }
          if (isNewDeactivatedUser) {
            selectedDeactivatedUsers.push(deavtivatedUserDetail);
          }
        });
        userListVM.deactivatedUsers(selectedDeactivatedUsers);
        $('input[type="checkbox"][class="checkbox children"][data-blocked=true][id=' + selectedUserDetails[i].Id + ']:checked').each(function () {
          var isNewBlockedUser = true;
          var blockedUserDetail = {
            UserId: $(this).attr('id'),
            Name: $(this).attr('data-name')
          };
          if (alreadyBlockedUsers.length > 0) {
            $.each(alreadyBlockedUsers, function (key, value) {
              if (blockedUserDetail.UserId === value.UserId) {
                isNewBlockedUser = false;
              }
            });
          }
          if (isNewBlockedUser) {
            selectedBlockedUsers.push(blockedUserDetail);
          }
        });
        userListVM.blockedUsers(selectedBlockedUsers);
        $('input[type="checkbox"][class="checkbox children"][data-allow-password-generation=true][id=' + selectedUserDetails[i].Id + ']:checked').each(function () {
          var isNewUserForAllowedPasswordGeneration = true;
          var passwordGenerationUserDetail = {
            UserId: $(this).attr('id'),
            Name: $(this).attr('data-name'),
            CompanyId: companyId
          };
          if (alreadyCreatePasswordAllowedUsers.length > 0) {
            $.each(alreadyCreatePasswordAllowedUsers, function (key, value) {
              if (passwordGenerationUserDetail.UserId === value.UserId) {
                isNewUserForAllowedPasswordGeneration = false;
              }
            });
          }
          if (isNewUserForAllowedPasswordGeneration) {
            selectedCreatePasswordAllowedUsers.push(passwordGenerationUserDetail);
          }
          });
        userListVM.createPasswordAllowedUsers(selectedCreatePasswordAllowedUsers);
      }
    }
  } else {
    if (userDetailsViewModels.length > 0) {
      $("[type='checkbox'][class='checkbox children']").each(function() {
        var id = $(this).attr('id');
        userDetailsViewModels.forEach(function(result, index) {
          if (result['Id'] === id) {
            userDetailsViewModels.splice(index, 1);
          }
        });
      });
    }
    if (selectedDeactivatedUsers.length > 0) {
      $("[type='checkbox'][class='checkbox children'][data-deactive=true]").each(function() {
        var id = $(this).attr('id');
        selectedDeactivatedUsers.forEach(function(result, index) {
          if (result['UserId'] === id) {
            selectedDeactivatedUsers.splice(index, 1);
          }
        });
      });
    }
    if (selectedBlockedUsers.length > 0) {
      $("[type='checkbox'][class='checkbox children'][data-blocked=true]").each(function() {
        var id = $(this).attr('id');
        selectedBlockedUsers.forEach(function(result, index) {
          if (result['UserId'] === id) {
            selectedBlockedUsers.splice(index, 1);
          }
        });
      });
    }
    if (selectedCreatePasswordAllowedUsers.length > 0) {
      $("[type='checkbox'][class='checkbox children'][data-allow-password-generation=true]").each(function() {
        var id = $(this).attr('id');
        selectedCreatePasswordAllowedUsers.forEach(function(result, index) {
          if (result['UserId'] === id) {
            selectedCreatePasswordAllowedUsers.splice(index, 1);
          }
        });
      });
    }
  }
  userListVM.selectedUsers(userDetailsViewModels);
  userListVM.deactivatedUsers(selectedDeactivatedUsers);
  userListVM.blockedUsers(selectedBlockedUsers);
  userListVM.createPasswordAllowedUsers(selectedCreatePasswordAllowedUsers);
  setCountMessage();
  changeActionOptionsStatus();
  operationsToolBarHideShow();
}

function checkSourceCategory(srcCategory) {
  var groupName = $(srcCategory).attr("group-type");
  var srcGroup;
  var checkedChildernCount;
  var totalChildrenCount;
  if (groupName != null) {
    srcGroup = $('.tristatechk[group-type=' + groupName + ']');
    checkedChildernCount = $('input[type="checkbox"][class="checkbox children"][group-type=' + groupName + ']:checked').length;
    totalChildrenCount = $('input[type="checkbox"][class="checkbox children"][group-type=' + groupName + ']').length;
  }
  else {
    srcGroup = $('.tristatechk');
    checkedChildernCount = $('input[type="checkbox"][class="checkbox children"]:checked').length;
    totalChildrenCount = $('input[type="checkbox"][class="checkbox children"]').length;
  }
  
  $(srcGroup).removeClass("checked0");
  $(srcGroup).removeClass("checked1");
  $(srcGroup).removeClass("checked2");
  
  if (checkedChildernCount == 0) {
    $(srcGroup).addClass("checked0");
    $('#mso-area').hide();
  }
  else {
    if (checkedChildernCount == totalChildrenCount) {
      $(srcGroup).addClass("checked1");
    }
    else {
      $(srcGroup).addClass("checked2");
    }
  }
  getSelectedUsers($(srcCategory).attr('id'));
  getSelectedAndDeactivatedUsers($(srcCategory).attr('id'));
  getSelectedAndBlockedUsers($(srcCategory).attr('id'));
  getSelectedAndCreatePasswordAllowedUsers($(srcCategory).attr('id'));
  setCountMessage();
  changeActionOptionsStatus();
  operationsToolBarHideShow();
}

function getSelectedUsers(selectedId) {
  var userDetailsViewModels = userListVM.selectedUsers() != null ? userListVM.selectedUsers() : [];
    if ($('input[type="checkbox"][class="checkbox children"][id=' + selectedId + ']:checked').length === 1) {
        userDetailsViewModels.push({ Id: selectedId, Name: $('input[type="checkbox"][class="checkbox children"][id=' + selectedId + ']').attr('data-name'), Email: $('input[type="checkbox"][class="checkbox children"][id=' + selectedId + ']').attr('data-email'), IsFree: $('input[type="checkbox"][class="checkbox children"][id=' + selectedId + ']').attr('data-is-free') });
    } else {
        if (userDetailsViewModels.length > 0) {
            userDetailsViewModels.forEach(function (result, index) {
                if (result['Id'] === selectedId) {
                    userDetailsViewModels.splice(index, 1);
                }
            });
        }
    }
    userListVM.selectedUsers(userDetailsViewModels);
}

function getSelectedAndDeactivatedUsers(selectedId) {
    var deactivatedUserDetails = userListVM.deactivatedUsers() != null ? userListVM.deactivatedUsers() : [];
    if ($('input[type="checkbox"][class="checkbox children"][data-deactive=true][id=' + selectedId + ']:checked').length === 1) {
        deactivatedUserDetails.push({ UserId: selectedId, Name: $('input[type="checkbox"][class="checkbox children"][data-deactive=true][id=' + selectedId + ']').attr('data-name') });
    } else {
        if (deactivatedUserDetails.length > 0) {
            deactivatedUserDetails.forEach(function (result, index) {
                if (result['UserId'] === selectedId) {
                    deactivatedUserDetails.splice(index, 1);
                }
            });
        }
    }
    userListVM.deactivatedUsers(deactivatedUserDetails);
}

function getSelectedAndBlockedUsers(selectedId) {
    var blockedUserDetails = userListVM.blockedUsers() != null ? userListVM.blockedUsers() : [];
    if ($('input[type="checkbox"][class="checkbox children"][data-blocked=true][id=' + selectedId + ']:checked').length === 1) {
        blockedUserDetails.push({ UserId: selectedId, Name: $('input[type="checkbox"][class="checkbox children"][data-blocked=true][id=' + selectedId + ']').attr('data-name') });
    } else {
        if (blockedUserDetails.length > 0) {
            blockedUserDetails.forEach(function (result, index) {
                if (result['UserId'] === selectedId) {
                    blockedUserDetails.splice(index, 1);
                }
            });
        }
    }
    userListVM.blockedUsers(blockedUserDetails);
}

function getSelectedAndCreatePasswordAllowedUsers(selectedId) {
    var allowPasswordCreationUserDetails = userListVM.createPasswordAllowedUsers() != null ? userListVM.createPasswordAllowedUsers() : [];
    if ($('input[type="checkbox"][class="checkbox children"][data-allow-password-generation=true][id=' + selectedId + ']:checked').length === 1) {
        allowPasswordCreationUserDetails.push({ UserId: selectedId, Name: $('input[type="checkbox"][class="checkbox children"][data-allow-password-generation=true][id=' + selectedId + ']').attr('data-name'), CompanyId: companyId });
    } else {
        if (allowPasswordCreationUserDetails.length > 0) {
            allowPasswordCreationUserDetails.forEach(function (result, index) {
                if (result['UserId'] === selectedId) {
                    allowPasswordCreationUserDetails.splice(index, 1);
                }
            });
        }
    }
    userListVM.createPasswordAllowedUsers(allowPasswordCreationUserDetails);
}

function changeActionOptionsStatus() {
      if (userListVM.deactivatedUsers().length > 0) {
            $('#activate-selected-users').removeClass().addClass('activate-users').attr('onclick', 'openActivateUsers();');
      }
      else {
            $('#activate-selected-users').removeClass().addClass('activate-users-disable').attr('onclick', 'javascript:void(0)');
      }
      if (userListVM.blockedUsers().length > 0) {
              $('#unblock-selected-users').removeClass().addClass('unblock-users').attr('onclick', 'unblockUsers();');
      }
      else {
              $('#unblock-selected-users').removeClass().addClass('unblock-users-disable').attr('onclick', 'javascript:void(0)');
      }
      if (userListVM.createPasswordAllowedUsers().length > 0) {
          $('#create-password-for-selected-users').removeClass().addClass('create-password-for-users').attr('onclick', 'createPassword();');
      }
      else {
          $('#create-password-for-selected-users').removeClass().addClass('create-password-for-users-disable').attr('onclick', 'javascript:void(0)');
      }
  if (userListVM.selectedUsers().length > 0) {
    $('#delete-userguid-for-selected-users').removeClass().addClass('delete-userguid').attr('onclick', 'deleteUserGuid();');
    $('#group-email-selected-users').removeClass().addClass('group-email-users').attr('onclick', 'groupEmailUsers();');
    $('#move-selected-users').removeClass().addClass('move-users').attr('onclick', 'moveUsers();');
    $('#remove-selected-users').removeClass().addClass('remove-users').attr('onclick', 'removeUsers();');
  }
  else {
    $('#delete-userguid-for-selected-users').removeClass().addClass('delete-userguid-disable').attr('onclick', 'deleteUserGuid();');
    $('#group-email-selected-users').removeClass().addClass('group-email-users-disable').attr('onclick', 'javascript:void(0)');
    $('#move-selected-users').removeClass().addClass('move-users-disable').attr('onclick', 'javascript:void(0)');
    $('#remove-selected-users').removeClass().addClass('remove-users-disable').attr('onclick', 'javascript:void(0)');
  }
}

function setCountMessage() {
  var count = checkedUserCount();
  if (count == 0) {
    $('#checked-users-message').html(window.noUsersSelected);
  } else if (count == 1) {
    $('#checked-users-message').html('1 ' + window.singleUsersSelected);
  } else if (count > 1) {
    $('#checked-users-message').html(count.toString() + ' ' + window.multipleUsersSelected);
  }

  var totalUsers = totalUsersCount();
  $('.mso-multi-selection .select-text span').removeClass();
  if (totalUsers == 0) {
    $('.mso-multi-selection .select-text span').addClass('select-none');
  } else if (count < totalUsers) {
    $('.mso-multi-selection .select-text span').addClass('select-partial');
  } else if (count == totalUsers) {
    $('.mso-multi-selection .select-text span').addClass('select-all');
  }
}

function recheckGroupCheckBox() {
  setCountMessage();
  var checkedChildernCount = checkedUserCount();
  var totalChildrenCount = totalUsersCount();

  $("#chk-all").removeClass("checked0");
  $("#chk-all").removeClass("checked1");
  $("#chk-all").removeClass("checked2");

  $('#mso-area').show();
  if (checkedChildernCount == 0) {
    $("#chk-all").addClass("checked0");
    $('#mso-area').hide();
  } else {
    if (checkedChildernCount == totalChildrenCount) {
      $("#chk-all").addClass("checked1");
    } else {
      $("#chk-all").addClass("checked2");
    }
  }
}

function checkAllHandler() {
  $("#chk-all").removeClass("checked0");
  $("#chk-all").removeClass("checked1");
  $("#chk-all").removeClass("checked2");
  
  $("#chk-all").addClass("checked0");
  $('#user-list input[type="checkbox"]').prop("checked", false);
  $('#mso-area').hide();
  
  $('#activate-selected-users').removeClass();
  $('#activate-selected-users').addClass('activate-users-disable');
  $('#unblock-selected-users').removeClass();
  $('#unblock-selected-users').addClass('unblock-users-disable');
  $('#create-password-for-selected-users').removeClass();
  $('#create-password-for-selected-users').addClass('create-password-for-users-disable');
  $('#delete-userguid-for-selected-users').removeClass();
  $('#delete-userguid-for-selected-users').addClass('delete-userguid-disable');
  userListVM.selectedUsers([]);
}

function checkedUserCount() {
  var count = userListVM.selectedUsers() != null ? userListVM.selectedUsers().length : 0;
  return count;
}

function totalUsersCount() {
    var count = userListVM.totalResult();
  return count;
}

function openActivateUsers() {
    displayLoader();
    var userDetailsViewModels = userListVM.deactivatedUsers() != null ? userListVM.deactivatedUsers() : [];
    openLightBox("lightboxActivateUsers", 0, window.activateUsersUrl, "", addRequestVerificationToken(JSON.stringify({ userDetailsViewModels: userDetailsViewModels })));
}

function groupEmailUsers() {
  displayLoader();
  var userIds = [];
  var selectedUsersDetail = userListVM.selectedUsers() != null ? userListVM.selectedUsers() : [];
  selectedUsersDetail.forEach(function (selectedUser) {
      userIds.push(selectedUser.Id);
  });
  openLightBox("lightboxGroupEmailUsers", 0, window.groupEmailUsersUrl, "", addRequestVerificationToken(JSON.stringify({ userIds: userIds })));
}

function deleteUserGuid() {
  displayLoader();
  var selectedUsersGuids = [];
  var selectedUsersDetail = userListVM.selectedUsers() != null ? userListVM.selectedUsers() : [];
  selectedUsersDetail.forEach(function (selectedUser) {
      selectedUsersGuids.push({ Key: selectedUser.Id, value: selectedUser.Name });
  });
  var deleteUserGuidViewModel ={SelectedUsers: selectedUsersGuids};
  openLightBox("lightboxDeleteUserGuid", null, window.deleteUserGuidUrl, "", JSON.stringify({ deleteUserGuidViewModel: deleteUserGuidViewModel }));
}

function unblockUsers() {
  displayLoader();
  var userDetailsViewModels = userListVM.blockedUsers() != null ? userListVM.blockedUsers() : [];
  openLightBox("lightboxUnblockUsers", 0, window.unblockUsersUrl, "", addRequestVerificationToken(JSON.stringify({ userDetailsViewModels: userDetailsViewModels })));
}

function createPassword() {
  displayLoader();
  var userDetailsViewModels = userListVM.createPasswordAllowedUsers() != null ? userListVM.createPasswordAllowedUsers() : [];
  openLightBox("lightboxCreatePasswordForUsers", 0, window.createPasswordUrl, "", addRequestVerificationToken(JSON.stringify({ userDetailsViewModels: userDetailsViewModels })));
}

function moveUsers() {
  displayLoader();
  var userDetailsViewModels = [];
  var selectedUsersDetail = userListVM.selectedUsers() != null ? userListVM.selectedUsers() : [];
  setUserPageNumberSessionStorageData(1);
  selectedUsersDetail.forEach(function (selectedUsers) {
      var userDetailsViewModel = {
          UserId: selectedUsers.Id,
          Name: selectedUsers.Name,
          Email: selectedUsers.Email,
          CompanyId: companyId,
          IsFree: selectedUsers.IsFree
      };
      userDetailsViewModels.push(userDetailsViewModel);
  });
  openLightBox("lightboxMoveUsers", 0, window.moveUsersUrl, "", addRequestVerificationToken(JSON.stringify({ userDetailsViewModels: userDetailsViewModels })));
}

function removeUsers() {
  displayLoader();
  var userDetailsViewModels = [];
  var selectedUsersDetail = userListVM.selectedUsers() != null ? userListVM.selectedUsers() : [];
  selectedUsersDetail.forEach(function (selectedUsers) {
    var userDetailsViewModel = {
      UserId: selectedUsers.Id,
      Name: selectedUsers.Name,
      Email: selectedUsers.Email,
      CompanyId: companyId
    };
    userDetailsViewModels.push(userDetailsViewModel);
  });
  setUserPageNumberSessionStorageData(1);
  openLightBox("lightboxRemoveUsers", 0, window.removeUsersUrl, "", addRequestVerificationToken(JSON.stringify({ userDetailsViewModels: userDetailsViewModels })));
}

function emailUsers() {
    openLightBox("divEmailUsers", 0, window.emailUsersUrl, "");
}

function operationsToolBarHideShow() {
    if (userListVM.selectedUsers().length > 0) {
        $('#mso-area').show();
    } else {
        $('#mso-area').hide();
    }
}