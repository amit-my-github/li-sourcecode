var sendMailUrl = "";
var emailRegex = "";
var invalidEmail = "";
var emailVerificationVm = {
    userEmailAddress: ko.observable(""),
    section: ko.observable("cart"),
    load: function () {
        adjustTop();
        hideLoader();
        $("#divSelection").show();
        if (request.FrontEndActionMessageViewModel !== null)
        {
            hideValidationSummary();
            clearActionMessages();
            showErrorMessage(request.FrontEndActionMessageViewModel.Message);
        }
    },
    verify: function () {
        if (emailVerificationVm.userEmailAddress() !== "") {
            displayLoader();
            var regex = new RegExp(window.emailRegex);
            var isValid = regex.test(emailVerificationVm.userEmailAddress());
            if (emailVerificationVm.userEmailAddress() !== null && isValid) {
                $.ajax({
                    type: "POST",
                    url: window.sendMailUrl,
                    cache: false,
                    data: addRequestVerificationToken({ email: emailVerificationVm.userEmailAddress() }),
                    dataType: "json",
                    success: function (result) {
                        if (result.FrontEndActionMessageViewModel !== null && result.FrontEndActionMessageViewModel.MessageType==0) {
                            hideValidationSummary();
                            clearActionMessages();
                            showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
                            emailVerificationVm.section("message");
                        } else if (result.FrontEndActionMessageViewModel !== null) {
                            hideValidationSummary();
                            clearActionMessages();
                            showErrorMessage(result.FrontEndActionMessageViewModel.Message);
                        }
                    },
                    complete: function () {
                        hideLoader();
                    },
                    error: function (xhr, errorThrown) {
                        showAjaxRequestFailMessage(xhr, errorThrown);
                    }
                });
            } else {
                hideLoader();
                hideValidationSummary();
                clearActionMessages();
                showErrorMessage(invalidEmail);
            }
        }
    },
    closeAllLightBox: function () {
        $(".popup").remove();
        $("#fade").hide();
    },
}
function adjustTop() {
    var wH = $(window).height();
    var lH = $("#divSelection").height();
    var scrollTop = $(window).scrollTop();
    var lTop = $(window).scrollTop();
    if (wH >= lH) {
        lTop = ($(window).height() / 2 - $("#divSelection").height() / 2 + scrollTop);
        $("#divSelection").css("top", lTop);
    }
    else if (wH < scrollTop) {
        lTop = scrollTop;
        $("#divSelection").css("top", lTop);
    }

}
