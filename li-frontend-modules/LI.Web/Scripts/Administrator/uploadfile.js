$(document).ready(function () {
  $("#top-navigation .settings").parent().addClass("active");
  $(".page-navigation #submenu-overview").parent().addClass("active bg-primary-active");
  openUploadFilePanel();
});

function openUploadFilePanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function uploadFileProcess() {
  if ($("#File").val() === '') {
    alert(window.msgFileNotSelected);
  }
  else {
    $.ajax({
      type: 'POST',
      url: window.getCheckFileUploadedUrl,
      data: addRequestVerificationToken({ fileName: $("#File").val() }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          if (confirm(window.msgFileAlreadyExists)) {
            $("#uploadfileform").submit();
          }
        } else {
          $("#uploadfileform").submit();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}


