var subtopicListUrl = "";
var iconWarningMessage = "";
var fileType = "";
var descriptionWarningMessage = "";
var uploadImageRequireMessage = "";

$(document).ready(function () {
  $("#top-navigation .settings").parent().addClass("active");
  $(".page-navigation #submenu-overview").parent().addClass("active bg-primary-active");

  $("#btnBack").click(function () {
    window.location = subtopicListUrl;
  });

  $("#Title").blur(function () {
    $("#Title").val($.trim($("#Title").val()));
  });

    $("form").submit(function (e) {
        var form = $("#frmSubtopic");
        if (form.valid()) {
            var messageLength = CKEDITOR.instances["Description"].getData().replace(/<[^>]*>/gi, "").length;
            $("#errorActionMessageBar").hide();
            $(".validation-summary-errors").show();
            var errorMessage = "";
            if (!messageLength) {
                errorMessage = descriptionWarningMessage;
            }
            if (isEmpty($("#Icon").val()) && document.getElementById("File").files.length == 0) {
                errorMessage += (!isEmpty(errorMessage) ? "<br/> " : "") + uploadImageRequireMessage;
                $("#File").addClass("input-validation-error");
            }
            if (!isEmpty(errorMessage)) {
                showErrorMessage(errorMessage);
                $("#errorActionMessageBar").show();
                $(".validation-summary-errors").hide();
                window.scrollTo(0, 0);
                e.preventDefault();
            }
        }
    });
});

function validateImage() {
  var file = document.getElementById("File").files[0];
  if (file !== undefined && file !== null && file.type.toLowerCase() !== fileType.toLowerCase()) {
    showErrorMessage(iconWarningMessage);
    $("#errorActionMessageBar").show();
    $(".validation-summary-errors").hide();
    document.getElementById("File").value = "";
    window.scrollTo(0, 0);
    return false;
  }
  $("#errorActionMessageBar").hide();
  $(".validation-summary-errors").show();
  $("#File").removeClass("input-validation-error");
  return true;
}