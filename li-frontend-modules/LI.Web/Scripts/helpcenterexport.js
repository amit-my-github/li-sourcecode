function helpCenterExport() {
  $("#helpcenter-error-message-bar").hide();
  var helpCenterExportIds = null;
  var helpCenterSubjects=  $("input:checkbox");
  var checkedHelpCenterSubjects = $("[type='checkbox'][class='checkbox']:checked");
  if (helpCenterSubjects.length > 0 && checkedHelpCenterSubjects.length <= 0) {
    $("#helpcenter-error-message-bar").show();
    $("#helpcenter-error-message-bar").find("span").text(window.itemNotSelectedMessage);
    return false;
  }
  if (helpCenterSubjects.length > 0 && checkedHelpCenterSubjects.length > 0) {
    helpCenterExportIds = [];
    checkedHelpCenterSubjects.each(function () {
      helpCenterExportIds.push(parseFloat($(this).attr("id")));
    });
  }

  function onSuccess(result) {
    hideLoader();
    clearActionMessages();
    $(window).scrollTop(0);
    if (result.success) {
      $("#helpcenterpopup").remove();
      $("#helpcentersuccessActionMessageBar").show();
      $("#helpcentersuccessActionMessageBar").find("span").html(result.response);
      $("#divSendMail").delay(1000).fadeOut(400, function () { closeAllLightBox(); });
      $("#fade").delay(1500).fadeOut();
    } else {
      $("#helpcenter-error-message-bar").show();
      $("#helpcenter-error-message-bar").find("span").text(result.response);
    }
  }

  function onFailed(xhr) {
    hideLoader();
    showAjaxRequestFailMessage(xhr);
  }

  displayLoader();
  return ajaxRequest("post", window.helpCenterExportUrl, JSON.stringify({ helpCenterExportIds: helpCenterExportIds })).done(onSuccess).fail(onFailed);
}
