var noResultFoundPlaceholder = "Geen resultaat gevonden";
var removeItemPlaceholder = "Verwijder voorwerp";
var searchingPlaceholder = "Zoeken…";
var removeAllItemsPlaceholder = "Verwijder alle artikelen";
var searchPlaveholder = "Zoekopdracht";

$(document).ready(function () {
    setGlobalDatePicker();
    setOffCanvasPosition();
    setSidebarMenuBehaviour();
    setFancyDropDowns();
    setScheduleAccountMoveDatePicker();
});

function setFancyDropDowns() {

    $("#fields").select2({
        theme: "bootstrap-5",
        tags: true,
        allowClear: true,
        tokenSeparators: ['|'],
        placeholder: {
            text: "Opleiding(en)"
        },
        language: {
            noResults: function() { return noResultFoundPlaceholder },
            searching: function() { return searchingPlaceholder },
            removeAllItems: function() { return removeAllItemsPlaceholder },
            removeItem: function() { return removeItemPlaceholder },
            removeAllItems: function() { return removeAllItemsPlaceholder }
        },
        width: '100%'
    });

    $("#professional-roles").select2({
        theme: "bootstrap-5",
        tags: true,
        allowClear: true,
        tokenSeparators: ['|'],
        placeholder: {
            text: "Rol"
        },
        language: {
            noResults: function() { return noResultFoundPlaceholder },
            searching: function() { return searchingPlaceholder },
            removeAllItems: function() { return removeAllItemsPlaceholder },
            removeItem: function() { return removeItemPlaceholder },
            removeAllItems: function() { return removeAllItemsPlaceholder }
        },
        width: '100%'
    });
}

function setScheduleAccountMoveDatePicker(){
    $("#schedule-date").attr("autocomplete", "off").datepicker({
        changeMonth: true,
        changeYear: true,
        showButtonPanel: true,
        showOtherMonths: true,
        selectOtherMonths: true,
        dateFormat: 'dd-mm-yy',
        onClose: function () {
            $('#schedule-date').blur();
        }
    });
}