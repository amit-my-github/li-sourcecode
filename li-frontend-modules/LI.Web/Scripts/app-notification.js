var appNotification = {
  interval: null,
  serviceUrl: null,
  messageTimeout: 10000,
  firstInterval: 10000,
  afterInterval: 10 * 60 * 1000,
  init: function () {
    setTimeout(function () { appNotification.check(); appNotification.interval = setInterval(function () { appNotification.check() }, appNotification.afterInterval); }, appNotification.firstInterval);
  },
  check: function() {
    this.show();
  },
  clearInterval: function () {
    if (this.interval != null) {
      clearInterval(this.interval);
    }
  },
  show: function () {
    if (this.serviceUrl != null && this.serviceUrl !== "") {
      ajaxRequest("get", this.serviceUrl)
        .done(function (data) {
          if (data != null && data.length > 0) {
            for (var i = 0; i < data.length; i++) {
              appNotification.processMessage(data[0]);
            }
          }
          })
        .fail(function() {
          appNotification.clearInterval();
        });
    }
  },
  processMessage: function (message) {
    if (message != null) {
      switch (message.MessageType) {
        case "REDIRECT":
          customToastr.info(message.MessageText,
            null,
            {
              timeOut: this.messageTimeout,
              onclick: function() {
                if (message.RedirectUrl != null && message.RedirectUrl !== "") {
                  window.open(message.RedirectUrl, "_blank");
                }
              }
            });
          break;
        default:
          customToastr.info(message.MessageText,
            null,
            {
              timeOut: this.messageTimeout
            });
      }
    }
  }
};
