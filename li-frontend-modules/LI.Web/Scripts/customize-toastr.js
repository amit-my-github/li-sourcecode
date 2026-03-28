toastr.options = {
  "closeButton": false,
  "debug": false,
  "newestOnTop": false,
  "progressBar": true,
  "positionClass": "toast-top-right",
  "preventDuplicates": false,
  "onclick": null,
  "showDuration": "300",
  "hideDuration": "500",
  "timeOut": "5000",
  "extendedTimeOut": "1000",
  "showEasing": "swing",
  "hideEasing": "linear",
  "showMethod": "fadeIn",
  "hideMethod": "fadeOut"
}

var customToastr = {
  success: function (message, title, options) {
    window.toastr["success"](message, title, options);
  },
  warning: function (message, title, options) {
    window.toastr["warning"](message, title, options);
  },
  info: function (message, title, options) {
    window.toastr["info"](message, title, options);
  },
  error: function (message, title, options) {
    window.toastr["error"](message, title, options);
  }
};

