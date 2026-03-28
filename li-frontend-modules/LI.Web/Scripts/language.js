function cultureCodeFunction() {
    var selectedCultureCode = $("#CultureCode").val();
    $.ajax({
        type: 'POST',
        url: window.cultureCodeUrl,
        data: { cultureCode: selectedCultureCode },
        dataType: 'json',
        success: function () {
            location.reload(true);
        },
        error: function (xhr, errorThrown) {
            showAjaxRequestFailMessage(xhr, errorThrown);
        }
    });
}