$(document).ready(function () {
  $(".page-navigation #submenu-overview").parent().addClass("active bg-primary-active");
  $(".left-mob-display a").removeClass("active");
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });

  $("#btnBack").click(function () {
    if ($("#SubSiteId").val() != 0) {
      window.location = window.newsUrl + "?subSiteId=" + $("#SubSiteId").val();
    } else {
      window.location = window.newsUrl;
    }
  });

  if ($("#IsUploadMethod").is(':checked')) {
    $('#SubSiteId').attr('disabled', 'disabled');
    $('#CompanyType').attr('disabled', 'disabled');
    $('#SelectedAccessCodes').attr('disabled', 'disabled');
    $('#SelectedRoles').attr('disabled', 'disabled');
    $('#SelectedCustomerSegments').attr('disabled', 'disabled');
    $('#SelectedLanguageCodes').attr('disabled', 'disabled');
    $('#News-Users-file').attr('disabled', 'disabled');
  }

  $('[type="submit"]').on('click', function () {
    $('#IsSendEmail').removeAttr('disabled');
    $('#IsUploadMethod').removeAttr('disabled');
    var form = $("#frmLightBox");
    if (form.valid()) {
      displayLoader();
    }
  });

  if ($('#NewsId').val() != "" || $('#NewsId').val() != undefined) {
    $('#IsReUploadUsers').click(function () {
      if ($(this).is(':checked')) {
        if ($("#IsUploadMethod").is(':checked')) {
          disableFields();
        }
      } else {
        $('#News-Users-file').attr('disabled', 'disabled');
      }
    });
  }

  $('#Header').focus();
  if ($('#NewsId').val() == "" || $('#NewsId').val() == undefined) {
    $('#News-Users-file').attr('disabled', 'disabled');
    $('#IsEnable').click(function () {
      if ($(this).is(':checked')) {
        $('#IsSendEmail').removeAttr('disabled');
      } else {
        $('#IsSendEmail').attr('disabled', 'disabled');
        $('#IsSendEmail').prop('checked', false);
      }
    }
    );

    $('#IsUploadMethod').click(function () {
      if ($(this).is(':checked')) {
        disableFields();
      } else {
        enableFields();
      }
    }
    );

  } else {
    $('#IsEnable').click(function () {
      if ($(this).is(':checked')) {
        $('#IsSendEmail').removeAttr('disabled');
      } else {
        $('#IsSendEmail').attr('disabled', 'disabled');
        $('#IsSendEmail').prop('checked', false);
      }
    });
  }

  if ($('#NewsId').val() == "" || $('#NewsId').val() == undefined) {
    $('#news-disable').change(
      function () {
        $('#IsSendEmail').attr('disabled', 'disabled');
        $('#IsSendEmail').prop('checked', false);
      });

    $('#news-enable').change(
      function () {
        $('#IsSendEmail').removeAttr('disabled');
      });
  } else {
    $('#news-enable').change(
      function () {
        $('#IsSendEmail').removeAttr('disabled');
      });

    $('#news-disable').change(
      function () {
        $('#IsSendEmail').attr('disabled', 'disabled');
        $('#IsSendEmail').prop('checked', false);
      });
  }

  /*  Disabled while edit uploaded news */
  // ReSharper disable once StringLiteralWrongQuotes
  if ($("#IsUploadMethod").is(':checked') && ($('#NewsId').val() != "" || $('#NewsId').val() != undefined)) {
    $('#IsUploadMethod').attr('disabled', 'disabled');
    $('#News-Users-file').attr('disabled', 'disabled');
  }

  if (!$("#IsUploadMethod").is(':checked') && ($('#NewsId').val() == "" || $('#NewsId').val() == undefined)) {
    $('#IsUploadMethod').removeAttr('disabled', 'disabled');
  }

  /* Disabled while invalid user upload */
  if ($("#IsUploadMethod").is(':checked') && ($("#NewsId").length == 1 && $('#NewsId').val() == "" || $('#NewsId').val() == undefined)) {
    $('#News-Users-file').removeAttr('disabled', 'disabled');
    $('#IsUploadMethod').removeAttr('disabled', 'disabled');
  }

  if ($("#IsReUploadUsers").is(':checked') && $("#IsUploadMethod").is(':checked')) {
    $('#News-Users-file').removeAttr('disabled');
  }

  if (!$("#IsUploadMethod").is(':checked') && $('#NewsId').val() != "") {
    $('#IsUploadMethod').attr('disabled', 'disabled');
  }

  function disableFields() {
    $('#SubSiteId').attr('disabled', 'disabled');
    $('#CompanyType').attr('disabled', 'disabled');
    $('#SelectedAccessCodes').attr('disabled', 'disabled');
    $('#SelectedRoles').attr('disabled', 'disabled');
    $('#SelectedCustomerSegments').attr('disabled', 'disabled');
    $('#SelectedLanguageCodes').attr('disabled', 'disabled');
    $('#News-Users-file').removeAttr('disabled');
  }

  function enableFields() {
    $('#SubSiteId').removeAttr('disabled');
    $('#CompanyType').removeAttr('disabled');
    $('#SelectedAccessCodes').removeAttr('disabled');
    $('#SelectedRoles').removeAttr('disabled');
    $('#SelectedCustomerSegments').removeAttr('disabled', 'disabled');
    $('#SelectedLanguageCodes').removeAttr('disabled', 'disabled');
    $('#News-Users-file').attr('disabled', 'disabled');
  }
});