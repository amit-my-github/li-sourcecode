var autocompleteUserDepartmentServiceUrl = "";
var autocompleteUserFunctionAreaServiceUrl = "";
var changePasswordUrl = "";
var unBlockUser = "";
var apiSecretKeyUrl = "";

function datePickerBinding() {
  $("#txtContractStartDateFrom").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: 'dd-mm-yy',
    onClose: function () {
      $('#txtContractStartDateFrom').blur();
    }
  });
  $("#txtContractEndDateTo").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: 'dd-mm-yy',
    onClose: function () {
      $('#txtContractEndDateTo').blur();
    }
  });
}

function autocompleteUserDepartment() {
  var options;
  jQuery(function () {
    options = {
      serviceUrl: autocompleteUserDepartmentServiceUrl,
      deferRequestBy: 5, minChars: 2,
      //triggerSelectOnValidInput: false,
      isAllowEmptySearch: true,
      autoSelectFirst: true,
      onSelect: function (result) {
      }
    };
    $('#txtUserDeptmentAutocomplete').autocomplete(options);
  });
}



function autocompleteUserFunctionArea() {
  var options;
  jQuery(function () {
    options = {
      serviceUrl: autocompleteUserFunctionAreaServiceUrl,
      deferRequestBy: 5, minChars: 2,
      //triggerSelectOnValidInput: false,
      isAllowEmptySearch: true,
      autoSelectFirst: true,
      onSelect: function (result) {
      }
    };
    $('#txtUserFunctionAreaAutocomplete').autocomplete(options);

  });
}

function openChangePasswordLightBox() {
  displayLoader();
  var userDetailsViewModel = {
    UserId: $("#UserId").val(),
    FullName: $("#FullName").val()
  };
  openLightBox("lightboxPasswordGeneration", 0, window.changePasswordUrl, "", addRequestVerificationToken(JSON.stringify({ userDetailViewModel: userDetailsViewModel })));
}

function openUnBlockUserLightBox() {
  displayLoader();
  var userDetailsViewModel = {
    UserId: $("#UserId").val(),
    FullName: $("#FullName").val()
  };
  openLightBox("lightboxUnBlockUser", 0, window.unBlockUser, "", addRequestVerificationToken(JSON.stringify({ userDetailViewModel: userDetailsViewModel })));
}

function openApiSecretKeyLightBox() {
  displayLoader();
  var userDetailsViewModel = {
    FullName: $("#FullName").val()
  };
  openLightBox("lightboxApiSecretKey", 0, window.apiSecretKeyUrl, "", addRequestVerificationToken(JSON.stringify({ userDetailViewModel: userDetailsViewModel })));
}

function save() {
  $("#IsSaveNew").val(true);
}