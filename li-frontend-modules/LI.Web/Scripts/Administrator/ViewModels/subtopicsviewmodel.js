var urlPath = window.location.pathname;
var previousButtonText = "Previous";
var nextButtonText = "Next";
var getViewSubtopicUrl = "";
$(function () {
  ko.applyBindings(helpCenterSubtopicVM);
  openSubtopicListPanel();
});

var helpCenterSubtopicVM = {
  topicsRequest: new SubtopicRequestParameter(0, window.pageSize),
  subtopics: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  getSubtopics: function() {
    var vm = helpCenterSubtopicVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result.response !== null && result.response.SubtopicsList !== null && result.response.TotalResults > 0) {
        vm.subtopics(result.response.SubtopicsList);
        vm.totalResult(result.response.TotalResults);
        if (vm.currentPageIndex() === 1) {
          initPaging();
          $("#paging-area").show();
        }
      } else {
        displayValidationSummary(window.subtopicsNotFound);
        vm.subtopics([]);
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
    ajaxRequest("post", urlPath + "/GetSubtopics", ko.toJSON(vm.topicsRequest)).done(onSuccess).fail(onFailed);
  },
  deleteSubtopic: function (item) {
  openLightBox("divDelete", null, window.deleteTopicsUrl, "", JSON.stringify({ subtopicId: item.Id, title: item.Title, stepsCount: item.StepsCount }));
  }};

function openSubtopicListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function deleteSubtopic() {
  var form = $("#frmLightBox");
  var deleteSubtopicsPostUrl = form[0].action;
  $.ajax({
    type: "POST",
    cache: false,
    url: deleteSubtopicsPostUrl,
    data: addRequestVerificationToken({ id: $("#SubtopicId").val() }),
    dataType: 'json',
    success: function () {
      closeAllLightBox();
      helpCenterSubtopicVM.getSubtopics();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
  helpCenterSubtopicVM.currentPageIndex(1);
}

function SubtopicRequestParameter(startOffset, pageSize) {
  this.StartOffset = startOffset;
  this.PageSize = pageSize;
 }

function initPaging() {
  $("#paging-area").pagination({
    items: helpCenterSubtopicVM.totalResult(),
    itemsOnPage: window.pageSize,
    cssStyle: "paging-light-theme",
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: helpCenterSubtopicVM.currentPageIndex(),
    onPageClick: function (pageNumber) {
      helpCenterSubtopicVM.currentPageIndex(pageNumber);
      helpCenterSubtopicVM.getSubtopics();
    }
  });
}