var previewColorSelectionUrl;
$(document).ready(function () {
  applyColorPicker();
  $(".page-navigation #submenu-general").parent().addClass("active bg-primary-active");
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
  $('[type="submit"]').on('click', function () {
    if (!$('#divcompany').hasClass('active')) {
      $('#divcompany').addClass('active');
    }
    if (!$('#divcontactperson').hasClass('active')) {
      $('#divcontactperson').addClass('active');
    }
    if (!$('#divsiteconfiguration').hasClass('active')) {
      $('#divsiteconfiguration').addClass('active');
    }
    if (!$('#divCompanySettingHelpDesk').hasClass('active')) {
      $('#divCompanySettingHelpDesk').addClass('active');
    }
    if (!$('#companysetting-opties').hasClass('active')) {
      $('#companysetting-opties').addClass('active');
    }
    if (!$('#divcompanylogo').hasClass('active')) {
      $('#divcompanylogo').addClass('active');
    }
    if (!$("#HelpdeskAvailable").is(":checked")) {
      $("#HelpdeskEmail").val("");
      $("#CompanySettingTextOnFeedbackPage").val("");
    }
  });
  if ($('#ColorBox .input_text') != '') {
      for (var i = 0; i < $('#ColorBox .input_text').length; i++) {
          var index = $('#ColorBox .input_text')[i].id.split("_")[1];
          if ($('#theme-color_' + index).val() != '') {
              $('#selected-theme-color_' + index).css('backgroundColor', $('#theme-color_' + index).val());
          }
          if ($('#secondary-theme-color_' + index).val() != '') {
              $('#selected-secondary-theme-color_' + index).css('backgroundColor', $('#secondary-theme-color_' + index).val());
          }
          if ($('#secondary-fore-color_' + index).val() != '') {
            $('#selected-secondary-fore-color_' + index).css('backgroundColor', $('#secondary-fore-color_' + index).val());
          }
      }
  }
});

$("#ColorBox .input_text").on('keyup change', function () {
    var index = $(this).attr('id').split("_")[1];
    if ($('#theme-color_' + index).val() != '') {
        if (this.id == ('theme-color_' + index)) {
            applyThemeColor(this.id, '#selected-theme-color_' + index);
        } 
    } else {
        $('#selected-theme-color_' + index).hide();
    }
    if ($('#secondary-theme-color_' + index).val() != '') {
        if (this.id == ('secondary-theme-color_' + index)) {
            applyThemeColor(this.id, '#selected-secondary-theme-color_' + index);
        } 
    }else {
        $('#selected-secondary-theme-color_' + index).hide();
    }
    if ($('#secondary-fore-color_' + index).val() != '') {
      if (this.id == ('secondary-fore-color_' + index)) {
        applyThemeColor(this.id, '#selected-secondary-fore-color_' + index);
      }
    } else {
      $('#selected-secondary-fore-color_' + index).hide();
    }
});

function applyThemeColor(id, selectedColorCategory) {
    if (($('#' + id).val().length == window.colorCodeMaximumLength) && colorCodeInputValidation($('#' + id).val())) {
        $(selectedColorCategory).css('backgroundColor', $('#' + id).val());
        $(selectedColorCategory).show();
        $('#' + id).removeClass("input-validation-error");
    } else {
        $('#' + id).addClass("input-validation-error");
        $(selectedColorCategory).hide();
    }
}

function cancelCompanySetting() {
  window.location.href = window.defaultCompanySetting;
}
function applyColorPicker() {
    $('#ColorBox .input_text').ColorPicker({
        onSubmit: function (hsb, hex, rgb, el) {
      $(el).val('#' + hex);
      $(el).ColorPickerHide();
      var index = $(el).attr('id').split("_")[1];
      var primaryThemeColor = $('#selected-theme-color_' + index);
      var secondaryThemeColor = $('#selected-secondary-theme-color_' + index);
      var secondaryThemeForeColor = $('#selected-secondary-fore-color_' + index);
      if ($('#theme-color_' + index).val() != '') {
          primaryThemeColor.css('backgroundColor', $('#theme-color_' + index).val());
          primaryThemeColor.show();
      }
      if ($('#secondary-theme-color_' + index).val() != '') {
          secondaryThemeColor.css('backgroundColor', $('#secondary-theme-color_' + index).val());
          secondaryThemeColor.show();
      }
      if ($('#secondary-fore-color_' + index).val() != '') {
        secondaryThemeForeColor.css('backgroundColor', $('#secondary-fore-color_' + index).val());
        secondaryThemeForeColor.show();
      }
    }
  });
}
function checkHelpDeskAvailable(val) {
  if (val.checked == false) {
    $("#HelpdeskEmail").val("");
    $("#CompanySettingTextOnFeedbackPage").val("");
  }
}
function deleteCompanyLogo(id) {
  var logoId = $(id).attr("id").split("_");
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.deleteCompanyLogoUrl,
    data: addRequestVerificationToken({ subSiteId: logoId[1] }),
    dataType: 'json',
    success: function () {
      $("#delete-company-logo_" + logoId[1]).hide();
      $("#delete-company-logo-message_" + logoId[1]).hide();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function loadPreviewColorSelection(subSiteId) {
  var previewColorSelectionViewModel = { PrimaryColor: $("#theme-color_" + subSiteId).val(), SecondaryColor: $("#secondary-theme-color_" + subSiteId).val(), SecondaryForeColor: $("#secondary-fore-color_" + subSiteId).val(), subSiteId: subSiteId }
  openLightBox("preview", 520, window.previewColorSelectionUrl, "", addRequestVerificationToken(JSON.stringify({ previewColorSelectionViewModel: previewColorSelectionViewModel })));
}