function copyToClipboard() {
  var successMessage = "";
  var failureMessage = "";
  var notSupportedMessage = "";
  this.setSuccessMessage = function (message) {
    successMessage = message;
  };
  this.setFailureMessage = function (message) {
    failureMessage = message;
  };
  this.setNotSupportedMessage = function (message) {
    notSupportedMessage = message;
  };
  this.copyText = function (text) {
    if (navigator.clipboard != undefined) {
      navigator.clipboard.writeText(text).then(function () {
        customToastr.success(successMessage);
      }, function () {
        customToastr.warning(failureMessage);
      });
    }
    else {
      customToastr.warning(notSupportedMessage);
    }
  };
}