var accessRightProfileObject = '';
var accessRightProfileModel = '';
var emptyProfileNameMessage = '';
var selectProfileMessage = '';

function showProfile(checkedValue) {
  if (checkedValue == 1) {
    $("#existingprofile").hide();
    $("#newprofile").show();
  } else {
    $("#newprofile").hide();
    $("#existingprofile").show();
  }
}

function saveAccessRightProfile() {
  var form = $("#formLightBox");
  var selectedProfile = $('#Id');
  selectedProfile.removeClass("input-validation-error");
  if (form.valid()) {
    var addAccessRightProfileUrl = form[0].action;
    $("#profile-error-message-bar").hide();
    $(".validation-summary-errors").show();
    var accessRightViewModel = window.accessRightProfileModel;
    var isValid = true;
    if ($("#addexistingprofile").is(":checked")) {
      if ($("#Id").val() == "") {
        selectedProfile.addClass("input-validation-error");
        $("#profile-error-message-bar").show();
        $("#profile-error-message-bar").find("span").text(window.selectProfileMessage);
        $(".validation-summary-errors").hide();
        isValid = false;
      }
      else {
        accessRightViewModel.Id = $("#Id").val();
      }      
    } else {
      accessRightViewModel.Name = $("#Name").val();
    }
    if (isValid) {
      $.ajax({
        type: 'POST',
        url: addAccessRightProfileUrl,
        cache: false,
        data: addRequestVerificationToken({ accessRightProfileViewModel: accessRightViewModel }),
        dataType: 'json',
        success: function (result) {
          if (result.MessageStatus) {
            $("#profile-error-message-bar").show();
            $("#profile-error-message-bar").find("span").text(result.Message);
            $(".validation-summary-errors").hide();
          } else {
            closeAllLightBox();
            if (accessRightViewModel.SubSiteId != null && accessRightViewModel.SubSiteId > 0) {
              var vm = excludedPublicSourceAccessListVM;
              vm.getProfileList(accessRightViewModel.Name, accessRightViewModel.Id);
            } else {
              getProfileByPublisher(result.PublisherId, accessRightVM.position);
              getAccessCodeByPublisher(result.PublisherId, accessRightVM.position);
            }
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }
  }
  else {
    $("#profile-error-message-bar").show();
    $("#profile-error-message-bar").find("span").text(window.emptyProfileNameMessage);
    $(".validation-summary-errors").hide();
  }
  return false;
}