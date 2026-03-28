$(document).ready(function () {
  $(".user-left-mob-display a").removeClass("active");

  openUserListPanel();
  userListHideShow(false);
  $(".user-left-mob-display a").click(function () {
    $(".user-left-mob-display a").toggleClass("active");
    $(".data-content").toggleClass("active");
    $(".black-fly").show();
  });

  $("a.mobile-close-btn").click(function () {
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
    $("#user-list").show();
  } else {
    $("#user-list").hide();
  }
}

function groupEmailUsers(isForCompanyAdmin) {
  displayLoader();
  openLightBox("lightboxGroupEmailUsers", 0, window.getGroupEmailsForAllCompanyUrl, "", addRequestVerificationToken(JSON.stringify({ isForCompanyAdmin: isForCompanyAdmin })));
}

function moveUsers(user) {
  var id = $(user).attr("userId");
  displayLoader();
  var userDetailsViewModels = [];
  var selectedUsers = userListVM.userList() != null ? userListVM.userList() : [];
  selectedUsers.forEach(function (selectedUser) {
    if (selectedUser['UserId'] === parseInt(id)) {
      var userDetailsViewModel = {
        UserId: selectedUser.UserId,
        Name: selectedUser.Name,
        Email: selectedUser.Email,
        CompanyId: selectedUser.CompanyId,
        CompanyName: selectedUser.CompanyName
      };
      userDetailsViewModels.push(userDetailsViewModel);
    } 
  });
  openLightBox("lightboxMoveUsers", 0, window.moveUsersUrl, "", addRequestVerificationToken(JSON.stringify({ companyId: userDetailsViewModels[0].CompanyId, userDetailsViewModels: userDetailsViewModels, callFrom: callFrom })));
}