function AddSsoUserPassword() {
  var form = $("#frmLightBox");
  displayLoader();
  var ssoUserGeneratePasswordViewModel =
    {
      NewPassword: $("#txtNewPassword").val(),
      ConfirmPassword: $("#txtConfirmPassword").val()
    };
  if (form.valid()) {
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.addSsoUserPasswordUrl,
      data: addRequestVerificationToken({ ssoUserGeneratePasswordViewModel: ssoUserGeneratePasswordViewModel }),
      dataType: 'json',
      success: function () {
          hideLoader();
          closeAllLightBox();
          window.location = window.location.href;
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
  else {
    hideLoader();
    $(".validation-summary-errors").show();
  }
}

function openSsoUserPasswordGeneration() {
  openLightBox("divSsoUserPassword", 600, window.openSsoUserPasswordGenerationUrl, "");
}