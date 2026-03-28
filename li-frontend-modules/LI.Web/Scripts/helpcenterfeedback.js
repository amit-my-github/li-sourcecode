function saveNegativeFeedback() {
    var feedbackText = $("#feedback-text").val();
    var form = $('#frmHelpcenterFeedback');
    if (feedbackText !== "" ) {
        if (form.valid()) {
            var addHelpcenterFeedbackRequest = {
                FeedbackText: feedbackText,
                IsHappy: false
            };
            saveFeedback(addHelpcenterFeedbackRequest);
        }
        else {
            $("#feedback-text").addClass("input-validation-error");
        }
    } else {
        $("#feedback-text").addClass("input-validation-error");
        displayValidationSummary(window.FeedbackFailedSubmission);
    }
}

function savePositiveFeedback() {
    var addHelpcenterFeedbackRequest = {
        IsHappy: true
    };
    saveFeedback(addHelpcenterFeedbackRequest);
}

function saveFeedback(request) {
    function onSuccess(data) {
      if (typeof data !== "undefined" && data !== null) {
        if (data.success) {
          $("#feedback-options").hide();
          $("#divFeedback").hide();
          showSuccessMessage(window.feedbackMessage);
          $("#successActionMessageBar").show();
          $(".validation-summary-errors").hide();
        }
        else if (data.response.Message !== "") {
          displayValidationSummary(data.response.Message);
        }
      }
    }
    function onFailed(xhr) {
        $("#feedback-options").show();
        showAjaxRequestFailMessage(xhr);
    }
    return ajaxRequest("post", window.saveFeedbackUrl, JSON.stringify({ request: request }))
        .done(onSuccess)
        .fail(onFailed);
}

$("#feedback-no").click(function () {
    $("#feedback-text").removeClass("input-validation-error");
    $("#feedback-yes").toggleClass("helpcenter-nav-clicked");
    $("#divFeedback").toggle(function () {
        clearActionMessages();   
    });
});

