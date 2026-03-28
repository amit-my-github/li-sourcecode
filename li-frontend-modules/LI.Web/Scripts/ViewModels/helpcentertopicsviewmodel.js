$(function () {
  ko.applyBindings(topicsVM);
});

var reportPeriodList = [];
var topicsVM = {
  topics: ko.observableArray([]),
  showAll: ko.observable(false),
  getTopics: function () {
    displayLoader();
    var vm = topicsVM;
    hideValidationSummary();
    var topicList = $("#topic-list");
    function onSuccess(result) {
      if (result != null && result.length > 0) {
        topicList.show();
        vm.topics(result);
      } else {
        $(".email-link").addClass("disabled").removeAttr("onclick");
        topicList.hide();
        vm.topics([]);
      }
      hideLoader();
    }
    function onFailed(xhr) {
      $(".email-link").addClass("disabled").removeAttr("onclick");
      topicList.hide();
      hideValidationSummary();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    ajaxRequest("post", window.topicUrl, JSON.stringify({ showAll: vm.showAll() }))
      .done(onSuccess)
      .fail(onFailed);
  }
};

$('#toggle-switch').click(function () {
  topicsVM.showAll(this.checked);
  topicsVM.getTopics();
});

function redirectToUserProfile() {
  var url = userProfileUrl + "?showmsg=yes";
  window.location = url;
}
