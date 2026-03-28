var accountValidationLink = "";

function sendAccountValidationMail() {
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.accountValidationLink,
    data: addRequestVerificationToken({}),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        $(".new-login-box-validation").hide();
        $("#action-message-bar-success").show();
        $("#actionMessage-success").text(result.response);
      } else {
        $("#action-message-bar-error").show();
        $("#actionMessage-error").text(result.response);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function addRequestVerificationToken(data) {
  data.__RequestVerificationToken = $('input[name=__RequestVerificationToken]').val();
  return data;
}