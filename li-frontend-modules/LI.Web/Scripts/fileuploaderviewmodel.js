var emptyFile = "";
$(document).ready(function () {
  $("#frmFileUploaderHandler").submit(function (e) {
    e.preventDefault();
    if ($("#fileUpload").val() === "") {
      showErrorMessage(emptyFile);
    } else {
      var formData = new FormData($(this)[0]);
      $.ajax({
        url: this.action,
        type: this.method,
        data: formData,
        headers: {
          'RequestVerificationToken': $("#antiForgeryToken").val()
        },
        cache: false,
        contentType: false,
        processData: false,
        beforeSend: function () {
          displayLoader();
        },
        success: function (data) {
          if (data !== null && data.FrontEndActionMessageViewModel !== null) {
            if (data.Success) {
              $(".popup").remove();
              $("#fade").hide();
              customToastr.success(data.FrontEndActionMessageViewModel.Message);
            }
            else {
              showErrorMessage(data.FrontEndActionMessageViewModel.Message);
            }
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        },
        complete: function () {
          hideLoader();
        }
      });
    }
  });
});

function checkOptionalDossierCreation() {
  if ($("#wantToCreateDossier").is(":checked")) {
    $("#fileUploadDossierName").show();
  }
  else {
    $("#dossierName").val("");
    $("#fileUploadDossierName").hide();
  }
}