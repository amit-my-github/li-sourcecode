var countryLanguageCodes = ["fr-BE", "nl-BE"];
var countryLanguageCodesForJQueryPlugins = ["nl-BE"];

$(window).resize(function(){
  setOffCanvasPosition();
});
    
function setOffCanvasPosition() 
{
    var deviceWidth = document.body.clientWidth;
    if (deviceWidth < 767) {
      $(".left-menu").removeClass("offcanvas-start").addClass("offcanvas-end");      
      $(".offcanvas").attr("data-bs-backdrop","true");
    } else {
      $(".left-menu").removeClass("offcanvas-end").addClass("offcanvas-start");      
      $(".offcanvas").attr("data-bs-backdrop","false");
    }
}

function setGlobalDatePicker(){
    $.datepicker.setDefaults($.datepicker.regional[getLanguageCode("nl", "nl-NL", true)]);
}

function getLanguageCode(twoLetterIsoLanguageCode, languageCode, isForJqueryPlugins) {
  var languageCodes = isForJqueryPlugins ? countryLanguageCodesForJQueryPlugins : countryLanguageCodes;
  var code = twoLetterIsoLanguageCode;
  if (languageCodes.indexOf(languageCode) > -1) {
    code = languageCode.toLowerCase();
  }
  return code;
}