$(function () {
  customerSsoDetailVM.selectedpasswordGenerationOptions(window.ssopasswordGenerationOptions);
  ko.applyBindings(customerSsoDetailVM);
});
$('#btnBack').click(function () {
    window.location = window.redirectUrl;
});
var generateCompanySsoCodeUrl = "";

var customerSsoDetailVM = {
  companyId: ko.observable(),
  subscriptionType: ko.observable(''),
  ssoStatus: ko.observable(true),
  allowAutoAccountCreation: ko.observable(true),
  checkUserLimit: ko.observable(true),
  partnerIdPId: ko.observable(''),
  fullSsoUrl: ko.observable(''),
  serverDetailType: ko.observable(''),
  code: ko.observable(''),
  ipAddress: ko.observable(''),
  emailSuffix: ko.observable(''),
  validateEmailDomain:ko.observable(true),
  useAlternativeUserIdentification: ko.observable(false),
  customerEmailSuffixes: ko.observableArray([]),
  customerIps: ko.observableArray([]),
  isSsoEnabled: ko.observable(false),
  passwordGenerationOptions: ko.observableArray([]),
  customerSsoSetupOptions: ko.observableArray([]),
  selectedpasswordGenerationOptions: ko.observable(''),
  setupId: ko.observable(0),
  urlCode:ko.observable(''),
  CompanySsoConfiguration : ko.observable({}),
  saveCustomerIp: function () {
    var isValid = false;
    var inputValidationError = "input-validation-error";
    var ipAddress = $('#txt-ipaddress');
    ipAddress.removeClass(inputValidationError);
    $(".validation-summary-errors").remove();
    if (isIpAddressAlreadyExist(customerSsoDetailVM.ipAddress(), null)) {
      ipAddress.addClass(inputValidationError);
      showErrorMessage(window.ipExists);      
    }
    else if (ipAddress.val() == "") {
      ipAddress.addClass(inputValidationError);
      showErrorMessage(window.ipAddressRequired);      
    }
    else if (!inputValidation(ipAddress.val())) {
      ipAddress.addClass(inputValidationError);
      showErrorMessage(window.invalidInputErrorMessage);      
    }
    else {
      var ip = ipAddress.val();      
      if (ip != null) {
        if (ip.indexOf('/') >= 0) {
          var ipAddresses = ip.split('/');
          for (var i = 0; i < ipAddresses.length; i++) {
            var ipAdd = ipAddresses[i].match(window.ipRegex);
            if (ipAdd == null) {
              ipAddress.addClass(inputValidationError);
              showErrorMessage(window.invalidIpAddress);              
            } else {
              isValid = true;
              ipAddress.removeClass(inputValidationError);
              $(".validation-summary-errors").remove();
              clearActionMessages();
            }
          }
        } else {
          var ans = ip.match(window.ipRegex);
          if (ans == null) {
            ipAddress.addClass(inputValidationError);
            showErrorMessage(window.invalidIpAddress);            
          } else {
            isValid = true;
            ipAddress.removeClass(inputValidationError);
            $(".validation-summary-errors").remove();
            clearActionMessages();
          }
        }
      }
    }
        
    if (isValid) {
      var companyIp = {
        CompanyId: customerSsoDetailVM.companyId(),
        IpAddress: $('#txt-ipaddress').val()
      };
      checkIpAddressAlredyExists(companyIp, addIpAddressSuccessCallback, addIpAddressFailCallback);
    }
  },
  removeCustomerIp: function (selectedItem) {
    customerSsoDetailVM.customerIps.remove(function (item) {
      return item == selectedItem;
    });
  },
  saveEmailSuffix: function () {
    var isValid = false;
    var inputValidationError = "input-validation-error";
    var emailSuffix = $('#txt-email-suffix');
    emailSuffix.removeClass(inputValidationError);
    $(".validation-summary-errors").remove();
    if (isEmailSuffixAlreadyExist(customerSsoDetailVM.emailSuffix(), null)) {
      emailSuffix.addClass(inputValidationError);
      showErrorMessage(window.emailSuffixExists);
    }
    else if (emailSuffix.val() == "") {
      emailSuffix.addClass(inputValidationError);
      showErrorMessage(window.emailSuffixRequiredMessage);
    }
    else if (inputValidation(emailSuffix.val()) == false) {
      emailSuffix.addClass(inputValidationError);
      showErrorMessage(window.invalidInputErrorMessage);
    }
    else {
      var email = emailSuffix.val();
      if (email != null) {
        var ans = email.match(window.emailDomainRegex);
        if (ans == null) {
          emailSuffix.addClass(inputValidationError);
          showErrorMessage(window.invalidEmailSuffix);         
        } else {
          isValid = true;
        }
      }
    }
    
    if (isValid) {
      var emailSuffixModel = {
        CompanyId: customerSsoDetailVM.companyId(),
        EmailSuffix: $('#txt-email-suffix').val(),
      };
      checkEmailSuffixAlredyExists(emailSuffixModel, addEmailSuffixSuccessCallback, addEmailSuffixFailCallback);
    }
  },
  removeEmailSuffix: function (selectedItem) {
    customerSsoDetailVM.customerEmailSuffixes.remove(function (item) {
      return item == selectedItem;
    });
  },
  getApprovalOptions: function () {
    var vm = customerSsoDetailVM;
    if (vm.passwordGenerationOptions().length == 0) {
      for (var key in window.generationOptions) {
        if (window.generationOptions.hasOwnProperty(key)) {
          vm.passwordGenerationOptions.push({ Key: key, Value: window.generationOptions[key] });
        }
      }
    }
  },
  getSsosetupOptions: function () {
    var vm = customerSsoDetailVM;
    if (vm.customerSsoSetupOptions().length == 0) {
      for (var i = 0; i < window.ssoSetupOptions.length; i++)
      {
        vm.customerSsoSetupOptions.push(window.ssoSetupOptions[i]);
      }
    }
  }
};
customerSsoDetailVM.selectedpasswordGenerationOptions.subscribe(function () {
  var vm = customerSsoDetailVM;
  if (vm.passwordGenerationOptions().length == 0) {
    vm.getApprovalOptions();
  }
});
customerSsoDetailVM.setupId.subscribe(function () {
  var vm = customerSsoDetailVM;
  if (vm.customerSsoSetupOptions().length == 0) {
    vm.getSsosetupOptions();
  }
});
function checkIpAddressAlredyExists(companyIp, successCallback,failCallback) {
  $.ajax({
    type: 'POST',
    url: window.checkForIpAddressExists,
    cache: false,
    data: addRequestVerificationToken({ companyIp: companyIp }),
    headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
    dataType: 'json',
    success: function (result) {
      if (result.response == true) {
        failCallback();
      } else {
        successCallback(companyIp);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
      return false;
    }
  });
}
function addIpAddressSuccessCallback() {
  addIpAddress();
  var ipAddress = $('#txt-ipaddress');
  var inputValidationError = "input-validation-error";
  ipAddress.removeClass(inputValidationError);
  $(".validation-summary-errors").remove();
  clearActionMessages();
  customerSsoDetailVM.ipAddress('');
}
function addIpAddressFailCallback() {
  var ipAddress = $('#txt-ipaddress');
  ipAddress.addClass("input-validation-error");
  showErrorMessage(window.ipExists);
}
function checkEmailSuffixAlredyExists(emailSuffixModel, successCallback, failCallback) {
  $.ajax({
    type: 'POST',
    url: window.checkForEmailSuffixExists,
    cache: false,
    data: addRequestVerificationToken({ emailSuffix: emailSuffixModel }),
    headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
    dataType: 'json',
    success: function (result) {
      if (result.response == true) {
        failCallback();
      } else {
        successCallback(emailSuffixModel);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
      return false;
    }
  });
}
function addEmailSuffixSuccessCallback() {
  var emailSuffix = $('#txt-email-suffix');
  emailSuffix.removeClass("input-validation-error");
  $(".validation-summary-errors").remove();
  clearActionMessages();
  addEmailSuffix();
  customerSsoDetailVM.emailSuffix('');
}
function addEmailSuffixFailCallback() {
  var emailSuffix = $('#txt-email-suffix');
  emailSuffix.addClass("input-validation-error");
  showErrorMessage(window.emailSuffixExists);
}
function validateData() {
  var inputValidationError = "input-validation-error";
  var message = "";
  var isValid = true;
  var companyCode = $('#code');
  var customerIpAddress = $('#txt-ipaddress');
  var emailSuffix = $('#txt-email-suffix');
  var partnerIdPId = $('#partnerId-Pid');
  var fullSsoUrl = $('#full-sso-url');
  var ssofunctionalemail = $('#sso-functional-email');
  var ssotechnicalemail = $('#sso-technical-email');
  var urlCode = $('#urlCode');
  companyCode.removeClass(inputValidationError);
  customerIpAddress.removeClass(inputValidationError);
  emailSuffix.removeClass(inputValidationError);
  partnerIdPId.removeClass(inputValidationError);
  fullSsoUrl.removeClass(inputValidationError);
  $(".validation-summary-errors").remove();
  if (companyCode.val() == "" && $('#rb-sso').is(':checked')) {
    companyCode.addClass(inputValidationError);
    message += window.codeRequiredMessage;
    isValid = false;
  }
  if (urlCode.val() != '') {
    if (!validateUrlCode(urlCode.val())) {
      urlCode.addClass(inputValidationError);
      showErrorMessage(window.invalidUrlCode);
      return false;
    } else {
      urlCode.removeClass(inputValidationError);
    }
  }
  if (isValid && inputValidation(companyCode.val()) == false) {
    companyCode.addClass(inputValidationError);
    showErrorMessage(window.invalidInputErrorMessage);
    return false;
  }
  if ($('#rb-standard-ping-federate').is(":checked")) {
    if (isValid && partnerIdPId.val() == "" && $('#rb-sso').is(':checked')) {
      partnerIdPId.addClass(inputValidationError);
      message += window.partnerIdPIdRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(partnerIdPId.val()) == false) {
      partnerIdPId.addClass(inputValidationError);
      showErrorMessage(window.invalidInputErrorMessage);
      return false;
    }
  }
  if ($('#rb-custom-url').is(":checked")) {
    if (isValid && fullSsoUrl.val() == "" && $('#rb-sso').is(':checked')) {
      fullSsoUrl.addClass(inputValidationError);
      message += window.fullSsoUrlRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(fullSsoUrl.val()) == false) {
      fullSsoUrl.addClass(inputValidationError);
      showErrorMessage(window.invalidInputErrorMessage);
      return false;
    }
  }
  if (ssofunctionalemail.val() != '') {
    if (!validateEmail(ssofunctionalemail.val())) {
      ssofunctionalemail.addClass(inputValidationError);
      showErrorMessage(window.invalidEmail);
      return false;
    } else {
      ssofunctionalemail.removeClass(inputValidationError);
    }
  }
  if (ssotechnicalemail.val() != '') {
    if (!validateEmail(ssotechnicalemail.val())) {
      ssotechnicalemail.addClass(inputValidationError);
      showErrorMessage(window.invalidEmail);
      return false;
    }
  }
  var textboxs = $("input[id^='sso-'],textarea[id^='sso-']");
  var reg = /<(.|\n)*?>/g;
  for (var i = 0; i < textboxs.length; i++) {
    if (reg.test(textboxs[i].value) == true) {
      isValid = false;
      $("#" + textboxs[i].id).addClass(inputValidationError);
      showErrorMessage(window.htmlTagError);
    } else {
      $("#" + textboxs[i].id).removeClass(inputValidationError);
    }
  }
  if (message != "") {
    showErrorMessage(message);
  }
  return isValid;
}
function updateEmailSuffix(id) {
  var suffixIds = $(id).attr("id").split("-");
  var index = suffixIds[1];
  var emailSuffix = $("#email_t-" + index).val();
  var object = { EmailSuffix: emailSuffix, CompanyId: customerSsoDetailVM.companyId(), Index: index };
  if (emailSuffix == "") {
    $("#email_t-" + index).addClass("input-validation-error");
    showErrorMessage(window.emailSuffixRequiredMessage);
  } else {
    if (emailSuffix != null) {
      var ans = emailSuffix.match(window.emailDomainRegex);
      if (ans == null) {
        $("#email_t-" + index).addClass("input-validation-error");
        showErrorMessage(window.invalidEmailSuffix);
        return false;
      }
    }
    if (isEmailSuffixAlreadyExist(emailSuffix, index)) {
      $("#email_t-" + index).addClass("input-validation-error");
      var message = window.emailSuffixExists;
      showErrorMessage(message);
    } else {
      checkEmailSuffixAlredyExists(object, updateEmailSuffixCallback, addEmailSuffixFailCallback);
    }
  }
}
function updateCustomerIp(id) {
  var ipIds = $(id).attr("id").split("-");
  var index = ipIds[1];
  var ipAddress = $("#t-" + index).val();
  var inputValidationError = "input-validation-error";
  var isValid = false;
  var object = { IpAddress: ipAddress, CompanyId: customerSsoDetailVM.companyId(), Index: index };
    if (ipAddress == "") {
        $("#t-" + index).addClass("input-validation-error");
        showErrorMessage(window.ipAddressRequired);
    } else {
        if (ipAddress != null) {
            if (ipAddress.indexOf('/') >= 0) {
                var ipAddresses = ipAddress.split('/');
                for (var i = 0; i < ipAddresses.length; i++) {
                    var ipAdd = ipAddresses[i].match(window.ipRegex);
                    if (ipAdd == null) {
                        $("#t-" + index).addClass(inputValidationError);
                        showErrorMessage(window.invalidIpAddress);
                        return false;
                    } else {
                        isValid = true;
                        $("#t-" + index).removeClass(inputValidationError);
                        $(".validation-summary-errors").remove();
                        clearActionMessages();
                    }
                }
            } else {
                var ans = ipAddress.match(window.ipRegex);
                if (ans == null) {
                    $("#t-" + index).addClass(inputValidationError);
                    showErrorMessage(window.invalidIpAddress);
                    return false;
                } else {
                    isValid = true;
                    $("#t-" + index).removeClass(inputValidationError);
                    $(".validation-summary-errors").remove();
                    clearActionMessages();
                }
            }
        }
    }
    if (isValid) {
        if (isIpAddressAlreadyExist(ipAddress, index)) {
            $("#t-" + index).addClass("input-validation-error");
            var message = window.ipExists;
            showErrorMessage(message);
        } else {
            checkIpAddressAlredyExists(object, updateIpAddressCallback, addIpAddressFailCallback);
        }
}
}
function updateIpAddressCallback(companyIp) {
  var txtipAddress = $('#txt-ipaddress');
  customerSsoDetailVM.customerIps.splice(companyIp.Index, 1); //delete
  customerSsoDetailVM.customerIps.splice(companyIp.Index, 0, companyIp); //add
  $("#t-" + companyIp.Index).hide();
  $("#l-" + companyIp.Index).show();
  $("#u-" + companyIp.Index).hide();
  $("#e-" + companyIp.Index).show();
  $("#c-" + companyIp.Index).hide();
  txtipAddress.removeClass("input-validation-error");
  $(".validation-summary-errors").remove();
  clearActionMessages();
}
function updateEmailSuffixCallback(emailSuffixModel) {
  var txtEmailSuffix = $('#txt-email-suffix');
  customerSsoDetailVM.customerEmailSuffixes.splice(emailSuffixModel.Index, 1); //delete
  customerSsoDetailVM.customerEmailSuffixes.splice(emailSuffixModel.Index, 0, emailSuffixModel); //add
  $("#email_t-" + emailSuffixModel.Index).hide();
  $("#email_l-" + emailSuffixModel.Index).show();
  $("#email_u-" + emailSuffixModel.Index).hide();
  $("#email_e-" + emailSuffixModel.Index).show();
  $("#email_c-" + emailSuffixModel.Index).hide();
  txtEmailSuffix.removeClass("input-validation-error");
  $(".validation-summary-errors").remove();
  clearActionMessages();
}
function cancelCustomerIp(id) {
  var ipIds = $(id).attr("id").split("-");
  var index = ipIds[1];
  $("#t-" + index).hide();
  $("#l-" + index).show();
  $("#u-" + index).hide();
  $("#e-" + index).show();
  $("#c-" + index).hide();
}
function cancelEmailSuffix(id) {
  var suffixIds = $(id).attr("id").split("-");
  var index = suffixIds[1];
  $("#email_t-" + index).hide();
  $("#email_l-" + index).show();
  $("#email_u-" + index).hide();
  $("#email_e-" + index).show();
  $("#email_c-" + index).hide();
}
function editCustomerIp(id) {
  var ipIds = $(id).attr("id").split("-");
  var index = ipIds[1];
  $("#t-" + index).show();
  $("#t-" + index).val(customerSsoDetailVM.customerIps()[index].IpAddress);
  $("#l-" + index).hide();
  $("#u-" + index).show();
  $("#e-" + index).hide();
  $("#c-" + index).show();
}
function editEmailSuffix(id) {
  var suffixIds = $(id).attr("id").split("-");
  var index = suffixIds[1];
  $("#email_t-" + index).show();
  $("#email_t-" + index).val(customerSsoDetailVM.customerEmailSuffixes()[index].EmailSuffix);
  $("#email_l-" + index).hide();
  $("#email_u-" + index).show();
  $("#email_e-" + index).hide();
  $("#email_c-" + index).show();
}
function isIpAddressAlreadyExist(ipAddress, index) {
  var isExist = false;
  if (ipAddress != '') {
    var listIndex = -1;
    var ipAddressList = $.grep(customerSsoDetailVM.customerIps(), function (ip) {
      if (index != null) {
        listIndex++;
        return ip.IpAddress == ipAddress && index != listIndex;
      } else {
        return ip.IpAddress == ipAddress;
      }
    });
    if (ipAddressList != null && ipAddressList.length > 0) {
      isExist = true;
    }
  }
  return isExist;
}
function isEmailSuffixAlreadyExist(emailSuffix, index) {
  var isExist = false;
  if (emailSuffix != '') {
    var listIndex = -1;
    var emailSuffixList = $.grep(customerSsoDetailVM.customerEmailSuffixes(), function (email) {
      if (index != null) {
        listIndex++;
        return email.EmailSuffix == emailSuffix && index != listIndex;
      } else {
        return email.EmailSuffix == emailSuffix;
      }
    });
    if (emailSuffixList != null && emailSuffixList.length > 0) {
      isExist = true;
    }
  }
  return isExist;
}
function openCustomerSsoDetailPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}
function saveCustomerSso() {
  $("#errorActionMessageBar").hide();
  if (validateData()) {
    var saveCompanySsoViewModel = {
      CompanyId: customerSsoDetailVM.companyId(),
      SubscriptionType: customerSsoDetailVM.subscriptionType(),
      SsoStatus: $("#rb-live").is(":checked"),
      AllowAutoAccountCreation: $("#rb-allowed").is(":checked"),
      ValidateEmailDomain: customerSsoDetailVM.validateEmailDomain(),
      CheckUserLimit: $("#rb-sso-control").is(":checked"),
      PartnerIdPId: customerSsoDetailVM.partnerIdPId(),
      FullSsoUrl: customerSsoDetailVM.fullSsoUrl(),
      ServerDetailType: customerSsoDetailVM.serverDetailType(),
      Code: customerSsoDetailVM.code(),
      UseAlternativeUserIdentification: customerSsoDetailVM.useAlternativeUserIdentification(),
      CompanyEmailSuffixes: customerSsoDetailVM.customerEmailSuffixes(),
      CompanyIps: customerSsoDetailVM.customerIps(),
      SsoPasswordGeneration: $('#password-Generation-Options').val().toString(),
      UrlCode : customerSsoDetailVM.urlCode(),
      CustomerSsoConfiguration: customerSsoDetailVM.CompanySsoConfiguration()
    };
    saveCompanySsoViewModel.CustomerSsoConfiguration.SetupId = customerSsoDetailVM.setupId();
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.saveCustomerSsoUrl,
      cache: false,
      data: addRequestVerificationToken(saveCompanySsoViewModel),
      headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
      dataType: 'json',
      success: function (result) {
        showErrorMessage(result.response);
        if (result.response == window.SuccessMessage) {
          showSuccessMessage(result.response);
          hideLoader();
          window.scrollTo(0, $("#top-content").top);          
        } else {
          hideLoader();
          $("#show-error").show();
          var message = result.response;
          showErrorMessage(message);
          hideLoader();          
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
  return false;
}
function validateEmail(email) {
  return email.match(window.customerEmailRegex) != null;
}
function validateUrlCode(urlCode) {
  var re = /^[a-zA-Z0-9]*$/;
  return re.test(urlCode);
}
function addIpAddress() {
  var ipAddress = $('#ip-address');
  var inputValidaionError = "input-validation-error";
  if (ipAddress.val() == "") {
    ipAddress.addClass(inputValidaionError);
    showErrorMessage(window.ipAddressRequired);
  }
  else {
    customerSsoDetailVM.customerIps.push({ CompanyId: customerSsoDetailVM.companyId(), IpAddress: customerSsoDetailVM.ipAddress() });
    ipAddress.removeClass("input-validation-error");
    $(".validation-summary-errors").remove();
    clearActionMessages();
  }
}
function addEmailSuffix() {
  var emailSuffix = $('#txt-email-suffix');
  var inputValidaionError = "input-validation-error";
  if (emailSuffix.val() == "") {
    emailSuffix.addClass(inputValidaionError);
    showErrorMessage(window.emailSuffixRequiredMessage);
  }
  else {
    customerSsoDetailVM.customerEmailSuffixes.push({ CompanyId: customerSsoDetailVM.companyId(), EmailSuffix: customerSsoDetailVM.emailSuffix() });
    emailSuffix.removeClass("input-validation-error");
    $(".validation-summary-errors").remove();
    clearActionMessages();
  }
}
customerSsoDetailVM.useAlternativeUserIdentification.subscribe(function (newValue) {
  if (newValue) {
    $('#div-validate-emaildomain').show();
    customerSsoDetailVM.validateEmailDomain(true);
  } else if(newValue == false) {
    customerSsoDetailVM.validateEmailDomain(false);
    $('#div-validate-emaildomain').hide();
  }
});
customerSsoDetailVM.serverDetailType.subscribe(function (newValue) {
  if (newValue == "STANDARD") {
    $("#server-detail-type").show();
    $("#div-full-sso-url").hide();
  }
  else if (newValue == "CUSTOM") {
    $("#server-detail-type").hide();
    $("#div-full-sso-url").show();
  }
});
customerSsoDetailVM.subscriptionType.subscribe(function (newValue) {
  if (newValue == 'R') {
    $("#sso-recognition-container-block :input").prop("disabled", true);
    customerSsoDetailVM.isSsoEnabled(false);
    $(".action-button > a").addClass("removelink");
    $("#sso-recognition-container-block").addClass("noaccess");
    $('[data-companyssotype=others]').addClass("noaccess");
    $(".add-icon").addClass("removelink");
    $('[data-companyssotype=others]').prop("disabled", true);
    $("#divactiveform :input").prop("disabled", true);
    $("#divactiveform :input").addClass("noaccess");
    $("#full-sso-url :input").addClass("noaccess");
    $("#code").prop("disabled", true);
    $("#code").addClass("noaccess");
    $("#btnCustomerSsoCompanyCode").prop("disabled", true);
    $("#btnCustomerSsoCompanyCode").addClass("noaccess");
  }
  if (newValue != 'R') {
    $('[data-companyssotype=others]').prop("disabled", false);
    $("#sso-recognition-container-block :input").prop("disabled", false);
    customerSsoDetailVM.isSsoEnabled(true);
    $("#sso-recognition-container-block").removeClass("noaccess");
    $(".action-button > a").removeClass("removelink");
    $('[data-companyssotype=others]').removeClass("noaccess");
    $(".add-icon").removeClass("removelink");
    $("#divactiveform :input").prop("disabled", false);
    $("#divactiveform :input").removeClass("noaccess");
    $("#full-sso-url :input").removeClass("noaccess");
    $("#code").prop("disabled", false);
    $("#code").removeClass("noaccess");
    $("#btnCustomerSsoCompanyCode").prop("disabled", false);
    $("#btnCustomerSsoCompanyCode").removeClass("noaccess");
    if ($('#rb-password-notallowed').is(':checked')) {
      $("#rb-sso-user").removeClass("noaccess");
      $("#rb-sso-company").removeClass("noaccess");
      $("#rb-sso-user").prop('disabled', true);
      $("#rb-sso-company").prop('disabled', true);
    }
  }
});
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

function generateSsoCompanyCode() {
  $.ajax({
    type: 'POST',
    url: window.generateCompanySsoCodeUrl,
    cache: false,
    dataType: "json",
    async: false,
    success: function (response) {
      if (response !== null && response !== "" ) {
        customerSsoDetailVM.code(response);
      } 
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
      return false;
    }
  });
}