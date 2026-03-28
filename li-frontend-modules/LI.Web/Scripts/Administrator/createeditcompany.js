var previewColorSelectionUrl;
$(document).ready(function () {
  applyColorPicker();
  $("#top-navigation .customers").parent().addClass("active");
  $(".page-navigation #submenu-general").parent().addClass("active bg-primary-active");

  $(".left-mob-display a").removeClass("active");
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });

  $(".left-mob-display a").click(function () {
    $(".left-mob-display a").toggleClass("active");
    $(".data-content").toggleClass("active");
    $(".black-fly").show();
  });
  $("a.mobile-close-btn").click(function () {
    $(".data-content").removeClass("active");
    $(".black-fly").hide();
  });
  datePickerBinding();

  $("#btnBack").click(function () {
    window.location = window.companylistUrl;
  });

  $("#Name").blur(function () {
    $("#Name").val($.trim($("#Name").val()));
  });

  $('[type="submit"]').on('click', function () {
    if (!$('#divcustomerdetail').hasClass('active')) {
      $('#divcustomerdetail').addClass('active');
    }
    if (!$('#divcontractdetail').hasClass('active')) {
      $('#divcontractdetail').addClass('active');
    }
    if (!$('#divsubsitedetail').hasClass('active')) {
      $('#divsubsitedetail').addClass('active');
    }
    if (!$('#divcompanylogo').hasClass('active')) {
      $('#divcompanylogo').addClass('active');
    }
    if (!$('#divpublisher').hasClass('active')) {
      $('#divpublisher').addClass('active');
    }
    if (!$('#divhelpdesk').hasClass('active')) {
      $('#divhelpdesk').addClass('active');
    }
    if (!$('#divcompanyoption').hasClass('active')) {
      $('#divcompanyoption').addClass('active');
    }

  });
  $('#Name').focus();
  if ($('#ColorBox .textbox') != '') {
    for (var i = 0; i < $('#ColorBox .textbox').length; i++) {
      var index = $('#ColorBox .textbox')[i].id.split("_")[1];
      if ($('#txtThemeColor_' + index).val() != '') {
        $('#selected-theme-color_' + index).css('backgroundColor', $('#txtThemeColor_' + index).val());
      }
      if ($('#txtSecondaryThemeColor_' + index).val() != '') {
        $('#selected-secondary-theme-color_' + index).css('backgroundColor', $('#txtSecondaryThemeColor_' + index).val());
      }
      if ($('#secondary-fore-color_' + index).val() != '') {
        $('#selected-secondary-fore-color_' + index).css('backgroundColor', $('#secondary-fore-color_' + index).val());
      }
    }
  }
});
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
$("#ColorBox .textbox").on('keyup change', function () {
  var index = $(this).attr('id').split("_")[1];
  if ($('#txtThemeColor_' + index).val() != '') {
    if (this.id == ('txtThemeColor_' + index)) {
      applyThemeColor(this.id, '#selected-theme-color_' + index);
    }
  } else {
    $('#selected-theme-color_' + index).hide();
  }
  if ($('#txtSecondaryThemeColor_' + index).val() != '') {
    if (this.id == ('txtSecondaryThemeColor_' + index)) {
      applyThemeColor(this.id, '#selected-secondary-theme-color_' + index);
    }
  } else {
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
    $('#' + id).removeClass("input-validation-error");
    $(selectedColorCategory).show();
  } else {
    $('#' + id).addClass("input-validation-error");
    $(selectedColorCategory).hide();
  }
}

function applyColorPicker() {
  $('#ColorBox .textbox').ColorPicker({
    onSubmit: function (hsb, hex, rgb, el) {
      $(el).val('#' + hex);
      $(el).ColorPickerHide();
      var index = $(el).attr('id').split("_")[1];
      var primaryThemeColor = $('#selected-theme-color_' + index);
      var secondaryThemeColor = $('#selected-secondary-theme-color_' + index);
      var secondaryThemeForeColor = $('#selected-secondary-fore-color_' + index);
      if ($('#txtThemeColor_' + index).val() != '') {
        primaryThemeColor.css('backgroundColor', $('#txtThemeColor_' + index).val());
        primaryThemeColor.show();
      }
      if ($('#txtSecondaryThemeColor_' + index).val() != '') {
        secondaryThemeColor.css('backgroundColor', $('#txtSecondaryThemeColor_' + index).val());
        secondaryThemeColor.show();
      }
      if ($('#secondary-fore-color_' + index).val() != '') {
        secondaryThemeForeColor.css('backgroundColor', $('#secondary-fore-color_' + index).val());
        secondaryThemeForeColor.show();
      }

    }
  });
}

function deleteCompanyLogo(id) {
  var logoId = $(id).attr("id").split("_");
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.deleteCompanyLogoUrl,
    data: addRequestVerificationToken({ id: $("#Id").val(), subSiteId: logoId[1] }),
    dataType: 'json',
    success: function () {
      $("#delete-company-logo_" + logoId[1]).hide();
      $("#delete-company-logo-message_" + logoId[1]).hide();
      $("#view-company-logo_" + logoId[1]).hide();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function checkSiteConfiguration(val) {
  if (val.checked == false) {
    $("#txtThemeColor_" + val.id).attr("disabled", "disabled");
    $("#txtSecondaryThemeColor_" + val.id).attr("disabled", "disabled");
    $("#secondary-fore-color_" + val.id).attr("disabled", "disabled");
    $("#file_" + val.id).attr("disabled", "disabled");
  } else {
    $("#txtThemeColor_" + val.id).removeAttr("disabled");
    $("#txtSecondaryThemeColor_" + val.id).removeAttr("disabled");
    $("#secondary-fore-color_" + val.id).removeAttr("disabled");
    $("#file_" + val.id).removeAttr("disabled", "disabled");
  }
}

function checkPublisher(val) {
  if (val.checked == false) {
    $("#ddlPublisher").attr("disabled", "disabled");
    $("#IsAllowAccessToPublisherSubscriptionApi").attr("checked", false);
    $("#IsAllowAccessToPublisherSubscriptionApi").attr("disabled", "disabled");
    $("#txtWhitelistedIpAddressForPublisherSubscriptionApi").attr("disabled", "disabled");
    $("#billingMethod").attr("disabled", "disabled");
    $("#metadataDeliveryFormat").attr("disabled", "disabled");
    $("#billingEmailAddress").attr("disabled", "disabled");
    $("#AllowAccessOfSourceUsageReportToPublisherAdmin").attr("checked", false);
    $("#AllowAccessOfSourceUsageReportToPublisherAdmin").attr("disabled", "disabled")
    $("#AllowPublisherToIncludeBookInAcademicBookshop").attr("checked", false);
    $("#AllowPublisherToIncludeBookInAcademicBookshop").attr("disabled", "disabled");
  } else {
    $("#ddlPublisher").removeAttr("disabled");
    $("#IsAllowAccessToPublisherSubscriptionApi").removeAttr("disabled");
    $("#billingMethod").removeAttr("disabled");
    $("#metadataDeliveryFormat").removeAttr("disabled");
    $("#billingEmailAddress").removeAttr("disabled");
    $("#AllowAccessOfSourceUsageReportToPublisherAdmin").removeAttr("disabled");
    $("#AllowPublisherToIncludeBookInAcademicBookshop").removeAttr("disabled");
  }
}

function checkHelpdesk(val) {
  if (val.checked == false) {
    $('#txtHelpdeskEmailAddress').val('');
    $('#txtHelpdeskEmailFeedbackText').val('');
    $("#txtHelpdeskEmailAddress").attr("disabled", "disabled");
    $("#txtHelpdeskEmailFeedbackText").attr("disabled", "disabled");
    $("#sendSimpleTextEmail").attr("checked", false).attr("disabled", "disabled");
  } else {
    $("#txtHelpdeskEmailAddress").removeAttr("disabled");
    $("#txtHelpdeskEmailFeedbackText").removeAttr("disabled");
    $("#sendSimpleTextEmail").removeAttr("disabled");
  }
}

function checkPilot(val) {
  if (val.value === "") {
    $("#chkSendUserMailsForPilot").attr("checked", false);
    $("#chkSendUserMailsForPilot").attr("disabled", "disabled");
    $("#txtSendUserMailsAfterDays").attr("disabled", "disabled");
    $("#txtSendUserMailsAfterDays").val('');
  } else {
    $("#chkSendUserMailsForPilot").removeAttr("disabled");
  }
}

function checkSendUserMailsForPilot(val) {
  if (val.checked == false) {
    $("#txtSendUserMailsAfterDays").attr("disabled", "disabled");
  } else {
    $("#txtSendUserMailsAfterDays").removeAttr("disabled");
  }
}

function checkAllowSelfService(val) {
  if (val.checked == false) {
    $("#txtSelfServiceEmailSuffixes").attr("disabled", "disabled");
  } else {
    $("#txtSelfServiceEmailSuffixes").removeAttr("disabled");
  }
}

function checkAllowAccessToPublisherSubscriptionApi(val) {
  if (val.checked == false) {
    $("#txtWhitelistedIpAddressForPublisherSubscriptionApi").attr("disabled", "disabled");
  } else {
    $("#txtWhitelistedIpAddressForPublisherSubscriptionApi").removeAttr("disabled");
  }
}

function loadPreviewColorSelection(subSiteId) {
  var previewColorSelectionViewModel = { PrimaryColor: $("#txtThemeColor_" + subSiteId).val(), SecondaryColor: $("#txtSecondaryThemeColor_" + subSiteId).val(), SecondaryForeColor: $("#secondary-fore-color_" + subSiteId).val(), SubSiteId: subSiteId }
  openLightBox("preview", 520, window.previewColorSelectionUrl, "", addRequestVerificationToken(JSON.stringify({ previewColorSelectionViewModel: previewColorSelectionViewModel })));
}

function openDialog(lightBoxId, lightBoxWidth) {
  var dlgWidth = 450;
  if (lightBoxWidth != "" && typeof (lightBoxWidth) != "undefined") {
    dlgWidth = lightBoxWidth;
  }
  if (lightBoxWidth > 0) {
    if (!isMobileView()) {
      $("#" + lightBoxId).width(dlgWidth);
    }
  }
  $("#" + lightBoxId).show();
  $("#fade").show();
  // Enable client side validation
  $.validator.unobtrusive.parse($("#" + lightBoxId));
  // Setup the ajax submit logic
  wireUpForm(lightBoxId);
  var wH = $(window).height();
  var lH = $("#" + lightBoxId).height();
  var scrollTop = $(window).scrollTop();
  var lTop;
  lTop = scrollTop;
  $("#" + lightBoxId).css("top", lTop);
  if (wH >= lH) {
    lTop = ($(window).height() / 2 - $("#" + lightBoxId).height() / 2 + scrollTop);
    $("#" + lightBoxId).css("top", lTop);
  } else if (wH < scrollTop) {
    $("#" + lightBoxId).css("top", lTop);
  }
  if (!isMobileView()) {
    $("#" + lightBoxId).css("left", ($(window).width() / 2 - $("#" + lightBoxId).width() / 2));
  }
  hideLoader();
}

function checkNpsDashboard() {
  if ($("#CompanyOptions_IsInternalCompany").prop("checked")) {
    $("#CompanyOptions_EnableNpsDashboard").attr("checked", false);
    $("#CompanyOptions_EnableNpsDashboard").attr("disabled", "disabled");
  } else {
    $("#CompanyOptions_EnableNpsDashboard").removeAttr("disabled");
  }
}

function checkAccessToLibraryCatalog(val) {
  if (val.checked == false) {
    $("#CompanyOptions_IsAllowToBorrowLibraryCatalog").attr("checked", false).attr("disabled", "disabled");
    $("#CompanyOptions_IsAllowCheckInForUser").attr("checked", false).attr("disabled", "disabled");
  } else {
    $("#CompanyOptions_IsAllowToBorrowLibraryCatalog").removeAttr("disabled");
  }
}

function checkAllowToCheckInLibraryCatalog(val) {
  if (val.checked == false) {
    $("#CompanyOptions_IsAllowCheckInForUser").attr("checked", false).attr("disabled", "disabled");
  } else {
    $("#CompanyOptions_IsAllowCheckInForUser").removeAttr("disabled");
  }
}

function checkIsAllowToGenerateAutomaticBookCode(val) {
  if (val.checked == false) {
    $("#txtBookCodeStartValue").attr("disabled", "disabled");
  } else {
    $("#txtBookCodeStartValue").removeAttr("disabled");
  }
}

function checkAccessToLanguage(element, id) {
  if (element.checked == false) {
    $("#language-default-" + id).attr("disabled", "disabled").prop("checked", false);
  } else {
    $("#language-default-" + id).removeAttr("disabled");
  }
}

$("#default-language > .checkbox").change(function () {
  $("#default-language > .checkbox").not(this).prop("checked", false);
});