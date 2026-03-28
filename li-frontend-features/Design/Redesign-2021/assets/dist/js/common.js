$(document).ready(function () {    
    var stickySet = false;
    setDatePicker();        
    $(".document-snippets-block").hide();
    $("#darkMode").click(function () {
        $("body.mainBody").toggleClass("theme-dark");
    });
    
    $(".document-snippets-block").carousel({
        pause: true,
        interval: false
    });

    $("#continue-to-search, #view-alert-overview-page").click(function () {
        $("#success-popup").find(".icon.icon-close").click();
    });

    $("#header-toggle").on("click", function () {
        $("body.mainBody").toggleClass("clicked");
        $(".main-nav").toggleClass("show");
        $(".side-nav").toggleClass("show");
        $(".header-toggle .icon").toggleClass("icon-chevron-double-right icon-chevron-double-left");
    });

    $(".form-check-input").click(function(){
        var label = $(this).next(".form-check-label");
        if ($(this).is(":checked")) {
            $(label).find(".icon-check-square-unchecked").addClass("icon-filled-check-square").removeClass("icon-check-square-unchecked");
        }else{
            $(label).find(".icon-filled-check-square").addClass("icon-check-square-unchecked").removeClass("icon-filled-check-square");
        }
    })

    $(".form-check-input", "#result-page-section").click(function () {
        var navigationItemHeader = $(this).closest(".accordion-header");
        var filterGroupHeader = $(this).closest(".accordion-item").find(".accordion-header");

        if ($(this).is(":checked")) {
            $(this).next(".form-check-label").children(".icon").addClass("icon-filled-check-square").removeClass("icon-check-square-unchecked");
            var navigationGroupExpandElement = $(this).closest(".accordion-header").find("button");
            var allChildFiltersChecked = $(this).closest(".accordion-item").find(".accordion-collapse").find(".form-check-input").length == $(this).closest(".accordion-item").find(".accordion-collapse").find(".icon-filled-check-square").length;
            if (navigationGroupExpandElement.length > 0) {
                var isAlreadyOpened = $($(navigationGroupExpandElement).attr("data-bs-target")).hasClass("show");
                if (!isAlreadyOpened && navigationGroupExpandElement.hasClass("collapsed")) {
                    $(navigationGroupExpandElement).find(".icon").click();
                }
                $(this).closest(".accordion-item").find(".accordion-collapse").find(".form-check-input").prop("checked", true);
                $(this).closest(".accordion-item").find(".accordion-collapse").find(".icon-check-square-unchecked").addClass("icon-filled-check-square").removeClass("icon-check-square-unchecked");
            }

            if (allChildFiltersChecked) {
                if ($(filterGroupHeader).length > 0) {
                    $(filterGroupHeader).find(".form-check-input").prop("checked", true);
                    $(filterGroupHeader).find("span.icon.icon-check-square-unchecked").addClass("icon-filled-check-square").removeClass("icon-check-square-unchecked");
                }
            }

        } else {
            $(this).next(".form-check-label").children(".icon").addClass("icon-check-square-unchecked").removeClass("icon-filled-check-square");

            if ($(filterGroupHeader).length > 0) {
                $(filterGroupHeader).find(".form-check-input").prop("checked", false);
                $(filterGroupHeader).find("span.icon.icon-filled-check-square").addClass("icon-check-square-unchecked").removeClass("icon-filled-check-square");
            }

            var navigationGroupExpandElement = $(this).closest(".accordion-header").find("button");
            if (navigationGroupExpandElement.length > 0) {
                $(this).closest(".accordion-item").find(".accordion-collapse").find(".form-check-input").prop("checked", false);
                $(this).closest(".accordion-item").find(".accordion-collapse").find(".icon-filled-check-square").addClass("icon-check-square-unchecked").removeClass("icon-filled-check-square");
            }
        }
    });

    $(".filter .nav-check").hide();
    $(".filter .form-check.custom").hide();
    $(".filter .FilterHide").hide();

    $(".FiltersShow").click(function () {
        $(".filter .link-dark").hide();
        $(".filter .nav-check").show();
        $(".filter .form-check.custom").show();
        $(".filter .btn-toggle-nav").addClass("withcheck");
        $(".FiltersShow").text("Filteren");
        $(".FilterHide").show();        
        $(".personal-filters").find(".accordion-collapse ul").removeClass("navigation-filter-label");
        $(".more-filters").removeAttr("style");
        $(".more-filters").css("padding-left", "26px");
        $(".navigation-date-filter").hide();
    });
    $(".FilterHide").click(function () {
        $(".filter .link-dark").show();
        $(".filter .nav-check").hide();
        $(".filter .form-check.custom").hide();
        $(".filter .btn-toggle-nav").removeClass("withcheck");
        $(".FiltersShow").text("Filters combineren");
        $(".FilterHide").hide();
        $(".personal-filters").find(".accordion-collapse ul").addClass("navigation-filter-label");
        $(".accordion ").find("input.form-check-input").prop("checked", false);
        $(".accordion ").find(".icon-filled-check-square").addClass("icon-check-square-unchecked").removeClass("icon-filled-check-square");        
        $(".more-filters").removeAttr("style");
        $(".navigation-date-filter").show();
    });

    //Tooltip -----
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'))
    tooltipTriggerList.forEach(function (tooltipTriggerEl) {
        new bootstrap.Tooltip(tooltipTriggerEl, {
            trigger: "hover"
        });
    })

    //Tooltip End-----

    $(".select-all").click(function (e) {
        e.preventDefault();
        $("#item-select").prop("checked", !$("#item-select").prop("checked"));
    })

    $(".icon-multi-select").click(function () {
        $(".d-md-checkbox").fadeToggle();
        $(".scroll-button").toggleClass("with-checkbox");
    });

    $(".filter-click").click(function () {
        $("#collapse-filter").slideToggle();
        $(".overly-bg").fadeToggle();
        $(".overly-bg").toggleClass("z20");
    });


    $(".close-result-document-selection").click(function () {
        $(".form-check-input:enabled", ".search-results").prop("checked", false);
        $(".result-document-selection").slideUp();
        $(".form-check-label span.checkbox-icon", ".search-results").removeClass("icon-filled-check-square").addClass("icon-check-square-unchecked");
        $("#select-all-result").removeClass("icon-filled-minus-square").addClass("icon-check-square-unchecked");
        var selectedResultDocuments = $(".form-check-input:enabled:checked", ".search-results");
        $(".selected-result-count").text(selectedResultDocuments.length);
    });
    $(".main-nav .side-nav ul li a.nav-link").on("click", function(){
        if(!$(this).hasClass("header-toggle")){
            $(".main-nav .side-nav ul li a.nav-link.active").removeClass("active");
            $(this).addClass("active");
        }
    })
    $(".document-checkbox").click(function () {
        var selectedResultDocuments = $(".form-check-input:enabled:checked", ".search-results");
        if ($(this).is(":checked")) {
            $(".result-document-selection").slideDown();
        } else {
            if (selectedResultDocuments.length == 0) {
                $(".result-document-selection").slideUp();
            }
        }
        $(".selected-result-count").text(selectedResultDocuments.length);
    });

    $(".close-right").hide();
    $(".menu-toggle").on("click", function () {

        $(this).toggleClass("active");
        $(".side-nav").toggleClass("show-menu");
        $(".overly-bg").fadeToggle();
        $(".menu-toggle .icon").toggleClass("icon-menu icon-chevron-double-left");
        $(".close-right").toggle();
        $("#collapse-right-bar").removeClass("show");
        $(".support-link").addClass("collapsed");
    });

    // Select all result documents
    $("#btn-select-all-document").click(function () {
        $(".form-check-input:enabled", ".search-results").prop("checked", true);
        $(".form-check-label span.checkbox-icon", ".search-results").removeClass("icon-check-square-unchecked").addClass("icon-filled-check-square");
        $("#select-all-result").removeClass("icon-check-square-unchecked").addClass("icon-filled-minus-square");
        var selectedResultDocuments = $(".form-check-input:enabled:checked", ".search-results");
        $(".selected-result-count").text(selectedResultDocuments.length);
    });

    // Deselect all result documents
    $("#btn-deselect-all-document").click(function () {
        $(".form-check-input:enabled", ".search-results").prop("checked", false);
        $(".form-check-label span.checkbox-icon", ".search-results").removeClass("icon-filled-check-square").addClass("icon-check-square-unchecked");
        $("#select-all-result").removeClass("icon-filled-minus-square").addClass("icon-check-square-unchecked");
        var selectedResultDocuments = $(".form-check-input:enabled:checked", ".search-results");
        $(".selected-result-count").text(selectedResultDocuments.length);
    });

    $(".kebab-0").hide();
    $(".kebab-1").hide();
    $(".kebab-2").hide();
    $(".kebab-3").hide();
    $(".kebab-4").hide();
    $(".kebab-5").hide();
    $(".more-icon-dropdown-0").click(function () {
        $(".kebab-0").slideToggle();
        $(".overly-bg").fadeToggle();
        $(".overly-bg").toggleClass("z20");
    });
    $(".more-icon-dropdown-1").click(function () {
        $(".kebab-1").slideToggle();
        $(".overly-bg").fadeToggle();
        $(".overly-bg").toggleClass("z20");
    });
    $(".more-icon-dropdown-2").click(function () {
        $(".kebab-2").slideToggle();
        $(".overly-bg").fadeToggle();
        $(".overly-bg").toggleClass("z20");
    });
    $(".more-icon-dropdown-3").click(function () {
        $(".kebab-3").slideToggle();
        $(".overly-bg").fadeToggle();
        $(".overly-bg").toggleClass("z20");
    });
    $(".more-icon-dropdown-4").click(function () {
        $(".kebab-4").slideToggle();
        $(".overly-bg").fadeToggle();
        $(".overly-bg").toggleClass("z20");
    });
    $(".more-icon-dropdown-5").click(function () {
        $(".kebab-5").slideToggle();
        $(".overly-bg").fadeToggle();
        $(".overly-bg").toggleClass("z20");
    });

    
    $("#result-sorting-options li").click(function () {
        // Below commented for Horizontal filters setup -- https://projects.invisionapp.com/share/U610R2YXZKW2#/screens/449748014
        // $("#result-page-section").removeClass("hide-element");
        // $("#horizontal-filters-section").addClass("hide-element");
        //$("#main-section").removeClass("bg-gray");
        $("#btn-result-sorting-options").text($(this).text());
        $("#result-sorting-options li a.fw-bold").removeClass("fw-bold");
        $(this).find("a").addClass("fw-bold");
    });

    // $("#horizontal-filter-sorting-options li").click(function () {
    //     $("#btn-horizontal-filter-sorting-options").text($(this).text());
    //     $("#horizontal-filter-sorting-options li a.fw-bold").removeClass("fw-bold");
    //     $(this).find("a").addClass("fw-bold");
    //     $("#result-page-section").addClass("hide-element");
    //     $("#horizontal-filters-section").removeClass("hide-element");        
    //     $("#main-section").addClass("bg-gray");
    // });

    $("#display-results-options li, .display-options").click(function(){        
        $("#btn-display-results-options").text($(this).text());
        if($(this).attr("data-value") == "HIDE-SNIPPETS"){            
            $(".document-snippets-block").slideUp();            
        }else{            
            $(".document-snippets-block").slideDown();
        }
    })

    $(".navigation-filters ul li .icon.icon-circle-minus-filled").mouseover(function () {        
        $(this).closest("li").find(".breadcrumb-lbl").css("text-decoration", "line-through");
        $(this).removeClass("opacity-25").addClass("opacity-100");
    });

    $(".navigation-filters ul li .icon.icon-circle-minus-filled").mouseout(function () {        
        $(this).closest("li").find(".breadcrumb-lbl").css("text-decoration", "none");        
        $(this).removeClass("opacity-100").addClass("opacity-25");
    });

    $(".btn.btn-calender").click(function(){
        var element = $(this).closest("div.input-group").find(".date-picker-input");
        if(element.length > 0){
            $(element).focus();
        }
    });

    $(".navigation-filters.initial-navigations .breadcrumb-lbl").click(function(){
        $(".navigation-filters.initial-navigations").hide();
        $(".applied-filters-section.filter-selected.show-on-click").removeClass("d-none");
        $(".navigation-filters.display-on-click").removeClass("d-none");
    })

    $(".filter .apply-filters").click(function(){
        $("#collapse-filter").find(".close-filter-selection").click();
    })

    $(".date-picker-input").on("blur",function(){        
        $("div.datepicker").css("position", "absolute");
        console.log("Position set to absolute");
    });

    $(".btn-all-result-filter, .btn-remove-filter", ".applied-filters-section ul li").on("click", function(){
        $(".navigation-filters.initial-navigations").show();
        $(".applied-filters-section.filter-selected.show-on-click").addClass("d-none");
        $(".navigation-filters.display-on-click").addClass("d-none");
    });

});

$("body").click(function () {
    if ($("#collapse-right-bar .icon.icon-close").is(":visible")) {
        $("#collapse-right-bar").removeClass("show");
    }
});

(function() {            
    $(window).bind('scroll',function () {
        if($(".datepicker").is(":visible") && isDesktopView){                           
            $(".date-picker-input").datepicker('hide').destroy(); 
            $(".date-picker-input").bind('blur');                       
        }
    });        
})();

function isDesktopView() {
    return $(window).width() > 1024 ? true : false;
  }

  function setDatePicker(){    
    $(".date-picker-input").attr("autocomplete", "off").datepicker({        
        todayHighlight: true,
        language: "nl",
        autoclose: true,
        language:"nl",
        dateFormat: 'dd-mm-yy',
        startDate:"-10y",
        endDate:"0d",
        enableOnReadonly:false
      });
  }

