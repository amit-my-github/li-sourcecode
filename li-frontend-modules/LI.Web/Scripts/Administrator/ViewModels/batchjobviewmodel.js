var urlPath = window.location.pathname;
var noBatchJobFound = "";
var batchJobListUrl = "";

$(function() {
  ko.applyBindings(batchJobListVM);
  openBatchJobListPanel();
  batchJobListVM.getBatchJobs();
});

var batchJobListVM = {
  batchJobList: ko.observableArray([]),
  getBatchJobs: function() {
    var vm = batchJobListVM;
    hideValidationSummary();
    function onSuccess(result) {
      if (result != null && result.length > 0) {
        vm.batchJobList(result);
      } else {
        displayValidationSummary(noBatchJobFound);
        vm.batchJobList([]);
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
    return ajaxRequest("get", urlPath + '/GetBatchJobs')
      .done(onSuccess)
      .fail(onFailed);
  },

  changeStatus: function (data) {
    if (data != null && data.Id > 0) {
      var mainBatchJobElement = $("#batch-job-" + data.Id);
      var chkBatchJobStatus = $(".job-status", mainBatchJobElement);
      var lastUpdatedJob = $(".last-updated-on", mainBatchJobElement);
      var newBatchJobStatus = chkBatchJobStatus.is(":checked");
      displayLoader();
      function onSuccess(response) {
        if (response.Status) {
          data.Status = newBatchJobStatus;
          lastUpdatedJob.text(response.LastUpdatedOn != null ? getMomentFullDateTime(response.LastUpdatedOn) : " ");
          chkBatchJobStatus.prop("checked", data.Status);
        } else {
          data.Status = !newBatchJobStatus;
          chkBatchJobStatus.prop("checked", data.Status);
        }
        hideLoader();
      }
      function onFailed(xhr) {
        hideLoader();
        if (!sessionTimeOutErrorHandler(xhr)) {
          displayValidationSummary(getApplicationErrorMessage(xhr));
        }
      }
      ajaxRequest("post",
          urlPath + "/ChangeStatus",
          JSON.stringify({ status: newBatchJobStatus, id: data.Id })).done(onSuccess)
        .fail(onFailed);
    }
  }
};

function openBatchJobListPanel() {
  $(".accordion-block .accordion-title a").click(function(e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}