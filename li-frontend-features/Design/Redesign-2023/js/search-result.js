var btn = $('#scroll-to-top');
$(document).ready(function () {

    $(".filter .nav-check").hide();
    $(".filter .form-check").hide();
    $(".filter .switch-to-basic-filter-selection").hide();

    $("ul li:gt(3)", "#applied-filters-section").hide();
    $("#show-all-applied-filters").click(function () {
        $("ul li:gt(3)", "#applied-filters-section").slideDown();
        $("#show-all-applied-filters").hide();
    });

    $(".switch-to-advance-filter-selection").click(function () {
        $(".filter .link-dark").hide();
        $(".filter .nav-check").show();
        $(".filter .form-check").show();
        $(".filter .btn-toggle-nav").addClass("withcheck");
        $(".switch-to-advance-filter-selection").text("Filteren");
        $(".switch-to-basic-filter-selection").show();
    });
    $(".switch-to-basic-filter-selection").click(function () {
        $(".filter .link-dark").show();
        $(".filter .nav-check").hide();
        $(".filter .form-check").hide();
        $(".filter .btn-toggle-nav").removeClass("withcheck");
        $(".switch-to-advance-filter-selection").text("Filters combineren");
        $(".switch-to-basic-filter-selection").hide();
        $(".link-panel").find("input.form-check-input").prop("checked", false);
        $(".link-panel").find(".ic-filled-check-square").addClass("ic-check-square-unchecked").removeClass("ic-filled-check-square");
    });
    $(".filter-click").click(function () {
        $("#collapse-filter").slideToggle();
    });

    $(".close-result-document-selection").click(function () {
        $(".form-check-input:enabled", ".search-results").prop("checked", false);
        $(".result-document-selection").slideUp();
        $(".form-check-label span.checkbox-icon", ".search-results").removeClass("ic-filled-check-square").addClass("ic-check-square-unchecked");
        $("#select-all-result").removeClass("ic-filled-minus-square").addClass("ic-check-square-unchecked");
        var selectedResultDocuments = $(".form-check-input:enabled:checked", ".search-results");
        $(".selected-result-count").text(selectedResultDocuments.length);
    });

    $(".document-checkbox").click(function () {
        var selectedResultDocuments = $(".form-check-input:enabled:checked", ".search-results");
        if ($(this).is(":checked")) {
            $(".result-document-selection").slideDown();
            $(".form-check-label span.checkbox-icon", ".search-results").removeClass("ic-check-square-unchecked").addClass("ic-filled-check-square");
            $("#select-all-result").removeClass("ic-check-square-unchecked").addClass("ic-filled-minus-square");
        } else {
            if (selectedResultDocuments.length == 0) {
                $(".result-document-selection").slideUp();
            }
        }
        $(".selected-result-count").text(selectedResultDocuments.length);
    });

    // Select all result documents
    $("#btn-select-all-document").click(function () {
        $(".form-check-input:enabled", ".search-results").prop("checked", true);
        $(".form-check-label span.checkbox-icon", ".search-results").removeClass("ic-check-square-unchecked").addClass("ic-filled-check-square");
        $("#select-all-result").removeClass("ic-check-square-unchecked").addClass("ic-filled-minus-square");
        var selectedResultDocuments = $(".form-check-input:enabled:checked", ".search-results");
        $(".selected-result-count").text(selectedResultDocuments.length);
    });

    // Deselect all result documents
    $("#btn-deselect-all-document").click(function () {
        $(".form-check-input:enabled", ".search-results").prop("checked", false);
        $(".form-check-label span.checkbox-icon", ".search-results").removeClass("ic-filled-check-square").addClass("ic-check-square-unchecked");
        $("#select-all-result").removeClass("ic-filled-minus-square").addClass("ic-check-square-unchecked");
        var selectedResultDocuments = $(".form-check-input:enabled:checked", ".search-results");
        $(".selected-result-count").text(selectedResultDocuments.length);
    });

    $("#result-sorting-options li").click(function () {
        $("#btn-result-sorting-options").text($(this).text());
        $("#result-sorting-options li a.fw-bold").removeClass("fw-bold");
        $(this).find("a").addClass("fw-bold");
    });
    $("#opties-options li").click(function () {
        $("#btn-opties-options").text($(this).text());
        $("#opties-options li a.fw-bold").removeClass("fw-bold");
        $(this).find("a").addClass("fw-bold");
    });

    //Left navigation menu behaviour
    if ($(window).width() > 1025) {
        stickyElem = document.querySelector(".sticky-div");
        currStickyPos = stickyElem.getBoundingClientRect().top + window.scrollY;
        window.onscroll = function () {
            if (window.scrollY > currStickyPos) {
                stickyElem.style.position = "sticky";
                stickyElem.style.top = "auto";
                stickyElem.style.bottom = "0";
            } else {
                stickyElem.style.position = "relative";
                stickyElem.style.top = "initial";
                stickyElem.style.bottom = "initial";
            }
        }
    }

    // Scroll to top
    btn.on('click', function (e) {
        e.preventDefault();
        $('html, body').animate({
            scrollTop: 0
        }, '300');
    });
});

$(window).scroll(function () {
    if ($(window).scrollTop() > 300) {
        btn.addClass('show');
    } else {
        btn.removeClass('show');
    }
});