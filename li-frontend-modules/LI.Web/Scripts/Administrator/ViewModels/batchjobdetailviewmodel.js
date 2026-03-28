var getRunHistoryUrl = "";
var loadRunHistoryUrl = "";
var batchJobListUrl = "";

$(function () {
  ko.applyBindings(batchJobDetailVM);

  $("#btnBack").click(function () {
    window.location = batchJobListUrl;
  });
});

var batchJobDetailVM = {
  batchJobList: ko.observableArray([]),
  startOffset: ko.observable(0),
  runHistoryDetails: ko.observableArray([]),
  totalCount: ko.observable(0),
  currentPageIndex: ko.observable(1),
  batchJobCode: ko.observable(""),
  getRunHistory: function () {
    var vm = batchJobDetailVM;
    hideValidationSummary();
    var id = $("#BatchJobId").val().trim();
    vm.startOffset((vm.currentPageIndex() - 1) * pageSize);
    $.ajax({
      type: 'POST',
      cache: false,
      url: getRunHistoryUrl,
      data: addRequestVerificationToken({ id: id, startOffset: vm.startOffset() }),
      dataType: 'json',
      async: false,
      success: function (result) {
        if (result.response != null) {
          vm.batchJobCode(result.response.BatchJobCode);
          if (result.response.BatchJobRunDetails != null && result.response.TotalResult > 0) {
            vm.runHistoryDetails(result.response.BatchJobRunDetails);
            vm.totalCount(result.response.TotalResult);
            openRunHistoryListPanel();
            if (vm.currentPageIndex() == 1) {
              initPaging();
              $("#paging-area").show();
            }
          } else {
            vm.runHistoryDetails([]);
            $("#paging-area").hide();
          }
        } 
        hideLoader();
      },
      fail: function () {
        $("#top-content").show();
        $("#page-content").show();
        hideLoader();
      }
    });
  }
}

function initPaging() {
  $("#paging-area").pagination({
    items: batchJobDetailVM.totalCount(),
    itemsOnPage: pageSize,
    cssStyle: "paging-light-theme",
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function (pageNumber) {
      batchJobDetailVM.currentPageIndex(pageNumber);
      batchJobDetailVM.getRunHistory();
    }
  });
}

function openRunHistoryListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function saveBatchJobConfigurationDetails() {
  var form = $("#frmBatchJobConfig");
  var batchJobConfigurationUrl = form[0].action;
  if (form.valid()) {
    var batchJobDetailViewModel = {
      BatchJobId: $("#BatchJobId").val(),
      ToRecipients: $("#ToRecipients").val(),
      CcRecipients: $("#CcRecipients").val()
    }

    function onSuccess(result) {
      if (result.success) {
        if (result.response != null &&
          result.response.FrontEndActionMessageViewModel.Message != null &&
          result.response.FrontEndActionMessageViewModel.Message != '') {
          showSuccessMessage(result.response.FrontEndActionMessageViewModel.Message);
        }
      } else {
        if (result.response != null &&
          result.response.FrontEndActionMessageViewModel.Message != null &&
          result.response.FrontEndActionMessageViewModel.Message != '') {
          showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
        }
      }
    }

    function onFailed(xhr, textStatus, errorThrown) {
      if (!sessionTimeOutErrorHandler(xhr)) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    }
    ajaxRequest("post", batchJobConfigurationUrl, JSON.stringify({ batchJobDetailViewModel: batchJobDetailViewModel }))
      .done(onSuccess)
      .fail(onFailed);
  }
}