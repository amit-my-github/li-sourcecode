var urlPath = window.location.pathname;

var libraryCreditViewModel = {
    libraryCredits: ko.observableArray([]),
    changeStatus: function (data) {
        if (data != null && data.Id > 0) {
            var checkLibraryCreditStatus = $(".library-credit-status", $("#library-credit-" + data.Id));
            displayLoader();
            function onSuccess(response) {
                checkLibraryCreditStatus.prop("checked", response);
                hideLoader();
            }
            function onFailed(xhr) {
                hideLoader();
                if (!sessionTimeOutErrorHandler(xhr)) {
                    displayValidationSummary(getApplicationErrorMessage(xhr));
                }
            }
            var libraryCreditDetailViewModel = {
                Id: data.Id,
                IsEnabled: checkLibraryCreditStatus.is(":checked"),
                Publisher: window.publisher
            };
            ajaxRequest("post",
                urlPath + "/ChangeStatus",
                JSON.stringify({ libraryCreditDetailViewModel: libraryCreditDetailViewModel })).done(onSuccess)
                .fail(onFailed);
        }
    }
};

function datePickerBinding() {
  $("#start-date").attr("autocomplete", "off").datepicker({
        changeMonth: true,
        changeYear: true,
        showButtonPanel: true,
        showOtherMonths: true,
        selectOtherMonths: true,
        dateFormat: 'dd-mm-yy',
        onClose: function () {
            $('#start-date').blur();
        }
    });
  $("#end-date").attr("autocomplete", "off").datepicker({
        changeMonth: true,
        changeYear: true,
        showButtonPanel: true,
        showOtherMonths: true,
        selectOtherMonths: true,
        dateFormat: 'dd-mm-yy',
        onClose: function () {
            $('#end-date').blur();
        }
    });
}

function saveLibraryCredit() {
    displayLoader();
    var libraryCreditDetailViewModel = {
        CreditStartDate: $("#start-date").val(),
        CreditEndDate: $("#end-date").val(),
        Amount: $("#amount").val(),
        Publisher: window.publisher
    };
    $.ajax({
        type: 'POST',
        url: window.saveLibraryCreditUrl,
        cache: false,
        data: addRequestVerificationToken({ libraryCreditDetailViewModel: libraryCreditDetailViewModel }),
        dataType: 'json',
        success: function (response) {
            if (response.Status === window.success) {
                closeLightBox("divLibraryCredit");
                hideLoader();
                return true;
            } else {
                if (response.FrontEndActionMessageViewModel !== null) {
                    $("#libraryCreditErrorActionMessageBar").show();
                    $("#libraryCreditErrorActionMessageBar").find("span").html(response.FrontEndActionMessageViewModel.Message);
                }
                hideLoader();
                return false;
            }
        },
        error: function (xhr, errorThrown) {
            showAjaxRequestFailMessage(xhr, errorThrown);
            closeLightBox("divLibraryCredit");
            hideLoader();
        }
    });
}

function validateFloatKeyPress(el, evt) {
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    var number = el.value.split('.');
    if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57)) {
        return false;
    }
    //just one dot
    if (number.length > 1 && charCode == 46) {
        return false;
    }
    //get the carat position
    var caratPos = getSelectionStart(el);
    var dotPos = el.value.indexOf(".");
    return !(caratPos > dotPos && dotPos > -1 && (number[1].length > 1));
}

function getSelectionStart(o) {
    if (o.createTextRange) {
        var r = document.selection.createRange().duplicate();
        r.moveEnd('character', o.value.length);
        if (r.text == '') return o.value.length;
        return o.value.lastIndexOf(r.text);
    } else return o.selectionStart;
}