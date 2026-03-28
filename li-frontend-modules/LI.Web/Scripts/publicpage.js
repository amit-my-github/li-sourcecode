$(document).ready(function() {
  $("form").submit(function () {
    if ($('.msg-box-regular')) {
      $('.msg-box-regular').hide();
    }
  });
});

function refreshCaptcha(refreshCaptchaUrl) {
  $("#imgRefreshCaptcha").click(function() {
    $.ajax({
      contentType: "application/json; charset=utf-8",
      type: 'GET',
      cache: false,
      url: refreshCaptchaUrl,
      success: function(result) {
        if (result != null) {
          if (result.imageurl != null && result.imageurl != '') {
            $("#imgCaptcha").attr("src", result.imageurl);
          }
        }
      },
      error: function() {
        alert(window.applicationErrorMessage);
      }
    });
  });
}
