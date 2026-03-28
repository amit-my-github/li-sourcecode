var getViewTopicsUrl = "";
var urlPath = window.location.pathname;
var previousButtonText = "Previous";
var nextButtonText = "Next";
var cultureCode = $("#Languages").val();
$(function () {
    ko.applyBindings(helpCenterTopicsVM);
    openWebsiteListPanel();
});

var helpCenterTopicsVM = {
    topicsRequest: new TopicRequestParameter(0, window.pageSize, cultureCode),
    topics: ko.observableArray([]),
    totalResult: ko.observable(0),
    currentPageIndex: ko.observable(1),
    getTopics: function () {
        var vm = helpCenterTopicsVM;
        hideValidationSummary();
        function onSuccess(result) {
        if (result.response !== null && result.response.TopicsList.length > 0) {
                vm.topics(result.response.TopicsList);
                vm.totalResult(result.response.TotalResults);
                if (vm.currentPageIndex() === 1) {
                    initPaging();
                    $('#paging-area').show();
                }
            }
            else {
                displayValidationSummary(window.noTopicsFound);
                vm.topics([]);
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
        displayLoader();
        vm.topicsRequest.StartOffset = (vm.currentPageIndex() - 1) * window.pageSize;
        vm.topicsRequest.CultureCode = $("#CultureCode").val();
        ajaxRequest("post", urlPath +"/GetTopics", ko.toJSON(vm.topicsRequest)).done(onSuccess).fail(onFailed);
    },
    deleteTopic: function (item) {
        openLightBox("divDelete", null, window.deleteTopicsUrl, "", JSON.stringify({ topicId: item.Id, topicTitle: item.Title, count: item.Count  }));
    },
    cancelSubmit: function (item) {
        closeLightBox("divDelete");
    },
    redirectToSubtopicsList: function (item) {
        window.location = window.topicsUrl + "/" + item.Id + "/subtopics";
    }

};

function openWebsiteListPanel() {
    $(".accordion-block .accordion-title a").click(function (e) {
        e.preventDefault();
        $(this).parent(".accordion-title").toggleClass("active");
        $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
    });
}

function cancelSubmit() {
    closeAllLightBox();
}

function deleteTopic() {
    var form = $("#frmLightBox");
    var deleteTopicsPostUrl = form[0].action;
    $.ajax({
        type: 'POST',
        cache: false,
        url: deleteTopicsPostUrl,
        data: addRequestVerificationToken({ id: $("#Id").val() }),
        dataType: 'json',
        success: function () {
            closeAllLightBox();
            helpCenterTopicsVM.getTopics();
        },
        error: function (xhr, textStatus, errorThrown) {
            showAjaxRequestFailMessage(xhr, errorThrown);
        }
    });
    helpCenterTopicsVM.currentPageIndex(1);
}

function TopicRequestParameter(startOffset, pageSize, cultureCode) {
    this.StartOffset = startOffset;
    this.PageSize = pageSize;
    this.CultureCode = cultureCode;
}

function initPaging() {
    $("#paging-area").pagination({
        items: helpCenterTopicsVM.totalResult(),
        itemsOnPage: window.pageSize,
        cssStyle: "paging-light-theme",
        prevText: previousButtonText,
        nextText: nextButtonText,
        ellipsePageSet: false,
        currentPage: helpCenterTopicsVM.currentPageIndex(),
        onPageClick: function (pageNumber) {
            helpCenterTopicsVM.currentPageIndex(pageNumber);
            helpCenterTopicsVM.getTopics();
        }
    });
}

function changeCultureCodeCriteria() {
  helpCenterTopicsVM.currentPageIndex(1);
  helpCenterTopicsVM.getTopics();
}

function addTopicButton() {
  window.location = window.AddTopicUrl + "?cultureCode=" + $("#CultureCode").val();
}