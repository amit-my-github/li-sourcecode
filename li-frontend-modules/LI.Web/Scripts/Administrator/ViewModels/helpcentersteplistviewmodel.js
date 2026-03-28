var urlPath = window.location.pathname;
var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";
$(function () {
  ko.applyBindings(stepListVM);
  openStepListPanel();
});

var stepListVM = {
  stepListRequest: new StepListRequestParameter(0),
  steplist: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  viewStep: function () {
    var vm = stepListVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result != null && result.Steps != null && result.TotalResult > 0) {
        vm.steplist(result.Steps);
        vm.totalResult(result.TotalResult);
        if (vm.currentPageIndex() == 1) {
          initPaging();
          $('#paging-area').show();
        }
      } else {
        displayValidationSummary(window.stepsNotFound);
        vm.steplist([]);
        $('#paging-area').hide();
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
    vm.stepListRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize;
    ajaxRequest("post", urlPath + '/GetSteps', ko.toJSON(vm.stepListRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  deleteStep: function (item) {
    openLightBox("divDelete", null, window.deleteStepUrl, "", JSON.stringify({ stepId: item.Id, description: item.Description }));
  }
};

function StepListRequestParameter(startOffset) {
  this.TopicId = window.topicId;
  this.SubtopicId = window.subtopicId;
  this.StartOffset = startOffset;
}

function deleteStep() {
  var form = $("#frmLightBox");
  var deleteStepPostUrl = form[0].action;
  $.ajax({
    type: 'POST',
    cache: false,
    url: deleteStepPostUrl,
    data: addRequestVerificationToken({ id: $("#Id").val() }),
    dataType: 'json',
    success: function () {
      closeAllLightBox();
      stepListVM.viewStep();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
  stepListVM.currentPageIndex(1);
}

function openStepListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function addStep() {
  window.location = window.addStepUrl;
}

function initPaging() {
  $('#paging-area').pagination({
    items: stepListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: stepListVM.currentPageIndex(),
    onPageClick: function (pageNumber) {
      stepListVM.currentPageIndex(pageNumber);
      stepListVM.viewStep();
    }
  });
}
