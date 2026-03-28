var fileJpeg = "";
var filePng = "";
var fileGif = "";
var fileJpg = "";
var descriptionWarningMessage = "";

$(document).ready(function () {
  $("#top-navigation .settings").parent().addClass("active");
  $(".page-navigation #submenu-overview").parent().addClass("active bg-primary-active");

  $("form").submit(function (e) {
    var messageLength = CKEDITOR.instances["Description"].getData().replace(/<[^>]*>/gi, "").length;
    $("#errorActionMessageBar").hide();
    $(".validation-summary-errors").show();
    if (!messageLength) {
      showErrorMessage(descriptionWarningMessage);
      $("#errorActionMessageBar").show();
      $(".validation-summary-errors").hide();
      window.scrollTo(0, 0);
      e.preventDefault();
    }
  });
});
function deleteStepsImage(element) {
  var stepId = $(element).attr("id").split("_");
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.deleteStepsImageUrl,
    data: addRequestVerificationToken({ stepId: $("#Id").val() }),
    dataType: 'json',
    success: function () {
      $("#delete-step-img_" + stepId[1]).hide();
      $("#delete-step-img-message_" + stepId[1]).hide();
      $("#view-step-img_" + stepId[1]).hide();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

$("#btnStepBack").click(function () {
  window.location = window.stepUrl;
});

function validateImage() {
  var file = document.getElementById("File").files[0];
  if (file !== undefined && file !== null && file.type.toLowerCase() !== fileJpeg.toLowerCase() && file.type.toLowerCase() !== filePng.toLowerCase() && file.type.toLowerCase() !== fileGif.toLowerCase() && file.type.toLowerCase() !== fileJpg.toLowerCase()) {
    showErrorMessage(iconWarningMessage);
    $("#errorActionMessageBar").show();
    $(".validation-summary-errors").hide();
    document.getElementById("File").value = "";
    window.scrollTo(0, 0);
    return false;
  }
  $("#errorActionMessageBar").hide();
  $(".validation-summary-errors").show();
  return true;
}

function save() {
  $("#IsSaveNew").val(true);
}