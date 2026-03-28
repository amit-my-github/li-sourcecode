//THis script prevent multiple form submition while clicking input button and link more then one time
//Add css class="prevent_doubleclick" or "prevent_doubleclick_nopg" in  input button/link to prevent multiple click while submiting, "prevent_doubleclick_nopg" not show progress indicator
//This script must be placed at end of page (e.g before </body> tag)
//"applicationBasePath" must assigned in master page
var loaderDivID = "divSubmitProgress";
var loaderTimeOut = 30;
$(document).on('click', 'input[type="submit"], button[type="submit"], input[type="image"], a', function (e) {
  if ($(e.target).is(':disabled') == false) {
    if ($(e.target).hasClass('prevent_doubleclick') || $(e.target).hasClass('prevent_doubleclick_nopg')) {

      //Not prevent clicking on submit form, until form is not valid - send back to page
      if (typeof $(e.target).attr("type") != "undefined" && $(e.target).attr("type").toLowerCase() == "submit" && $(e.target).closest("form").length > 0 && !$(e.target).closest("form").valid()) {
        return true;
      }

      if (!$(e.target).hasClass('clicked_ones')) {
        $(e.target).addClass('clicked_ones');
        if ($(e.target).hasClass('prevent_doubleclick')) {
          var topPosDiv = $(e.target).offset().top - 3;
          var leftPosDiv = $(e.target).offset().left + 10;
          if ($('#' + loaderDivID).length > 0) {
            $('#' + loaderDivID).css('top', topPosDiv + 'px');
            $('#' + loaderDivID).css('left', leftPosDiv + 'px');
            window.setTimeout(function () { $('#' + loaderDivID).show(); }, loaderTimeOut);
          } else {
            renderProgDiv(topPosDiv, leftPosDiv);
            window.setTimeout(function () { $('#' + loaderDivID).show(); }, loaderTimeOut);
          }
        }
      } else {
        setTimeout(function () {
          //release lock after defined time
          if ($(e.target).hasClass('clicked_ones')) {
            $(e.target).removeClass('clicked_ones');
          }
        }, 180000);
        return false;
      }
    }
  }
  return true;
});

function hideSubmitProgressIndicator() {
  if ($('#' + loaderDivID).length > 0) {
    window.setTimeout(function () { $('#' + loaderDivID).hide(); }, loaderTimeOut+5);
  }
}

$(document).ready(function () {
    renderProgDiv(0,0);
});

function renderProgDiv(top, left) {
  var divp = $("<div>").attr("id", loaderDivID);
  divp.attr("style", "position: absolute; z-index:9999999;");
  divp.css('top', top + 'px');
  divp.css('left', left + 'px');
  divp.css("display", "none");
  divp.append('<img src="' + window.applicationBasePath + 'Content/Images/ajax_loader.gif" width="31px" height="31px" alt="" />');
  $("body").append(divp);
}