var getFeedbackUrl = "";
var feedbackReportUrl = "";
var requestedFeedbackId = null;
var feedbackNotFound = "";
var feedbackSearchWithPermalinkWarningMessage = "";

$(function () {
    ko.applyBindings(helpCenterFeedbackVM);
    var param = parseInt(window.getParameterByName("id"));
    if (param > 0) {
        requestedFeedbackId = param;
        disableSearchControls();
        $("#feedback-report-reset").show();
        getFeedback(true);
    }
});

var helpCenterFeedbackVM = {
    feedback: ko.observableArray([]),
    totalResult: ko.observable(0),
    currentPageIndex: ko.observable(1),
    reset: function () {
        window.location = feedbackReportUrl;
    }
};

function getFeedback(isNewSearch) {
    var vm = helpCenterFeedbackVM;
    displayLoader();
    hideValidationSummary();
    function onSuccess(response) {
        $(".feedback-list-container").show();
        if (typeof response != "undefined" && response !== null && response.FeedbackList !== null && response.TotalResult > 0) {
            vm.feedback(response.FeedbackList);
            vm.totalResult(response.TotalResult);
            if (vm.currentPageIndex() === 1) {
                initPaging();
                $("#paging-area").show();
            }
            if (requestedFeedbackId > 0) {
                displayValidationSummary(feedbackSearchWithPermalinkWarningMessage);
            }
        } else {
            displayValidationSummary(feedbackNotFound);
            vm.feedback([]);
            vm.totalResult(0);
            vm.currentPageIndex(0);
            $("#paging-area").hide();
        }
        hideLoader();
    }
    function onFailed(xhr) {
        $("#top-content").show();
        $("#page-content").show();
        hideValidationSummary();
        hideLoader();
        if (!sessionTimeOutErrorHandler(xhr)) {
            displayValidationSummary(getApplicationErrorMessage(xhr));
        }
    }

    setCurrentPageIndex(isNewSearch);
    var feedbackListRequest = getFeedbackReportRequest();
    ajaxRequest("post", getFeedbackUrl, JSON.stringify(feedbackListRequest)).done(onSuccess).fail(onFailed);
}

function setCurrentPageIndex(isNewSearch) {
    if (isNewSearch) {
        helpCenterFeedbackVM.currentPageIndex(1);
    }
}

function getFeedbackReportRequest() {
    var companyId = parseInt($('#companyId').val());
    var feedbackIsHappy = $('#feedbackType').val();
    var feedbackListRequest = {
        CompanyId: companyId > 0 ? companyId : null,
        FeedbackId: requestedFeedbackId,
        IsHappy: feedbackIsHappy !== "" ? feedbackIsHappy === "true" : null,
        SortOrder: $('#feedbackSort').val(),
        StartOffset: (helpCenterFeedbackVM.currentPageIndex() - 1) * window.pageSize
    }
    return feedbackListRequest;
}

function initPaging() {
    $('#paging-area').pagination({
        items: helpCenterFeedbackVM.totalResult(),
        itemsOnPage: window.pageSize,
        cssStyle: 'paging-light-theme',
        prevText: previousButtonText,
        nextText: nextButtonText,
        ellipsePageSet: false,
        currentPage: helpCenterFeedbackVM.currentPageIndex(),
        onPageClick: function (pageNumber) {
            helpCenterFeedbackVM.currentPageIndex(pageNumber);
            getFeedback(false);
        }
    });
}

function disableSearchControls() {
    $("#companyId").prop("disabled", "disabled");
    $("#feedbackType").prop("disabled", "disabled");
    $("#feedbackSort").prop("disabled", "disabled");
    $("#feedback-report-display").hide();
}

function expandFeedback(feedbackElement) {
    if (!$(feedbackElement).hasClass("active-feedback")) {
        showFeedbackElement(feedbackElement);
    } else {
        hideFeedbackElement(feedbackElement);
    }
}

function showFeedbackElement(feedbackElement) {
    $(feedbackElement).closest("tr").next().removeClass("feedback-child-row-hide").addClass("feedback-child-row-show");
    $(feedbackElement).closest("tr").find("td").removeClass("feedback-show-bottom-border").addClass("feedback-hide-bottom-border");
    $(feedbackElement).removeClass("ic-chevron-right-thick").addClass("ic-chevron-down-thick");
    $(feedbackElement).closest("tr").next().find(".feedback-slider").slideDown('slow');
    $(feedbackElement).addClass("active-feedback");
}

function hideFeedbackElement(feedbackElement) {
    $(feedbackElement).removeClass("ic-chevron-down-thick").addClass("ic-chevron-right-thick");
    $(feedbackElement).closest("tr").next().find(".feedback-slider").slideUp('slow', function () {
        $(feedbackElement).closest("tr").find("td").removeClass("feedback-hide-bottom-border").addClass("feedback-show-bottom-border");
        $(feedbackElement).closest("tr").next().removeClass("feedback-child-row-show").addClass("feedback-child-row-hide");
        $(feedbackElement).removeClass("active-feedback");
    });
}