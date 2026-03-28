;(function($) {
  if (!$.winFocus) {
    $.extend({
      winFocus: function() {
        var methods = [];
        for (x in arguments) {
          if (typeof arguments[x] === "function") {
            methods.push(arguments[x]);
          }
        }
        if (methods) {
          if (methods.length === 1) {
            $.winFocus.methods.blur = methods[0];
          } else {
            $.winFocus.methods.blur = methods[0];
            $.winFocus.methods.focus = methods[1];
          }
        }
        if (!$.winFocus.props.init) {
          $.winFocus.init();
        }
      }
    });
    $.winFocus.init = function() {
      $.winFocus.props.init = true;
      $.winFocus.reset();

      var notIE = document.documentMode === undefined;
      var isChromium = window.chrome;
      var isSafari = /^((?!chrome|android).)*safari/i.test(navigator.userAgent);
      if (notIE && !isChromium && !isSafari) {
        // checks for Firefox and other NON IE Chrome versions
        $(window).on("focusin", function() {
          setTimeout(function() {
            $.winFocus.methods.onChange("focus");
          }, 300);
        }).on("focusout", function() {
          $.winFocus.methods.onChange("blur");
        });
      } else {
        // checks for IE and Chromium versions
        if (window.addEventListener) {
          // bind focus event
          window.addEventListener("focus", function(event) {
            if (!isSafari || (isSafari && !$.winFocus.props.focusTriggered)) {
              $.winFocus.props.focusTriggered = true;
              setTimeout(function() {
                $.winFocus.methods.onChange("focus");
              }, 300);
            }
            setTimeout(function() {
              $.winFocus.props.focusTriggered = false;
            }, 300);
          }, false);

          // bind blur event
          window.addEventListener("blur", function(event) {
            $.winFocus.props.focusTriggered = false;
            $.winFocus.methods.onChange("blur");
          }, false);
        } else {
          // bind focus event
          window.attachEvent("focus", function(event) {
            setTimeout(function() {
              $.winFocus.methods.onChange("focus");
            }, 300);
          });
          // bind focus event
          window.attachEvent("blur", function(event) {
            $.winFocus.methods.onChange("blur");
          });
        }
      }
    };
    $.winFocus.methods = {
      blur: function() {},
      focus: function() {},
      onChange: function(e) {
        if (e === "focus" && $.winFocus.props.initBlur) {
          //console.log("Window focus");
          $.winFocus.methods.focus.apply($.winFocus);
          $.winFocus.props.initBlur = false;
        }
        if (e === "blur") {
          //console.log("Window blur");
          $.winFocus.props.initBlur = true;
          $.winFocus.methods.blur.apply($.winFocus);
        }
      }
    };
    $.winFocus.reset = function() {
      $.winFocus.props.focusTriggered = false;
      $.winFocus.props.initBlur = false;
    };
    $.winFocus.props = { init: false, focusTriggered: false, initBlur: false };
  }
})(jQuery);