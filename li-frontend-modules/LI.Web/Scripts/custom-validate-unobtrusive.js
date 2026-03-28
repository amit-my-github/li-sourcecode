/// <reference path="jquery-1.10.2.js" />
/// <reference path="jquery.validate.js" />
/// <reference path="jquery.validate.unobtrusive.js" />
 
if ($.validator && $.validator.unobtrusive) {
 
    $.validator.unobtrusive.adapters.addSingleVal("inputval", "pattern");
 
    $.validator.addMethod("inputval", function (inputValue, inputElement, pattern) {
        var returnValue = true;
        if (inputValue) {
          var matches = inputValue.match(pattern);
          if (matches) {
            if (matches.length > 0) {
              returnValue = false;
            }
          }
        }
        return returnValue;
    });
 
/* Fixed for the custom email message when use email input type. */
  $.validator.methods.email = function (value, element) {
    return this.optional(element) || true;
  };
}
