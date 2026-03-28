var freeAccessUrl = "";
var request = "";
var freeAccessVm = {
    closeAllLightBox: function() {
        $(".popup").remove();
        $("#fade").hide();
    },
    refresh: function() {
        $(".popup").remove();
        $("#fade").hide();
    },
    addFreeAccess: function () {    
      if (window.request.IsTeacher) {        
        $("#free-access-section").hide();
        $("#free-access-questionnaire").show();
        adjustTop();
      }
      else {
        $.ajax({
              type: "POST",
              url: window.freeAccessUrl,
              cache: false,
              data: {
                  isbn: window.request.Isbn
              },
              headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
              success: function(result) {
                onSuccess(result);
              },
              error: function(xhr) {
                  displayValidationSummary(getApplicationErrorMessage(xhr));
              }
          });
      }        
    },
    addBookPurchaseQuestionnaire: function () {
      var request = getRequest();
      if (validateRequest(request)) {
        $.ajax({
          contentType: "application/json; charset=utf-8",
          type: "POST",
          url: window.saveQuestionnaireUrl,
          data: JSON.stringify({ addToCartViewModel: request }),
          dataType: "json",
          headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
          success: function (result) {
            onSuccess(result);
          },
          error: function (xhr) {
            displayValidationSummary(getApplicationErrorMessage(xhr));
          }
        });
      }
    },
    init: function () {
      if (window.request.FrontEndActionMessageViewModel !== null) {        
          $("#free-access-section").hide();
          $("#free-access-questionnaire").hide();
          hideValidationSummary();
          clearActionMessages();
          showErrorMessage(window.request.FrontEndActionMessageViewModel.Message);
      }
    }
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

function logBookshopOrderActionEvent(actionEvent) {
    $.ajax({
        type: 'POST',
        url: window.logBookshopOrderEventUrl,
        data: addRequestVerificationToken({ action: actionEvent }),
        dataType: 'json',
        async: true
    });
}

function datePickerBinding() {
  $("#startDate").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: "dd-mm-yy",
    minDate: getMinimumStudyDate(),
    onClose: function () {
      $(this).blur();
    }
  });
}

function toDate(date) {
  var d = new Date(date.split("-").reverse().join("/"));
  var dd = d.getDate();
  dd = dd < 10 ? "0" + dd : dd;
  var mm = d.getMonth() + 1;
  mm = mm < 10 ? "0" + mm : mm;
  var yy = d.getFullYear();
  var convertDate = yy + "-" + mm + "-" + dd;
  return (convertDate);
}

function getRequest() {    
  var reasons = getSelectedValues($("#bookshop-purchase-questionnaire-select-multiple-reasons").val());
  var studyYears = getSelectedValues($("#bookshop-purchase-questionnaire-select-multiple-study-years").val());
  var semesters = getSelectedValues($("#bookshop-purchase-questionnaire-select-multiple-semesters").val());
  return {
    Isbn: window.request.Isbn,
    Reasons: reasons,
    Subject: $("#prescribed-for").val(),
    StudyYears: studyYears,
    NumberOfStudents: $("#student-count").val(),
    Semesters: semesters,
    StartDate: toDate($("#startDate").val())
  };
}

function getSelectedValues(selectedItems) {
  var arr = [];
  if ($.isArray(selectedItems) && selectedItems.length > 0) {
    for (var i = 0; i < selectedItems.length; i++) {
      arr.push(new BookPurchaseQuestionnaireAnswerViewModel(selectedItems[i]));
    }
  }  
  return arr;
}

function BookPurchaseQuestionnaireAnswerViewModel(value) {
  this.Value = value;
}

function validateRequest(request) {
  var errorMessage = "";
  var isValidSubject = true;
  var isValidSemester = true;
  var isValidNoOfStudents = true;
  if ($.isArray(request.Reasons) && request.Reasons.length <= 0) {
    errorMessage += window.reasonRequired + "<br/>";
  }
  if (request.Subject == '') {
    errorMessage += window.studySubjectRequired + "<br/>";
  }
  else if (!inputValidation(request.Subject)) {
    isValidSubject = false;
  }
  if ($.isArray(request.StudyYears) && request.StudyYears.length <= 0) {
    errorMessage += window.studyYearRequired + "<br/>";
  }
  if ($.isArray(request.Semesters)) {
    if (request.Semesters.length <= 0) {
      errorMessage += window.semesterRequired + "<br/>";
    }
    else {
      for (var i = 0; i < request.Semesters.length; i++) {
        if (!inputValidation(request.Semesters[i].Value)) {
          isValidSemester = false;
        }
      }
    }
  }
  if (!isValidSemester || !isValidSubject) {
    errorMessage += window.invalidInputErrorMessage + "<br/>";
  }
  if (request.NumberOfStudents != '') {
    var regex = /^\d+$/;
    isValidNoOfStudents = regex.test(request.NumberOfStudents);
    if (isValidNoOfStudents && parseInt(request.NumberOfStudents) <= 0) {
      isValidNoOfStudents = false;
    }
  }
  else {
    isValidNoOfStudents = false;
  }
  if (!isValidNoOfStudents) {
    errorMessage += window.invalidNumberOfStudent + "<br/>";
  }
  if (!isEmpty(request.StartDate)) {
    var x = request.StartDate;    
    var a = x.split('-');
    if (isNaN(a[0]) && isNaN(a[1]) && isNaN(a[2])) {
      errorMessage += window.invalidStartDate + "<br/>";
    }
    else {
      var startDate = new Date(a[0], a[1] - 1, a[2]);
      if (startDate < getMinimumStudyDate()) {
        errorMessage += window.invalidStartDate + "<br/>";
      }
    }    
  }
  if (errorMessage != '') {    
    showErrorMessage(errorMessage);
    return false;
  }
  return true;
}

function inputValidation(inputValue) {
  var returnValue = true;
  if (inputValue) {
    var matches = inputValue.match(window.inputValidationPattern);
    if (matches) {
      if (matches.length > 0) {
        returnValue = false;
      }
    }
  }
  return returnValue;
}

function onSuccess(result) {
  if (result.Status !== null && result.Status === "OPEN_ACCESS_GRANTED") {
    $("#free-access-section").hide();
    $("#free-access-questionnaire").hide();
    hideValidationSummary();
    clearActionMessages();
    showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
  } else {
    $("#free-access-section").hide();
    hideValidationSummary();
    clearActionMessages();
    showErrorMessage(result.FrontEndActionMessageViewModel.Message);
  }
}

function getMinimumStudyDate() {
  var minimimDate = new Date();
  minimimDate.setFullYear(minimimDate.getFullYear() - 3);
  return new Date(minimimDate.setHours(0,0,0,0));
}