var logStartTourUrl = "";
var logCompleteTourUrl = "";
var setTourReminderUrl = "";
var isAlertExistUrl = "";
var homepageMaxLimitReachedUrl = "";
var alertUrl = "";
var sourceUrl = "";
var personalHomeUrl = "";
var isActiveTourUrl = "";
var getLastDossierIdUrl = "";

var tourCode = {
  MainPage: "MAIN_PAGE",
  AlertPage: "ALERTS",
  Search: "SEARCH",
  TourOverview: "TOUR_OVERVIEW",
  Dossiers: "DOSSIERS",
  PersonalHomepage: "PERSONAL_HOMEPAGE",
  Sources: "SOURCES",
  AdvancedSearch: "ADVANCED_SEARCH",
  Newsletters: "NEWSLETTERS",
  InfoPanel: "INFO_PANEL",
  AcademicBookshopBasic: "ACADEMIC_BOOKSHOP_BASIC",
  AcademicBookshop: "ACADEMIC_BOOKSHOP",
  JustiBot: "JUSTIBOT"
};

var tourLabel = {
  cancel: "Annuleer",
  next: "Volgende",
  closeTour: "Sluit tour af",
  stop: "Stop",
  start: "Begin tour",
  no: "Nee",
  continueText: "Doorgaan",
  remindMe: "Herinner mij bij volgende login"
};

var mainPageIntroTour = {
  tour: null,
  totalSteps: 10,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && RegExp("/personalhome", "gi").test(window.location.pathname) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.MainPage))) {
      return;
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        element: document.querySelector("#txtSearch"),
        intro: getTourStepText(parent.stepTexts, "step2"),
        position: "right"
      },
      {
        element: document.querySelector("#menu-dossier"),
        intro: getTourStepText(parent.stepTexts, "step3"),
        position: "right"
      },
      {
        element: document.querySelector("#menu-awareness"),
        intro: getTourStepText(parent.stepTexts, "step4"),
        position: "right"
      },
      {
        element: document.querySelector("#menu-sources"),
        intro: getTourStepText(parent.stepTexts, "step5"),
        position: "right"
      },
      {
        element: document.querySelector("#menu-extend-search"),
        intro: getTourStepText(parent.stepTexts, "step6"),
        position: "right"
      },
      {
        element: document.querySelector("#menu-info"),
        intro: getTourStepText(parent.stepTexts, isMobileView() || isTabletView() ? "step7_mobile" : "step7"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector("#menu-item-website-tour"),
        intro: getTourStepText(parent.stepTexts, "step8"),
        position: "right"
      },
      {
        element: document.querySelector("#menu-info"),
        intro: getTourStepText(parent.stepTexts, "step9"),
        position: "right"
      },
      {
        intro: getTourStepText(parent.stepTexts, "step10")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      skipLabel: tourLabel.cancel,
      nextLabel: tourLabel.next,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {
    
    });
    parent.tour.onbeforeexit(function () {
      parent.clearAllMenuSelection();
      if (!$(".topmenu-mobile").is(":visible")) {
        $(".topnav-dropdown").hide();
      }
      if ($(".topmenu-mobile").is(":visible") && $(".topnav-dropdown").is(":visible")) {
        $(".info-dropdown").css("cssText", "");
        $(".topnav-close-icon").trigger("click");
        setHeaderForTour(tourCode.MainPage);
      }
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      var hideMenu = false;
      //set label of next button
      switch (currentStep) {
        case 0:
          parent.tour.setOption("nextLabel", tourLabel.start);
          break;
        case 1:
        case 2:
        case 3:
        case 4:
        case 5:
        case 8:
          hideMenu = true;
          $(".introjs-nextbutton").text(tourLabel.next);
          break;
        case 6:
          hideMenu = true;
          break;
        case 7:
          $(".introjs-nextbutton").text(tourLabel.next);
          break;
        case 9:
          hideMenu = true;
          break;
        default:
          $(".introjs-nextbutton").text(tourLabel.next);
      }
      if (hideMenu) {
        if (!$(".topmenu-mobile").is(":visible")) {
          $(".topnav-dropdown").hide();
        }
      }
    });
    parent.tour.onbeforechange(function (targetElement) {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      setHeaderForTour(tourCode.MainPage);

      switch (currentStep) {
        case 1:
          if ($(".topmenu-mobile").is(":visible")) {
            $(".topmenu-mobile").trigger("click");
          }
          parent.onStart();
          break;
        case 2:
        case 3:
        case 4:
        case 5:
          $(".introjs-nextbutton").show();
          $(".introjs-skipbutton").show();
          parent.highlightMenu(targetElement);
          break;
        case 6:
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          parent.highlightMenu(targetElement);
          break;
        case 7:
          $(".introjs-nextbutton").show();
          $(".introjs-skipbutton").show();
          parent.highlightMenu(targetElement);
          if (!$(".topmenu-mobile").is(":visible")) {
            $(".topnav-dropdown").show();
          } else {
            $(".info-dropdown").css("cssText", "z-index:10000000 !important;");
          }
          break;
        case 8:
          $(".introjs-nextbutton").show();
          $(".introjs-skipbutton").show();
          if ($(".topmenu-mobile").is(":visible")) {
            $(".info-dropdown").css("cssText", "");
            $(".topnav-close-icon").trigger("click");
            setHeaderForTour(tourCode.MainPage);
          }
          parent.highlightMenu(targetElement);
          break;
        case 9:
          $(".introjs-nextbutton").hide();
          parent.clearAllMenuSelection();
          break;
        default:
      }
    });
    parent.tour.onafterchange(function () {
      var currentStep = parent.currentStep();
      if ($(".introjs-remindbutton").length > 0) {
        $(".introjs-remindbutton").off();
        $(".introjs-remindbutton").remove();
      }
      if ($(".introjs-nobutton").length > 0) {
        $(".introjs-nobutton").off();
        $(".introjs-nobutton").remove();
      }
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      //set label
      switch (currentStep) {
        case 0:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-remindbutton", tourLabel.remindMe, 1));
          $(".introjs-remindbutton").on("click", function () {
            parent.onRemind();
          });
          break;
        case 9:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-nobutton", tourLabel.no, 1));
          $(".introjs-nobutton").on("click", function () {
            parent.onComplete(true);
          });
          $(".introjs-donebutton").text(tourLabel.continueText);
          break;
        default:
          $(".introjs-skipbutton").text(tourLabel.stop);
      }
    });
    parent.tour.start();
    parent.isRunning = true;
    parent.setReminder(false);
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  highlightMenu: function (targetElement) {
    this.clearAllMenuSelection();
    if (targetElement !== null) {
      $(targetElement).parent().addClass("active");
    }
  },
  clearAllMenuSelection: function () {
    $("#top-navigation").find("li").removeClass("active");
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
  },
  onRemind: function () {
    this.tour.exit();
    this.setReminder(true);
  },
  onContinue: function () {
    this.onComplete(false);
    setTimeout(function () {
      searchIntroTour.autoStart = true;
      searchIntroTour.start();
    }, 1000);
  },
  onExit: function () {
    resetHeaderForTour(tourCode.MainPage);
    this.isRunning = false;
  },
  setReminder: function (remindMe) {
    setTourReminder(tourCode.MainPage, remindMe);
  },
  logStart: function () {
    logStartTour(tourCode.MainPage);
  },
  logComplete: function () {
    logCompleteTour(tourCode.MainPage);
  }
};

var tourOverviewIntroTour = {
  tour: null,
  totalSteps: 4,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && (RegExp("/personalhome", "gi").test(window.location.pathname) || RegExp("/websitetouroverview", "gi").test(window.location.pathname)) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.TourOverview))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.TourOverview)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        element: document.querySelector("#menu-info"),
        intro: getTourStepText(parent.stepTexts, isMobileView() || isTabletView() ? "step2_mobile" : "step2"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector("#menu-item-website-tour"),
        intro: getTourStepText(parent.stepTexts, "step3"),
        position: "right",
        disableInteraction: false
      },
      {
        intro: getTourStepText(parent.stepTexts, "step4")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      skipLabel: tourLabel.cancel,
      nextLabel: tourLabel.next,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {
      var currentStep = parent.currentStep();
      if (currentStep < 2) {
        setTimeout(function () { window.location = personalHomeUrl.toLowerCase(); }, 100);
      }
    });
    parent.tour.onbeforeexit(function () {
      parent.clearAllMenuSelection();
      if (!$(".topmenu-mobile").is(":visible")) {
        $(".topnav-dropdown").hide();
      }
      if ($(".topmenu-mobile").is(":visible") && $(".topnav-dropdown").is(":visible")) {
        $(".info-dropdown").css("cssText", "");
        $(".topnav-close-icon").trigger("click");
        setHeaderForTour(tourCode.TourOverview);
      }
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      //set label of next button
      switch (currentStep) {
        case 0:
          parent.tour.setOption("nextLabel", tourLabel.start);
          break;
        default:
          $(".introjs-nextbutton").text(tourLabel.next);
      }
    });
    parent.tour.onbeforechange(function (targetElement) {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      setHeaderForTour(tourCode.TourOverview);
      switch (currentStep) {
        case 0:
          setTimeout(function () {
            if ($(".topmenu-mobile").is(":visible") && !$("#top-navigation").is(":visible") && RegExp("/personalhome", "gi").test(window.location.pathname)) {
              $(".topmenu-mobile").trigger("click");
            }
          }, 200);
          break;
        case 1:
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          parent.highlightMenu(targetElement);
          parent.onStart();
          break;
        case 2:
          if ($(".topmenu-mobile").is(":visible")) {
            $(".info-dropdown").css("cssText", "z-index:10000000 !important;");
          }
          var link = $("a", targetElement);
          if (link != null) {
            var url = link.attr("href") + "?tour=" + tourCode.TourOverview;
            link.attr("href", url);
          }
          break;
        default:
      }
    });
    parent.tour.onafterchange(function () {
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
    });

    parent.tour.start();
    if (RegExp("/websitetouroverview", "gi").test(window.location.pathname)) {
      parent.tour.goToStepNumber(4);
    }
    parent.isRunning = true;
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  highlightMenu: function (targetElement) {
    this.clearAllMenuSelection();
    if (targetElement !== null) {
      $(targetElement).parent().addClass("active");
    }
  },
  clearAllMenuSelection: function () {
    $("#top-navigation").find("li").removeClass("active");
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
  },
  onContinue: function () {
    this.onComplete(false);
  },
  onExit: function () {
    resetHeaderForTour(tourCode.TourOverview);
    this.isRunning = false;
  },
  logStart: function () {
    logStartTour(tourCode.TourOverview);
  },
  logComplete: function () {
    logCompleteTour(tourCode.TourOverview);
  }
};

var personalHomepageIntroTour = {
  tour: null,
  totalSteps: 16,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  goToStepId: null,
  isShowUserPreferences: false,
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && ((RegExp("/personalhome", "gi").test(window.location.pathname) && (parent.goToStepId === 1 || parent.goToStepId === 5)) || (RegExp("/userprofile", "gi").test(window.location.pathname) && (parent.goToStepId === 3))) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.PersonalHomepage))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.PersonalHomepage)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        element: document.querySelector("#homepageUserSettingButton"),
        intro: getTourStepText(parent.stepTexts, "step2"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector("#personalHomePagesettings"),
        intro: getTourStepText(parent.stepTexts, "step3"),
        position: "left",
        disableInteraction: false
      },
      {
        element: document.querySelector("#submitForm"),
        intro: getTourStepText(parent.stepTexts, "step4"),
        position: "top",
        disableInteraction: false
      },
      {
        element: document.querySelector("#news-widget"),
        intro: getTourStepText(parent.stepTexts, "step5"),
        position: "top"
      },
      {
        element: document.querySelector("#suggestion-widget"),
        intro: getTourStepText(parent.stepTexts, "step6"),
        position: "top"
      },
      {
        element: document.querySelector("#add-info"),
        intro: getTourStepText(parent.stepTexts, "step7"),
        position: "bottom"
      },
      {
        element: document.querySelector("#configure"),
        intro: getTourStepText(parent.stepTexts, "step8"),
        position: "bottom"
      },
      {
        element: document.querySelector("#dossier-widget"),
        intro: getTourStepText(parent.stepTexts, "step9"),
        position: (isMobileView() || isTabletView() ? "bottom" : "top")
      },
      {
        element: document.querySelector("#awareness-widget"),
        intro: getTourStepText(parent.stepTexts, "step10"),
        position: "top"
      },
      {
        element: document.querySelector("#source-widget"),
        intro: getTourStepText(parent.stepTexts, "step11"),
        position: "top"
      },
      {
        element: document.querySelector("#custom-link-widget"),
        intro: getTourStepText(parent.stepTexts, "step12"),
        position: "top"
      },
      {
        element: document.querySelector("#custom-filter-widget"),
        intro: getTourStepText(parent.stepTexts, "step13"),
        position: "top"
      },
      {
        element: document.querySelector("#rss-widget"),
        intro: getTourStepText(parent.stepTexts, "step14"),
        position: "top"
      },
      {
        element: document.querySelector("#homepageUserSettingButton"),
        intro: getTourStepText(parent.stepTexts, "step15"),
        position: ((isMobileView() || isTabletView()) ? "bottom" : "right")
      },
      {
        intro: getTourStepText(parent.stepTexts, "step16")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      nextLabel: tourLabel.next,
      skipLabel: tourLabel.cancel,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {

    });
    parent.tour.onbeforeexit(function () {
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      //set label of next button
      switch (currentStep) {
        case 0:
          $(".introjs-nextbutton").text(tourLabel.start);
          break;
        case 15:
          $(".introjs-nextbutton").hide();
          break;
        default:
          $(".introjs-nextbutton").text(tourLabel.next);
      }
    });
    parent.tour.onbeforechange(function () {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      switch (currentStep) {
        case 0:
          $(".introjs-nextbutton").show();
          break;
        case 1:
          parent.onStart();
          $(".introjs-nextbutton").show();
          parent.isNextSkipButtonVisible(false);
          break;
        case 2:
          parent.isNextSkipButtonVisible(false);
          break;
        case 3:
          parent.isNextSkipButtonVisible(false);
          break;
        case 4:
        case 5:
        case 6:
        case 7:
        case 8:
        case 10:
        case 11:
        case 12:
        case 13:
        case 14:
        case 15:
          window.scrollTo(0, 0);
          parent.isNextSkipButtonVisible(true);
          break;
        default:
      }
    });
    parent.tour.onafterchange(function () {
      var currentStep = parent.currentStep();
      if ($(".introjs-remindbutton").length > 0) {
        $(".introjs-remindbutton").off();
        $(".introjs-remindbutton").remove();
      }
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      //set label
      switch (currentStep) {
        case 0:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-remindbutton", tourLabel.remindMe, 1));
          $(".introjs-remindbutton").on("click", function () {
            parent.onRemind();
          });
          break;
        case 1:
          if (parent.isShowUserPreferences) {
            parent.goToStepNumber(5);
          }
          break;
        case 7:
          if (isMobileView()) {
            parent.nextStep();
          }
          $(".introjs-skipbutton").text(tourLabel.stop);
          break;
        case 15:
          break;
        default:
          $(".introjs-skipbutton").text(tourLabel.stop);
      }
    });
    parent.tour.start();
    if (parent.goToStepId != null && parent.goToStepId > 0) {
      parent.tour.goToStepNumber(parent.goToStepId);
    }
    parent.isRunning = true;
    parent.setReminder(false);
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  highlightMenu: function (targetElement) {
    if (targetElement !== null) {
      $(targetElement).parent().addClass("active");
    }
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
    setTimeout(function () { window.location = personalHomeUrl.toLowerCase(); }, 1000);
  },
  onRemind: function () {
    this.tour.exit();
    this.setReminder(true);
  },
  onContinue: function () {
    this.onComplete(false);
  },
  onExit: function () {
    this.isRunning = false;
  },
  setReminder: function (remindMe) {
    setTourReminder(tourCode.PersonalHomepage, remindMe);
  },
  logStart: function () {
    logStartTour(tourCode.PersonalHomepage);
  },
  logComplete: function () {
    logCompleteTour(tourCode.PersonalHomepage);
  },
  tourExit: function () {
    this.isRunning = false;
    this.tour.exit();
  },
  previousStep: function () {
    this.tour.previousStep();
  },
  goToStepNumber: function (step) {
    this.tour.goToStepNumber(step);
  },
  isNextSkipButtonVisible: function (isShow) {
    if (isShow) {
      $(".introjs-nextbutton").show();
      $(".introjs-skipbutton").show();
    } else {
      $(".introjs-nextbutton").hide();
      $(".introjs-skipbutton").hide();
    }
  }
};

var alertPageIntroTour = {
  tour: null,
  totalSteps: 17,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  goToStepId: null,
  isAwarenessReachedMaxLimit: false,
  isAlertNameExist: false,
  isStepBackward: false,
  searchTerm: "*",
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && (RegExp("/awareness", "gi").test(window.location.pathname) || (RegExp("/search", "gi").test(window.location.pathname) && (parent.goToStepId === 4 || parent.goToStepId === 5)) || (RegExp("/personalhome", "gi").test(window.location.pathname) && (parent.goToStepId === 17 || parent.goToStepId === 13)) || (RegExp("/userprofile", "gi").test(window.location.pathname) && (parent.goToStepId === 14 || parent.goToStepId === 16))) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.AlertPage))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.AlertPage)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        intro: getTourStepText(parent.stepTexts, "step2")
      },
      {
        intro: getTourStepText(parent.stepTexts, "step3")
      },
      {
        element: document.querySelector("#btn-alert"),
        intro: getTourStepText(parent.stepTexts, "step4"),
        position: "left"
      },
      {
        element: document.querySelectorAll(".popup-form-row")[0],
        intro: getTourStepText(parent.stepTexts, "step5"),
        position: "left"
      },
      {
        element: document.querySelectorAll(".popup-form-row")[0],
        intro: getTourStepText(parent.stepTexts, "step6"),
        position: "left"
      },
      {
        element: document.querySelector(".slide-toggle"),
        intro: getTourStepText(parent.stepTexts, "step7"),
        position: "left"
      },
      {
        element: document.querySelectorAll(".popup-form-row")[2],
        intro: getTourStepText(parent.stepTexts, "step8"),
        position: "left",
        disableInteraction: true
      },
      {
        element: document.querySelectorAll(".checkboxradio")[0],
        intro: getTourStepText(parent.stepTexts, "step9"),
        position: "left"
      },
      {
        element: document.querySelector("#btnSaveAlert"),
        intro: getTourStepText(parent.stepTexts, "step10"),
        position: "left"
      },
      {
        element: document.querySelector("#menu-awareness"),
        intro: getTourStepText(parent.stepTexts, "step11"),
        position: "bottom",
        disableInteraction: true
      },
      {
        element: document.querySelector(".new-logo"),
        intro: getTourStepText(parent.stepTexts, "step12"),
        position: "bottom"
      },
      {
        element: document.querySelector("#homepageUserSettingButton"),
        intro: getTourStepText(parent.stepTexts, "step13"),
        position: "bottom"
      },
      {
        element: document.querySelector("#isShowAlertWidgetOnPhpFortour"),
        intro: getTourStepText(parent.stepTexts, "step14"),
        position: "left"
      },
      {
        element: document.querySelector("#submitForm"),
        intro: getTourStepText(parent.stepTexts, "step15"),
        position: "left"
      },
      {
        element: document.querySelector(isMobileView() || isTabletView() ? ".new-logo" : ".desktop-logo"),
        intro: getTourStepText(parent.stepTexts, "step16"),
        position: "bottom"
      },
      {
        element: document.querySelector("#awareness-widget"),
        intro: getTourStepText(parent.stepTexts, "step17"),
        position: "left",
        scrollToElement: true,
        disableInteraction: true
      },
      {
        intro: getTourStepText(parent.stepTexts, "step18")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: false,
      nextLabel: tourLabel.next,
      skipLabel: tourLabel.cancel,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {

    });
    parent.tour.onbeforeexit(function () {
      var currentStep = parent.currentStep();
      if (currentStep > 4 && currentStep < 10) {
        $("#div_Email").css("display", "none");
      }
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      //set label of next button
      switch (currentStep) {
        case 1:
          $(".introjs-nextbutton").text(tourLabel.start);
          break;
        case 17:
          $(".introjs-nextbutton").hide();
          break;
        default:
          $(".introjs-nextbutton").text(tourLabel.next);
      }
    });
    parent.tour.onbeforechange(function (targetElement) {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      switch (currentStep) {
        case 0:
          parent.homepageMaxLimitReached();
          break;
        case 1:
          $(".introjs-nextbutton").show();
          break;
        case 2:
          parent.onStart();
          parent.isNextSkipButtonVisible(true);
          break;
        case 3:
          setHeaderForTour(tourCode.AlertPage);
          parent.isNextSkipButtonVisible(false);
          break;
        case 4:
          if (isMobileView()) {
            $(".popup").css("top", ($("header").height() + 10));
          }
          resetHeaderForTour(tourCode.Dossiers);
          parent.isNextSkipButtonVisible(true);
          break;
        case 5:
          parent.isNextSkipButtonVisible(true);
          break;
        case 6:
          parent.isNextSkipButtonVisible(false);
          break;
        case 7:
          parent.isNextSkipButtonVisible(true);
          break;
        case 8:
          $("#div_Email").css("display", "block");
          parent.isNextSkipButtonVisible(false);
          break;
        case 10:
          if (!isMobileView()) {
            setHeaderForTour(tourCode.TourOverview);
          }
          $(targetElement).addClass("bg-primary").css("padding", "3px");
          parent.isNextSkipButtonVisible(true);
          break;
        case 11:
          if (isMobileView()) {
            $(".top-bar").removeAttr("style");
          }
          $(targetElement).addClass("bg-primary").css("padding", "3px");
          parent.isNextSkipButtonVisible(false);
          break;
        case 12:
          parent.isNextSkipButtonVisible(false);
          break;
        case 13:
          parent.isNextSkipButtonVisible(false);
          break;
        case 15:
          setHeaderForTour(tourCode.TourOverview);
          parent.highlightMenu(targetElement);
          parent.isNextSkipButtonVisible(false);
          break;
        case 16:
          parent.isNextSkipButtonVisible(true);
          break;
        case 17:
          window.scrollTo(0, 0);
          parent.isNextSkipButtonVisible(true);
          break;
        default:
      }
    });
    parent.tour.onafterchange(function () {
      var currentStep = parent.currentStep();
      if ($(".introjs-remindbutton").length > 0) {
        $(".introjs-remindbutton").off();
        $(".introjs-remindbutton").remove();
      }
      if ($(".introjs-nobutton").length > 0) {
        $(".introjs-nobutton").off();
        $(".introjs-nobutton").remove();
      }
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      //set label
      var textAlertName;
      switch (currentStep) {
        case 0:
          if (parent.isAwarenessReachedMaxLimit === true) {
            $(".introjs-skipbutton").text(tourLabel.closeTour);
            $(".introjs-nextbutton").hide();
          } else if (RegExp("/awareness", "gi").test(window.location.pathname)) {
              parent.nextStep();
          }
          break;
        case 1:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-remindbutton", tourLabel.remindMe, 1));
          $(".introjs-remindbutton").on("click", function () {
            parent.onRemind();
          });
          break;
        case 3:
          if (parent.goToStepId === null) {
            var searchText = window.removeUnsafeCharacter(parent.searchTerm.toLowerCase());
            window.location = newSearchResultUrl.toLowerCase() + "?q=" + encodeURIComponent(searchText) + "&tour=" + tourCode.AlertPage.toUpperCase();
            parent.tourExit();
          }
          break;
        case 4:
          setOverlayForWebsiteTour();
          parent.isAlertExist("alle documenten");
          $(".introjs-skipbutton").text(tourLabel.stop);
          break;
        case 5:
          textAlertName = $("#txt_Name");
          if (textAlertName.val().trim() !== "") {
              if ((textAlertName.val().trim().toLowerCase() !== "alle documenten" &&
                  textAlertName.val().trim().toLowerCase() !== "all documents" &&
                textAlertName.val().trim().toLowerCase() !== "tous les documents") && parent.isStepBackward === false) {
                textAlertName.val("").text("");
                textAlertName.focus();
                parent.previousStep();
              } else if (!parent.isAlertNameExist) {
                parent.nextStep();
              } else {
                textAlertName.val("").text("");
              }
          } else {
            textAlertName.focus();
            parent.previousStep();
          }
          $(".introjs-skipbutton").text(tourLabel.stop);
          break;
        case 6:
          textAlertName = $("#txt_Name");
          if (textAlertName.val().trim() !== "") {
            parent.isAlertExist(textAlertName.val().trim().toLowerCase());
            if (textAlertName.val().trim().toLowerCase() == "alle documenten" && parent.isAlertNameExist === true) {
              textAlertName.focus();
              parent.previousStep();
            } else if (parent.isAlertNameExist) {
                parent.isStepBackward = true;
                parent.previousStep();
            }
          } else {
            textAlertName.focus();
            parent.previousStep();
          }
          break;
        case 7:
          $("#div_Email,.checkboxradio:eq(2)").css("display", "none");
          $(".introjs-skipbutton").text(tourLabel.stop);
          break;
        case 10:
        case 11:
          if (isMobileView()) {
            $(".introjs-helperLayer").css("opacity", "0.5");
          }
          $(".introjs-skipbutton").text(tourLabel.stop);
          break;
        case 17:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-nobutton", tourLabel.no, 1));
          $(".introjs-nobutton").on("click", function () {
            parent.onComplete(true);
          });
          $(".introjs-donebutton").text(tourLabel.continueText);
          break;
        default:
          $(".introjs-skipbutton").text(tourLabel.stop);
      }
      $(".top-bar").css("position", "absolute");
      setHeaderForTour(tourCode.AlertPage);
    });
    parent.tour.start();
    if (parent.goToStepId != null && parent.goToStepId > 0) {
      parent.tour.goToStepNumber(parent.goToStepId);
    }
    parent.isRunning = true;
    parent.setReminder(false);
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  highlightMenu: function (targetElement) {
    if (targetElement !== null) {
      $(targetElement).parent().addClass("active");
    }
  },
  clearAllMenuSelection: function () {
    $("#top-navigation").find("li").removeClass("active");
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
  },
  onRemind: function () {
    this.tour.exit();
    this.setReminder(true);
  },
  onContinue: function () {
    this.onComplete(false);
    setTimeout(function () {
      window.location = sourceUrl.toLowerCase() + "?tour=" + tourCode.Sources.toUpperCase();
    }, 1000);
  },
  onExit: function () {
    this.clearAllMenuSelection();
    resetHeaderForTour(tourCode.AlertPage);
    this.isRunning = false;
  },
  setReminder: function (remindMe) {
    setTourReminder(tourCode.AlertPage, remindMe);
  },
  logStart: function () {
    logStartTour(tourCode.AlertPage);
  },
  logComplete: function () {
    logCompleteTour(tourCode.AlertPage);
  },
  goToStep: function (step) {
    this.tour.goToStepNumber(step);
  },
  tourExit: function () {
    this.isRunning = false;
    this.tour.exit();
  },
  previousStep: function () {
    this.tour.previousStep();
  },
  goToStepNumber: function (step) {
    this.tour.goToStepNumber(step);
  },
  isNextSkipButtonVisible: function (isShow) {
    if (isShow) {
      $(".introjs-nextbutton").show();
      $(".introjs-skipbutton").show();
    } else {
      $(".introjs-nextbutton").hide();
      $(".introjs-skipbutton").hide();
    }
  },
  isAlertExist: function (alertName) {
    $.ajax({
      type: "POST",
      url: isAlertExistUrl,
      data: addRequestVerificationToken({ alertName: alertName }),
      dataType: "json",
      async: false,
      success: function (result) {
        alertPageIntroTour.isAlertNameExist = result;
      }
    });
  },
  homepageMaxLimitReached: function () {
    $.ajax({
      type: "POST",
      url: homepageMaxLimitReachedUrl,
      dataType: "json",
      async: false,
      success: function (result) {
        alertPageIntroTour.isAwarenessReachedMaxLimit = result;
      }
    });
  }
};

var searchIntroTour = {
  tour: null,
  totalSteps: 16,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  goToStepId: 4,
  isResumeTour: false,
  isSpecialFeatureExist: false,
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && (RegExp("/personalhome", "gi").test(window.location.pathname) || parent.isResumeTour) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.Search))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.Search)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        element: document.querySelector("#txtSearch"),
        intro: getTourStepText(parent.stepTexts, "step2"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector(".autocomplete-suggestions"),
        intro: getTourStepText(parent.stepTexts, "step3"),
        position: "right",
        disableInteraction: false
      },
      {
        intro: getTourStepText(parent.stepTexts, "step4")
      },
      {
        intro: getTourStepText(parent.stepTexts, "step5")
      },
      {
        element: $(".tags-inner-left")[0],
        intro: getTourStepText(parent.stepTexts, "step6"),
        position: "right"
      },
      {
        element: document.querySelector("#tags-inner-right-0"),
        intro: getTourStepText(parent.stepTexts, "step7"),
        position: "right"
      },
      {
        element: document.querySelector("#pr_0"),
        intro: getTourStepText(parent.stepTexts, "step8"),
        position: "right",
        disableInteraction: false
      },
      {
        element: $(".snippet-box")[0],
        intro: getTourStepText(parent.stepTexts, "step9"),
        position: "right"
      },
      {
        element: $(".detail-part")[0],
        intro: getTourStepText(parent.stepTexts, "step10"),
        position: "right"
      },
      {
        element: document.querySelector("#filter-group-Nederland"),
        intro: getTourStepText(parent.stepTexts, "step11"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector(".profile-search"),
        intro: getTourStepText(parent.stepTexts, "step12"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector(".pro-link"),
        intro: getTourStepText(parent.stepTexts, "step13"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector("#divSearchProfile"),
        intro: getTourStepText(parent.stepTexts, "step14"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector("#check-all"),
        intro: getTourStepText(parent.stepTexts, "step15"),
        position: "right"
      },
      {
        element: document.querySelector("#btn-alert"),
        intro: getTourStepText(parent.stepTexts, "step16"),
        position: "right"
      },
      {
        intro: getTourStepText(parent.stepTexts, "step17")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      skipLabel: tourLabel.cancel,
      nextLabel: tourLabel.next,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {
      var currentStep = parent.currentStep();
      if (currentStep < 1) {
        setTimeout(function () { window.location = personalHomeUrl.toLowerCase(); }, 100);
      }
    });
    parent.tour.onbeforeexit(function () {
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      //set label of next button
      switch (currentStep) {
        case 0:
          parent.tour.setOption("nextLabel", tourLabel.start);
          break;
        default:
          $(".introjs-nextbutton").text(tourLabel.next);
      }
    });
    parent.tour.onbeforechange(function () {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      $(".top-bar").css("position", "absolute");
      switch (currentStep) {
        case 1:
          parent.onStart();
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          break;
        case 2:
        case 4:
        case 12:
        case 13:
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          break;
        case 3:
          if (isMobileView()) {
            $(".document-link-loading").css({ 'height': '26px' });
          }
          $(".introjs-nextbutton").show();
          $(".introjs-skipbutton").show();
          break;
        case 6:
        case 14:
        case 15:
          $(".introjs-nextbutton").show();
          $(".introjs-skipbutton").show();
          break;
        case 7:
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          if (isMobileView()) {
            $(".search-relevant .view-more").find("#pr_0").parent().css({ 'z-index': '999999999999 !important', 'position': 'relative' });
          }
          break;
        case 8:
          $(".search-relevant .view-more").find("#pr_0").parent().css({ 'z-index': '99' });
          $(".introjs-nextbutton").show();
          $(".introjs-skipbutton").show();
          break;
        case 9:
          break;
        case 10:
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          $(".top-bar").css("position", "fixed");
          if (isMobileView() && !$(".aside-filter").is(':visible')) {
            $(".show-filter").trigger("click");
            $(".aside-filter").css({ 'position': 'relative' });
          }
          break;
        case 11:
          if (isMobileView()) {
            filterClose();
            $(".aside-filter").css({ 'position': 'fixed' });
          }
          break;
        case 16:
          $(".introjs-nextbutton").hide();
          break;
        default:
      }
    });
    parent.tour.onafterchange(function () {
      var currentStep = parent.currentStep();
      if ($(".introjs-remindbutton").length > 0) {
        $(".introjs-remindbutton").off();
        $(".introjs-remindbutton").remove();
      }
      if ($(".introjs-nobutton").length > 0) {
        $(".introjs-nobutton").off();
        $(".introjs-nobutton").remove();
      }
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      //set label
      switch (currentStep) {
        case 0:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-remindbutton", tourLabel.remindMe, 1));
          $(".introjs-remindbutton").on("click", function () {
            parent.onRemind();
          });
          break;
        case 4:
              displayLoader();
              setTimeout(function () {
            if (!parent.isSpecialFeatureExist) {
                hideLoader();
                searchIntroTour.tourExit();
                searchIntroTour.goToStepId = 7;
                searchIntroTour.start();
            } else {
                hideLoader();
                searchIntroTour.tourExit();
                searchIntroTour.goToStepId = 6;
                searchIntroTour.start();
            }
              }, 2000);
            break;
        case 7:
          $(".search-relevant .view-more").find("#pr_0").parent().css({ 'z-index': '99999999' });
          $(".filtered-info").css("position", "absolute");
          break;
        case 16:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-nobutton", tourLabel.no, 1));
          $(".introjs-nobutton").on("click", function () {
            parent.onComplete(true);
          });
          $(".introjs-donebutton").text(tourLabel.continueText);
          break;
        default:
          $(".introjs-skipbutton").text(tourLabel.stop);
          $(".filtered-info").css("position", "absolute");
      }
    });

    parent.tour.start();
    if (parent.isResumeTour) {
      parent.tour.goToStepNumber(parent.goToStepId);
    }

    parent.isRunning = true;
    parent.setReminder(false);

  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    $(".filtered-info").css("position", "fixed");
    $(".top-bar").css("position", "fixed");
    this.logComplete();
  },
  onRemind: function () {
    this.tour.exit();
    this.setReminder(true);
  },
  onContinue: function () {
    this.onComplete(false);
    setTimeout(function () {
      window.location = window.comprehensiveSearchUrl.toLowerCase() + "?tour=" + tourCode.AdvancedSearch.toUpperCase();
    }, 1000);
  },
  onExit: function () {
    $(".top-bar").css("position", $(".topmenu-mobile").is(":visible") ? "" : "fixed");
    $(".filtered-info").css("position", $(".topmenu-mobile").is(":visible") ? "" : "fixed");
    this.isRunning = false;
  },
  setReminder: function (remindMe) {
    setTourReminder(tourCode.Search, remindMe);
  },
  refresh: function () {
    this.tour.refresh();
  },
  logStart: function () {
    logStartTour(tourCode.Search);
  },
  logComplete: function () {
    logCompleteTour(tourCode.Search);
  },
  goToStepNumber: function (stepNumber) {
    this.tour.goToStepNumber(stepNumber);
  },
  tourExit: function () {
    this.isRunning = false;
    this.tour.exit();
  },
  isNextSkipButtonVisible: function (isShow) {
    if (isShow) {
      $(".introjs-nextbutton").show();
      $(".introjs-skipbutton").show();
      $(".introjs-skipbutton").text(tourLabel.stop);
    } else {
      $(".introjs-nextbutton").hide();
      $(".introjs-skipbutton").hide();
    }
  }
};

var dossiersIntroTour = {
  tour: null,
  totalSteps: 8,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  goToStepId: null,
  isTourEnable: false,
  searchTerm: "onrechtmatige daad",
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && ((RegExp("/dossiers", "gi").test(window.location.pathname) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.Dossiers.toUpperCase())) || (RegExp("/search", "gi").test(window.location.pathname) && this.goToStepId === 6)))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.Dossiers)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        element: document.querySelector("#btn-add-dossier"),
        intro: getTourStepText(parent.stepTexts, "step2"),
        position: "left",
        disableInteraction: false
      },
      {
        element: document.querySelector("#divSaveDocument"),
        intro: getTourStepText(parent.stepTexts, "step3"),
        position: "right",
        disableInteraction: false
      },
      {
        element: $(".dossier-result-box")[0],
        intro: getTourStepText(parent.stepTexts, "step4"),
        position: "left"
      },
      {
        intro: getTourStepText(parent.stepTexts, "step5")
      },
      {
        element: document.querySelector("#check-all"),
        intro: getTourStepText(parent.stepTexts, "step6"),
        position: "bottom"
      },
      {
        element: $("#s_0")[0],
        intro: getTourStepText(parent.stepTexts, "step7"),
        position: "bottom"
      },
      {
        intro: getTourStepText(parent.stepTexts, "step8")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      skipLabel: tourLabel.cancel,
      nextLabel: tourLabel.next,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false,
      scrollToElement: true
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {
      if ($(".introjs-showElement").find(".view-more").length > 0) {
        $(".introjs-showElement").find(".view-more").removeAttr("style");
      }
      parent.isRunning = false;
    });
    parent.tour.onbeforeexit(function () {
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      //set label of next button
      switch (currentStep) {
        case 0:
          parent.tour.setOption("nextLabel", tourLabel.start);
          break;
        default:
          $(".introjs-nextbutton").text(tourLabel.next);
      }
    });
    parent.tour.onbeforechange(function () {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      $(".top-bar").css("position", "absolute");
      switch (currentStep) {
        case 1:
          parent.onStart();
          break;
        case 2:
          $("#divSaveDocument").css("position", "absolute");
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          break;
        case 4:
          $(".introjs-showElement").find(".view-more").removeAttr("style");
          break;
        case 5:
          $(".filtered-info").css("position", "absolute");
          break;
        default:
      }
    });
    parent.tour.onafterchange(function () {
      var currentStep = parent.currentStep();
      if ($(".introjs-remindbutton").length > 0) {
        $(".introjs-remindbutton").off();
        $(".introjs-remindbutton").remove();
      }
      if ($(".introjs-nobutton").length > 0) {
        $(".introjs-nobutton").off();
        $(".introjs-nobutton").remove();
      }
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      setHeaderForTour(tourCode.Dossiers);
      //set label
      switch (currentStep) {
        case 0:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-remindbutton", tourLabel.remindMe, 1));
          $(".introjs-remindbutton").on("click", function () {
            parent.onRemind();
          });
          break;
        case 1:
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          break;
        case 2:
          setOverlayForWebsiteTour();
          $(".popup").css("border", "none");
          break;
        case 3:
          $(".introjs-showElement").find(".view-more").css("background-color", "#ccc");
          $(".introjs-skipbutton").text(tourLabel.stop);
          break;
        case 5:
          var searchQueryString = getParameterByName("q");
          if (!(RegExp("/search", "gi").test(window.location.pathname) && searchQueryString.trim().toLowerCase() === parent.searchTerm.toLowerCase())) {
            var searchText = window.removeUnsafeCharacter(parent.searchTerm.toLowerCase());
            window.location = newSearchResultUrl.toLowerCase() + "?q=" + encodeURIComponent(searchText) + "&tour=" + tourCode.Dossiers.toUpperCase();
            parent.tourExit();
          } else {
            $(".introjs-skipbutton").text(tourLabel.stop);
          }
          break;
        case 7:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-nobutton", tourLabel.no, 1));
          $(".introjs-nobutton").on("click", function () {
            parent.onComplete(true);
          });
          $(".introjs-donebutton").text(tourLabel.continueText);
          break;
        default:
          $(".introjs-skipbutton").text(tourLabel.stop);
      }
    });
    parent.tour.start();
    if (parent.goToStepId != null && parent.goToStepId > 0) {
      parent.tour.goToStepNumber(parent.goToStepId);
    }
    parent.isRunning = true;
    parent.setReminder(false);
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  onStart: function () {
    setHeaderForTour(tourCode.Dossiers);
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
  },
  onRemind: function () {
    this.tour.exit();
    this.setReminder(true);
  },
  onContinue: function () {
    this.onComplete(false);
    setTimeout(function () {
      window.location = alertUrl.toLowerCase() + "?tour=" + tourCode.AlertPage.toUpperCase();
    }, 1000);
  },
  setReminder: function (remindMe) {
    setTourReminder(tourCode.Dossiers, remindMe);
  },
  onExit: function () {
    resetHeaderForTour(tourCode.Dossiers);
    this.isRunning = false;
  },
  logStart: function () {
    logStartTour(tourCode.Dossiers);
  },
  logComplete: function () {
    logCompleteTour(tourCode.Dossiers);
  },
  goToStepNumber: function (stepNumber) {
    this.tour.goToStepNumber(stepNumber);
  },
  tourExit: function () {
    this.isRunning = false;
    this.tour.exit();
  }
};

var sourceIntroTour = {
  tour: null,
  totalSteps: 13,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  goToStepId: 0,
  bookshelfElementIndex: 0,
  isResumeTour: false,
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && (RegExp("/sources", "gi").test(window.location.pathname) || parent.isResumeTour) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.Sources))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.Sources)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        element: $(".search-item-inner")[0],
        intro: getTourStepText(parent.stepTexts, "step2"),
        position: "right"
      },
      {
        element: document.querySelector("#btn-alert"),
        intro: getTourStepText(parent.stepTexts, "step3"),
        position: "right"
      },
      {
        element: $(".ic-receipt")[1],
        intro: getTourStepText(parent.stepTexts, "step4"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector("#btn-vergaarbak"),
        intro: getTourStepText(parent.stepTexts, "step5"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector(".popup-button"),
        intro: getTourStepText(parent.stepTexts, "step6"),
        position: "right"
      },
      {
        element: document.querySelector("#btnCollection"),
        intro: getTourStepText(parent.stepTexts, "step7"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector("#linkNew"),
        intro: getTourStepText(parent.stepTexts, "step8"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector("#divSaveDocument"),
        intro: getTourStepText(parent.stepTexts, "step9"),
        position: "right",
        disableInteraction: false
      },
      {
        element: $(".filter-group")[parent.bookshelfElementIndex],
        intro: getTourStepText(parent.stepTexts, "step10"),
        position: "right",
        disableInteraction: false
      },
      {
        element: $("#sb_0")[0],
        intro: getTourStepText(parent.stepTexts, "step11"),
        position: "right"
      },
      {
        element: $("#sh_0")[0],
        intro: getTourStepText(parent.stepTexts, "step12"),
        position: "right"
      },
      {
        intro: getTourStepText(parent.stepTexts, "step13")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      skipLabel: tourLabel.cancel,
      nextLabel: tourLabel.next,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {

    });
    parent.tour.onbeforeexit(function () {
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      //set label of next button
      if (currentStep === 0) {
        parent.tour.setOption("nextLabel", tourLabel.start);
      } else {
        $(".introjs-nextbutton").text(tourLabel.next);
      }      
    });
    parent.tour.onbeforechange(function () {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      $(".top-bar").css("position", "absolute");
      switch (currentStep) {
        case 1:
          parent.onStart();
          $(".introjs-nextbutton").show();
          $(".introjs-skipbutton").show();
          break;
        case 2:
        case 11:
        case 12:
          $(".introjs-nextbutton").show();
          $(".introjs-skipbutton").show();
          break;
        case 3:
        case 8:
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          break;
        case 4:
          $(".filtered-info").css("position", "absolute");
          break;
        case 5:
          $(".introjs-nextbutton").show();
          $(".introjs-skipbutton").show();
          $("#container.popup-data-content").css("cssText", "height: 200px !important;");
          break;
        case 6:
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          $("#container.popup-data-content").css("cssText", "height: 200px !important;");
          break;
        case 7:
          $("#container.popup-data-content").css("cssText", "");
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          break;
        case 9:
          $(".introjs-nextbutton").hide();
          $(".introjs-skipbutton").hide();
          $(".top-bar").css("position", "fixed");
          if (isMobileView() && !$(".aside-filter").is(':visible')) {
            $(".show-filter").trigger("click");
            $(".aside-filter").css({ 'position': 'relative' });
          }
          break;
        case 10:
          if (isMobileView()) {
            filterClose();
            $(".aside-filter").css({ 'position': 'fixed' });
          }
          $(".filtered-info").css("position", "absolute");
          $(".introjs-nextbutton").show();
          $(".introjs-skipbutton").show();
          break;
        default:
      }
    });
    parent.tour.onafterchange(function () {
      var currentStep = parent.currentStep();
      if ($(".introjs-remindbutton").length > 0) {
        $(".introjs-remindbutton").off();
        $(".introjs-remindbutton").remove();
      }
      if ($(".introjs-nobutton").length > 0) {
        $(".introjs-nobutton").off();
        $(".introjs-nobutton").remove();
      }
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      setHeaderForTour(tourCode.Sources);
      //set label
      switch (currentStep) {
        case 0:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-remindbutton", tourLabel.remindMe, 1));
          $(".introjs-remindbutton").on("click", function () {
            parent.onRemind();
          });
          break;
        case 5:
        case 7:
          setOverlayForWebsiteTour();
          $(".introjs-skipbutton").text(tourLabel.stop);
          break;
        case 12:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-nobutton", tourLabel.no, 1));
          $(".introjs-nobutton").on("click", function () {
            parent.onComplete(true);
          });
          $(".introjs-donebutton").text(tourLabel.continueText);
          break;
        default:
          $(".introjs-skipbutton").text(tourLabel.stop);
      }
    });

    parent.tour.start();
    if (parent.isResumeTour) {
      parent.tour.goToStepNumber(parent.goToStepId);
      parent.goToStepId = 0;
      parent.isResumeTour = false;
    }
    parent.autoStart = false;
    parent.isRunning = true;
    parent.setReminder(false);

  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    $(".filtered-info").css("position", "fixed");
    $(".top-bar").css("position", "fixed");
    this.logComplete();
  },
  onRemind: function () {
    this.tour.exit();
    this.setReminder(true);
  },
  onContinue: function () {
    this.onComplete(true);
    setTimeout(function () { window.location = personalHomeUrl.toLowerCase() + "?tour=" + tourCode.PersonalHomepage.toUpperCase(); }, 1000);
  },
  onExit: function () {
    resetHeaderForTour(tourCode.Sources);
    this.isRunning = false;
  },
  setReminder: function (remindMe) {
    setTourReminder(tourCode.Sources, remindMe);
  },
  refresh: function () {
    this.tour.refresh();
  },
  logStart: function () {
    logStartTour(tourCode.Sources);
  },
  logComplete: function () {
    logCompleteTour(tourCode.Sources);
  },
  goToStepNumber: function (stepNumber) {
    this.tour.goToStepNumber(stepNumber);
  },
  tourExit: function () {
    this.isRunning = false;
    this.tour.exit();
  },
  isTourInvisible: function (isInvisible) {
    if (isInvisible) {
      $(".introjs-helperLayer, .introjs-tooltipReferenceLayer").addClass("introjs-hidden");
    } else {
      $(".introjs-helperLayer, .introjs-tooltipReferenceLayer").removeClass("introjs-hidden");
    }
  } 
};

var advanceSearchIntroTour = {
  tour: null,
  totalSteps: 17,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  goToStepId: null,
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && (RegExp("/search/comprehensive", "gi").test(window.location.pathname) && (parent.goToStepId === 1 || parent.goToStepId === 12)) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.AdvancedSearch))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.AdvancedSearch)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        element: document.querySelector("#txtSearchText"),
        intro: getTourStepText(parent.stepTexts, "step2"),
        position: "right"
      },
      {
        element: document.querySelectorAll(".form-data-row")[1],
        intro: getTourStepText(parent.stepTexts, "step3"),
        position: "right"
      },
      {
        element: document.querySelector("#select-must-occur"),
        intro: getTourStepText(parent.stepTexts, "step4"),
        position: "right"
      },
      {
        element: document.querySelector("#mustOccurForTour"),
        intro: getTourStepText(parent.stepTexts, "step5"),
        position: "right"
      },
      {
        element: document.querySelectorAll(".form-data-row")[2],
        intro: getTourStepText(parent.stepTexts, "step6"),
        position: "right"
      },
      {
        element: document.querySelectorAll(".form-data-row")[3],
        intro: getTourStepText(parent.stepTexts, "step7"),
        position: "right"
      },
      {
        element: document.querySelector("#isPreselectionEnableForTour"),
        intro: getTourStepText(parent.stepTexts, "step8"),
        position: "right"
      },
      {
        element: document.querySelector(".comprehensive-search-left"),
        intro: getTourStepText(parent.stepTexts, "step9"),
        position: isMobileView() ? "top" : "right"
      },
      {
        element: document.querySelector(".comprehensive-search-select"),
        intro: getTourStepText(parent.stepTexts, "step10"),
        position: "right"
      },
      {
        element: document.querySelector("#filter-group-Nederland"),
        intro: getTourStepText(parent.stepTexts, "step11"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector(".search-result-breadcrumb"),
        intro: getTourStepText(parent.stepTexts, "step12"),
        position: "top"
      },
      {
        element: document.querySelector("#btnCSSearch"),
        intro: getTourStepText(parent.stepTexts, "step13"),
        position: "right"
      },
      {
        element: document.querySelector("#btn-alert"),
        intro: getTourStepText(parent.stepTexts, "step14"),
        position: "right"
      },
      {
        element: document.querySelector(".preselection-link"),
        intro: getTourStepText(parent.stepTexts, "step15"),
        position: isMobileView() ? "bottom" : "right"
      },
      {
        element: document.querySelector("#thesaurus"),
        intro: getTourStepText(parent.stepTexts, "step16"),
        position: "right"
      },
      {
        intro: getTourStepText(parent.stepTexts, "step17")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      nextLabel: tourLabel.next,
      skipLabel: tourLabel.cancel,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false,
      scrollToElement: true
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {
    });
    parent.tour.onbeforeexit(function () {
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      //set label of next button
      if (currentStep === 0) {
        $(".introjs-nextbutton").text(tourLabel.start);
      } else {
        $(".introjs-nextbutton").text(tourLabel.next);
      }
    });
    parent.tour.onbeforechange(function () {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      $(".top-bar").css("position", "absolute");
      switch (currentStep) {
        case 1:
          parent.onStart();
          $(".introjs-nextbutton").show();
          break;
        case 4:
          $("#mustOccurForTour").css("cssText", "float: inherit; width: 66% !important;");
          $("#txtMustOccur").css("cssText", "width: 83% !important;");
          break;
        case 5:
          $("#txtMustOccur,#mustOccurForTour").removeAttr("style");
          break;
        case 8:
          if (isMobileView() && !$(".aside-filter").is(':visible')) {
            $(".show-filter").trigger("click");
            $(".aside-filter").css({ 'position': 'relative' });
            $(".navigationFilterLoader").hide();
          }
          parent.isNextSkipButtonVisible(true);
          break;
        case 10:
          parent.isNextSkipButtonVisible(false);
          break;
        case 11:
          if (isMobileView()) {
            filterClose();
            $(".aside-filter").css({ 'position': 'fixed' });
          }
          parent.isNextSkipButtonVisible(true);
          break;
        case 13:
          $(window).scrollTop(0);
          setHeaderForTour(tourCode.AdvancedSearch);
          break;
        case 15:
          parent.isNextSkipButtonVisible(true);
          break;
        default:
      }
    });
    parent.tour.onafterchange(function () {
      var currentStep = parent.currentStep();
      if ($(".introjs-remindbutton").length > 0) {
        $(".introjs-remindbutton").off();
        $(".introjs-remindbutton").remove();
      }
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      setHeaderForTour(tourCode.AdvancedSearch);
      //set label
      switch (currentStep) {
        case 0:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-remindbutton", tourLabel.remindMe, 1));
          $(".introjs-remindbutton").on("click", function () {
            parent.onRemind();
          });
          break;
        case 8:
          setTimeout(function () {
            $(window).scrollTop(0);
          }, 400);
          $(".introjs-skipbutton").text(tourLabel.stop);
          break;
        case 15:
          break;
        default:
          $(".introjs-skipbutton").text(tourLabel.stop);
      }
    });
    parent.tour.start();
    if (parent.goToStepId != null && parent.goToStepId > 0) {
      parent.tour.goToStepNumber(parent.goToStepId);
      parent.goToStepId = 0;
    }
    parent.isRunning = true;
    parent.setReminder(false);
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
    setTimeout(function () {
      window.location = window.comprehensiveSearchUrl.toLowerCase();
    }, 1000);
  },
  onRemind: function () {
    this.tour.exit();
    this.setReminder(true);
  },
  onContinue: function () {
    this.onComplete(false);
  },
  onExit: function () {
    resetHeaderForTour(tourCode.AdvancedSearch);
    this.isRunning = false;
  },
  setReminder: function (remindMe) {
    setTourReminder(tourCode.AdvancedSearch, remindMe);
  },
  logStart: function () {
    logStartTour(tourCode.AdvancedSearch);
  },
  logComplete: function () {
    logCompleteTour(tourCode.AdvancedSearch);
  },
  tourExit: function () {
    this.isRunning = false;
    this.tour.exit();
  },
  previousStep: function () {
    this.tour.previousStep();
  },
  goToStepNumber: function (step) {
    this.tour.goToStepNumber(step);
  },
  isNextSkipButtonVisible: function (isShow) {
    if (isShow) {
      $(".introjs-nextbutton").show();
      $(".introjs-skipbutton").show();
    } else {
      $(".introjs-nextbutton").hide();
      $(".introjs-skipbutton").hide();
    }
  }
};

var newslettersIntroTour = {
  tour: null,
  totalSteps: 28,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  goToStepId: null,
  isAlertNameExist: false,
  dossierId: 0,
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && (RegExp("/dossiers", "i").test(window.location.pathname) || (RegExp("/sources", "gi").test(window.location.pathname) && (parent.goToStepId === 16 || parent.goToStepId === 17))) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.Newsletters.toUpperCase()))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.Newsletters)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        element: document.querySelector("#btn-add-dossier"),
        intro: getTourStepText(parent.stepTexts, "step2"),
        position: "left",
        disableInteraction: false
      },
      {
        element: document.querySelector("#divSaveDocument"),
        intro: getTourStepText(parent.stepTexts, "step3"),
        position: "right",
        disableInteraction: false
      },
      {
        element: $(".dossier-result-box")[0],
        intro: getTourStepText(parent.stepTexts, "step4"),
        position: "left"
      },
      {
        element: $(".ic-mail")[0],
        intro: getTourStepText(parent.stepTexts, "step5"),
        position: "top",
        disableInteraction: false
      },
      {
        element: document.querySelector("#newsletter-sharing-type-accesslist"),
        intro: getTourStepText(parent.stepTexts, "step6"),
        position: "left"
      },
      {
        element: document.querySelector("#sharing-type-group"),
        intro: getTourStepText(parent.stepTexts, "step7"),
        position: "right",
        disableInteraction: false
      },
      {
        element: document.querySelector("#newsletter-sharing-type-subscription"),
        intro: getTourStepText(parent.stepTexts, "step8"),
        position: "top"
      },
      {
        element: document.querySelector("#btn-disabled-send-newsletter"),
        intro: getTourStepText(parent.stepTexts, "step9"),
        position: "top"
      },
      {
        element: document.querySelector("#btnPreviewNewsletter"),
        intro: getTourStepText(parent.stepTexts, "step10"),
        position: "top"
      },
      {
        intro: getTourStepText(parent.stepTexts, "step11")
      },
      {
        intro: getTourStepText(parent.stepTexts, "step12")
      },
      {
        element: $(".bell-tour")[0],
        intro: getTourStepText(parent.stepTexts, "step13"),
        position: "top"
      },
      {
        intro: getTourStepText(parent.stepTexts, "step14")
      },
      {
        intro: getTourStepText(parent.stepTexts, "step15")
      },
      {
        element: $(".bell-tour")[0],
        intro: getTourStepText(parent.stepTexts, "step16"),
        position: "top",
        disableInteraction: false
      },
      {
        element: document.querySelectorAll(".popup-form-row")[0],
        intro: getTourStepText(parent.stepTexts, "step17"),
        position: "left",
        disableInteraction: false
      },
      {
        element: document.querySelectorAll(".popup-form-row")[0],
        intro: getTourStepText(parent.stepTexts, "step18"),
        position: "left",
        disableInteraction: false
      },
      {
        element: document.querySelector(".slide-toggle"),
        intro: getTourStepText(parent.stepTexts, "step19"),
        position: "left",
        disableInteraction: false
      },
      {
        element: document.querySelectorAll(".checkboxradio")[1],
        intro: getTourStepText(parent.stepTexts, "step20"),
        position: "left",
        disableInteraction: false
      },
      {
        element: document.querySelectorAll(".checkboxradio")[2],
        intro: getTourStepText(parent.stepTexts, "step21"),
        position: "left",
        disableInteraction: false
      },
      {
        element: document.querySelector("#newsletter-name"),
        intro: getTourStepText(parent.stepTexts, "step22"),
        position: (isMobileView() || isTabletView()) ? "top" : "left",
        disableInteraction: false
      },
      {
        element: document.querySelector("#sub-dossier"),
        intro: getTourStepText(parent.stepTexts, "step23"),
        position: (isMobileView() || isTabletView()) ? "top" : "left",
        disableInteraction: false
      },
      {
        element: document.querySelector(".create-subdossier-width"),
        intro: getTourStepText(parent.stepTexts, "step24"),
        position: (isMobileView() || isTabletView()) ? "top" : "right",
        disableInteraction: false
      },
      {
        element: document.querySelector("#add-connection-block"),
        intro: getTourStepText(parent.stepTexts, "step25"),
        position: (isMobileView() || isTabletView()) ? "top" : "right"
      },
      {
        element: document.querySelector("#btnSaveAlert"),
        intro: getTourStepText(parent.stepTexts, "step26"),
        position: (isMobileView() || isTabletView()) ? "top" : "left",
        disableInteraction: false
      },
      {
        intro: getTourStepText(parent.stepTexts, "step27")
      },
      {
        intro: getTourStepText(parent.stepTexts, "step28")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      skipLabel: tourLabel.cancel,
      nextLabel: tourLabel.next,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false,
      scrollToElement: true
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {
      if ($(".introjs-showElement").find(".view-more").length > 0) {
        $(".introjs-showElement").find(".view-more").removeAttr("style");
      }
      if ($(".introjs-showElement").find(".tags-outer").length > 0) {
        $(".introjs-showElement").find(".tags-outer").removeAttr("style");
      }
      parent.isRunning = false;
      setTimeout(function () { window.location = dossierResultUrl.toLowerCase(); }, 100);
    });
    parent.tour.onbeforeexit(function () {
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      //set label of next button
      if (currentStep === 0) {
        parent.tour.setOption("nextLabel", tourLabel.start);
      } else {
        $(".introjs-nextbutton").text(tourLabel.next);
      }
    });
    parent.tour.onbeforechange(function () {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      $(".top-bar").css("position", "absolute");
      switch (currentStep) {
        case 1:
          parent.onStart();
          break;
        case 2:
          $("#divSaveDocument").css("position", "absolute");
          break;
        case 5:
          if (isMobileView()) {
            $(".popup").css("top", ($("header").height() + 10));
          } else {
            $(".popup").css("top", ($(window).height() / 2 - $("#light-box-dossier-share").height() / 2 + jQuery(window).scrollTop()));
          }
          resetHeaderForTour(tourCode.Newsletters);
          break;
        case 6:
        case 7:
        case 8:
        case 9:
          resetHeaderForTour(tourCode.Newsletters);
          break;
        case 10:
        case 26:
          $(".popup").remove();
          $("#fade").hide();
          break;
        default:
      }
    });
    parent.tour.onafterchange(function () {
      var currentStep = parent.currentStep();
      if ($(".introjs-remindbutton").length > 0) {
        $(".introjs-remindbutton").off();
        $(".introjs-remindbutton").remove();
      }
      if ($(".introjs-nobutton").length > 0) {
        $(".introjs-nobutton").off();
        $(".introjs-nobutton").remove();
      }
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      setHeaderForTour(tourCode.Newsletters);
      //set label
      var obj;
      switch (currentStep) {
        case 0:
          $(".introjs-tooltipbuttons").append(getCustomButton("introjs-remindbutton", tourLabel.remindMe, 1));
          $(".introjs-remindbutton").on("click", function () {
            parent.onRemind();
          });
          break;
        case 1:
          parent.isNextSkipButtonVisible(false);
          break;
        case 2:
          parent.isNextSkipButtonVisible(false);
          setOverlayForWebsiteTour();
          $(".popup").css("border", "none");
          break;
        case 3:
          if ($(".introjs-showElement").find(".view-more").length > 0) {
            $(".introjs-showElement").find(".view-more").css("pointer-events", "none");
          }
          if ($(".introjs-showElement").find(".tags-outer").length > 0) {
            $(".introjs-showElement").find(".tags-outer").css("pointer-events", "none");
          }
          parent.isNextSkipButtonVisible(true);
          break;
        case 4:
          $(".tags-outer").css("pointer-events", "auto");
          parent.isNextSkipButtonVisible(false);
          break;
        case 5:
          setOverlayForWebsiteTour();
          parent.isNextSkipButtonVisible(true);
          break;
        case 6:
          parent.isNextSkipButtonVisible(false);
          break;
        case 7:
        case 8:
        case 9:
        case 10:
        case 11:
        case 12:
        case 13:
        case 14:
          parent.isNextSkipButtonVisible(true);
          break;
        case 15:
          if (!RegExp("/sources", "gi").test(window.location.pathname)) {
            window.location = sourceUrl.toLowerCase() + "?tour=" + tourCode.Newsletters.toUpperCase();
            parent.tourExit();
          }
          parent.isNextSkipButtonVisible(false);
          break;
        case 16:
          parent.isNextSkipButtonVisible(true);
          break;
        case 17:
          if (parent.dossierId === 0) {
            parent.getDossierName();
          }
          var textAlertName = $("#txt_Name");
          if (textAlertName.val().trim() === "") {
            textAlertName.focus();
            parent.previousStep();
          } else {
            parent.isAlertExist(textAlertName.val().trim().toLowerCase());
            if (parent.isAlertNameExist === true) {
              textAlertName.focus();
              parent.isNextSkipButtonVisible(true);
            } else {
              parent.isNextSkipButtonVisible(false);
              parent.goToStepNumber(19);
            }
          }
          break;
        case 18:
          textAlertName = $("#txt_Name");
          if (textAlertName.val().trim() === "") {
            textAlertName.focus();
            parent.previousStep();
          } else {
            parent.isAlertExist(textAlertName.val().trim().toLowerCase());
            if (parent.isAlertNameExist === true) {
              textAlertName.focus();
              parent.previousStep();
            } else {
              parent.isNextSkipButtonVisible(false);
            }
          }
          break;
        case 19:
          $("#IsEmail").focus();
          parent.isNextSkipButtonVisible(false);
          break;
        case 20:
          $("#IsNewsletter").focus();
          break;
        case 21:
          obj = $(".introjs-helperLayer");
          obj.css("height", isMobileView() ? "75px" : "35px");
          $("#DossierId_1").focus();
          $("#DossierId_1 option").prop("disabled", true);
          $("#DossierId_1 option[value='" + parent.dossierId + "']").prop("disabled", false);
          break;
        case 22:
          obj = $(".introjs-helperLayer");
          obj.css("height", isMobileView() ? "75px" : "35px");
          var tophelperLayer = parseInt(obj.css("top").replace("px", "")) + (isMobileView() ? 50 : 35);
          obj.css("top", tophelperLayer + "px");
          break;
        case 23:
          $(".create-subdossier-textbox").focus();
          parent.isNextSkipButtonVisible(true);
          break;
        case 24:
          var textCreateSubDossier = $(".create-subdossier-textbox");
          if (textCreateSubDossier.val().trim() === "") {
            textCreateSubDossier.focus();
            parent.previousStep();
          } else {
            parent.isNextSkipButtonVisible(true);
          }
          break;
        case 25:
          parent.isNextSkipButtonVisible(false);
          break;
        case 26:
          parent.isNextSkipButtonVisible(true);
          break;
        case 27:
          $(".introjs-skipbutton").text(tourLabel.closeTour);
          $(".introjs-nextbutton").hide();
          break;
        default:
          $(".introjs-skipbutton").text(tourLabel.stop);
      }
    });
    parent.tour.start();
    if (parent.goToStepId != null && parent.goToStepId > 0) {
      parent.tour.goToStepNumber(parent.goToStepId);
    }
    parent.isRunning = true;
    parent.setReminder(false);
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  onStart: function () {
    setHeaderForTour(tourCode.Newsletters);
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
  },
  onRemind: function () {
    this.tour.exit();
    this.setReminder(true);
  },
  onContinue: function () {
    this.onComplete(true);
    this.goToStepId = null;
    setTimeout(function () { window.location = dossierResultUrl.toLowerCase(); }, 1000);
  },
  setReminder: function (remindMe) {
    setTourReminder(tourCode.Newsletters, remindMe);
  },
  onExit: function () {
    resetHeaderForTour(tourCode.Newsletters);
    this.isRunning = false;
  },
  logStart: function () {
    logStartTour(tourCode.Newsletters);
  },
  logComplete: function () {
    logCompleteTour(tourCode.Newsletters);
  },
  goToStepNumber: function (stepNumber) {
    this.tour.goToStepNumber(stepNumber);
  },
  tourExit: function () {
    this.isRunning = false;
    this.tour.exit();
  },
  isNextSkipButtonVisible: function (isShow) {
    if (isShow) {
      $(".introjs-nextbutton").show();
      $(".introjs-skipbutton").show();
    } else {
      $(".introjs-nextbutton").hide();
      $(".introjs-skipbutton").hide();
    }
  },
  previousStep: function () {
    this.tour.previousStep();
  },
  isAlertExist: function (alertName) {
    $.ajax({
      type: "POST",
      url: isAlertExistUrl,
      data: addRequestVerificationToken({ alertName: alertName }),
      dataType: "json",
      async: false,
      success: function (result) {
        newslettersIntroTour.isAlertNameExist = result;
      }
    });
  },
  getDossierName: function () {
    $.ajax({
      type: "GET",
      url: getLastDossierIdUrl,
      dataType: "json",
      async: true,
      success: function (result) {
        newslettersIntroTour.dossierId = result;
      }
    });
  }
};

var infoPanelIntroTour = {
  tour: null,
  totalSteps: 4,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && (RegExp("/personalhome", "gi").test(window.location.pathname)) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.InfoPanel))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.InfoPanel)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        element: document.querySelector(".info-panel-main-menu"),
        intro: getTourStepText(parent.stepTexts, "step2"),
        position: "left",
        disableInteraction: false
      },
      {
        element: document.querySelector("#info-panel"),
        intro: getTourStepText(parent.stepTexts, "step3"),
        position: "left"
      },
      {
        intro: getTourStepText(parent.stepTexts, "step4")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      skipLabel: tourLabel.cancel,
      nextLabel: tourLabel.next,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false,
      scrollToElement: true
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {

    });
    parent.tour.onbeforeexit(function () {
      parent.clearAllMenuSelection();
      if (!$(".topmenu-mobile").is(":visible")) {
        $(".topnav-dropdown").hide();
      }
      if ($(".info-panel").is(":visible")) {
        $(".info-panel-close").css('pointer-events', 'auto');
        setHeaderForTour(tourCode.InfoPanel);
      }
      parent.onExit();
    });
    parent.tour.onexit(function () {
      if ($(".info-panel").is(":visible")) {
        $(".info-panel-close").trigger("click");
      }
      $(window).scrollTop(0);
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      //set label of next button
      if (currentStep === 0) {
        parent.tour.setOption("nextLabel", tourLabel.start);
      } else {
        $(".introjs-nextbutton").text(tourLabel.next);
      }
    });
    parent.tour.onbeforechange(function (targetElement) {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      setHeaderForTour(tourCode.InfoPanel);
      switch (currentStep) {
        case 1:
          if ($(".topmenu-mobile").is(":visible") && !$("#top-navigation").is(":visible") && RegExp("/personalhome", "gi").test(window.location.pathname)) {
            $(".topmenu-mobile").trigger("click");
          }
          parent.isNextSkipButtonVisible(false);
          parent.highlightMenu(targetElement);
          if ($(".info-panel-float").is(":visible")) {
            $(".info-panel-main-menu").css("cssText", "z-index:10000000 !important;");
            $(".introjs-helperLayer").css("opacity", "0.5");
          }
          parent.onStart();
          break;
        case 2:
          parent.isNextSkipButtonVisible(true);
          break;
        case 3:
          if ($(".info-panel").is(":visible")) {
            $(".info-panel-close").trigger("click");
          }
          $(".introjs-nextbutton").hide();
          break;
        default:
      }
    });
    parent.tour.onafterchange(function () {
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      var currentStep = parent.currentStep();
      switch (currentStep) {
        case 1:
          if ($(".info-panel-float").is(":visible")) {
            $(".info-panel-main-menu").css("cssText", "z-index:10000000 !important;");
            $(".introjs-helperLayer").css("opacity", "0.5");
          }
          break;
        case 2:
          if ($(".introjs-showElement").find(".info-panel-close").length > 0) {
            $(".introjs-showElement").find(".info-panel-close").css("pointer-events", "none");
          }
          break;
        case 3:
          $(".info-panel-close").css("pointer-events", "auto");
          break;
        default:
      }
    });
    parent.tour.start();
    parent.isRunning = true;
    parent.setReminder(false);
  },
  setReminder: function (remindMe) {
    if (getParameterByName("tour").toUpperCase() === tourCode.InfoPanel) {
      setTourReminder(tourCode.InfoPanel, remindMe);
    }
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  highlightMenu: function (targetElement) {
    this.clearAllMenuSelection();
  },
  clearAllMenuSelection: function () {
    $("#top-navigation").find("li").removeClass("active");
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
  },
  onContinue: function () {
    this.onComplete(false);
  },
  onExit: function () {
    resetHeaderForTour(tourCode.InfoPanel);
    this.isRunning = false;
  },
  logStart: function () {
    logStartTour(tourCode.InfoPanel);
  },
  logComplete: function () {
    logCompleteTour(tourCode.InfoPanel);
  },
  isNextSkipButtonVisible: function (isShow) {
    if (isShow) {
      $(".introjs-nextbutton").show();
      $(".introjs-skipbutton").show();
    } else {
      $(".introjs-nextbutton").hide();
      $(".introjs-skipbutton").hide();
    }
  }
};

var academicBookshopBasicIntroTour = {
  tour: null,
  totalSteps: 1,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  isUniversityUser: false,
  isAlumniCompanyUser: false,
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && (RegExp("/personalhome", "gi").test(window.location.pathname)) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.AcademicBookshopBasic)) || !(parent.isUniversityUser || parent.isAlumniCompanyUser)) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.AcademicBookshopBasic)) {
        return;
      }
    }
    var steps = [{
      intro: getTourStepText(parent.stepTexts, "step1")
    }];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      skipLabel: tourLabel.cancel,
      nextLabel: tourLabel.next,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false,
      scrollToElement: true
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
      setTimeout(function () { window.location = personalHomeUrl.toLowerCase(); }, 1000);
    });
    parent.tour.onskip(function () { });
    parent.tour.onbeforeexit(function () {
      parent.clearAllMenuSelection();
      parent.onExit();
    });
    parent.tour.onexit(function () {
      $(window).scrollTop(0);
    });
    parent.tour.onchange(function () { });
    parent.tour.onbeforechange(function () {
      var currentStep = parent.currentStep();
      setHeaderForTour(tourCode.AcademicBookshopBasic);
      if (currentStep === 0) {
        parent.onStart();
      }
    });
    parent.tour.onafterchange(function () {
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
    });
    parent.tour.start();
    parent.isRunning = true;
    parent.setReminder(false);
  },
  setReminder: function (remindMe) {
    if (getParameterByName("tour").toUpperCase() === tourCode.AcademicBookshopBasic) {
      setTourReminder(tourCode.AcademicBookshopBasic, remindMe);
    }
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  clearAllMenuSelection: function () {
    $("#top-navigation").find("li").removeClass("active");
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
  },
  onContinue: function () {
    this.onComplete(false);
  },
  onExit: function () {
    resetHeaderForTour(tourCode.AcademicBookshopBasic);
    this.isRunning = false;
  },
  logStart: function () {
    logStartTour(tourCode.AcademicBookshopBasic);
  },
  logComplete: function () {
    logCompleteTour(tourCode.AcademicBookshopBasic);
  }
};

var academicBookshopIntroTour = {
  tour: null,
  totalSteps: 4,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  goToStepId: 0,
  isResumeTour: false,
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && (RegExp("/bookshop/order", "gi").test(window.location.pathname) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.AcademicBookshop )))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.AcademicBookshop)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        element: document.querySelector(".bookshop-submenu"),
        intro: getTourStepText(parent.stepTexts, "step2"),
        position: "bottom"
      },
      {
        intro: getTourStepText(parent.stepTexts, "step3")
      },
      {
        intro: getTourStepText(parent.stepTexts, "step4")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      skipLabel: tourLabel.cancel,
      nextLabel: tourLabel.next,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {

    });
    parent.tour.onbeforeexit(function () {
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      //set label of next button
      if (currentStep === 0) {
        parent.tour.setOption("nextLabel", tourLabel.start);
      } else {
        $(".introjs-nextbutton").text(tourLabel.next);
      }
    });
    parent.tour.onbeforechange(function () {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      $(".top-bar").css("position", "absolute");
      if (currentStep === 1) {
        parent.onStart();
        $(".introjs-nextbutton").show();
        $(".introjs-skipbutton").show();
      }
    });
    parent.tour.onafterchange(function () {
      var currentStep = parent.currentStep();
      if ($(".introjs-remindbutton").length > 0) {
        $(".introjs-remindbutton").off();
        $(".introjs-remindbutton").remove();
      }
      if ($(".introjs-nobutton").length > 0) {
        $(".introjs-nobutton").off();
        $(".introjs-nobutton").remove();
      }
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      setHeaderForTour(tourCode.AcademicBookshop);
      //set label
      if (currentStep === 3) {
        $(".introjs-skipbutton").text(tourLabel.closeTour);
        $(".introjs-nextbutton").hide();
      } else {
        $(".introjs-skipbutton").text(tourLabel.cancel);
      }
    });
    parent.tour.start();
    parent.autoStart = false;
    parent.isRunning = true;
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
  },
  onContinue: function () {
    this.onComplete(false);
  },
  onExit: function () {
    resetHeaderForTour(tourCode.AcademicBookshop);
    this.isRunning = false;
  },
  refresh: function () {
    this.tour.refresh();
  },
  logStart: function () {
    logStartTour(tourCode.AcademicBookshop);
  },
  logComplete: function () {
    logCompleteTour(tourCode.AcademicBookshop);
  },
  goToStepNumber: function (stepNumber) {
    this.tour.goToStepNumber(stepNumber);
  },
  tourExit: function () {
    this.isRunning = false;
    this.tour.exit();
  }
};

var justiBotIntroTour = {
  tour: null,
  totalSteps: 12,
  stepTexts: null,
  isRunning: false,
  autoStart: false,
  goToStepId: null,
  isEnabled: false,
  searchDescription: "John was bier aan het drinken bij een restaurant in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan hij het restaurant aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten.",
  start: function () {
    var parent = this;
    var tourQueryString = getParameterByName("tour");
    if (!parent.isEnabled || parent.isRunning || !(parent.stepTexts !== null && parent.stepTexts.length >= parent.totalSteps && (RegExp("/personalhome", "gi").test(window.location.pathname) || (RegExp("/search", "gi").test(window.location.pathname) && (parent.goToStepId === 12))) && (parent.autoStart || tourQueryString.toUpperCase() === tourCode.JustiBot))) {
      return;
    }
    if (!parent.autoStart) {
      if (!isActiveTour(tourCode.JustiBot)) {
        return;
      }
    }
    var steps = [
      {
        intro: getTourStepText(parent.stepTexts, "step1")
      },
      {
        intro: getTourStepText(parent.stepTexts, "step2")
      },
      {
        element: document.querySelector("#menu-query-assistant"),
        intro: getTourStepText(parent.stepTexts, "step3"),
        position: "bottom",
        disableInteraction: false
      },
      {
        element: document.querySelector("#query-assistant"),
        intro: getTourStepText(parent.stepTexts, "step4"),
        position: "left"
      },
      {
        element: document.querySelector("#query-assistant-search-description"),
        intro: getTourStepText(parent.stepTexts, "step5"),
        position: "left"
      },
      {
        element: document.querySelector("#get-suggestions"),
        intro: getTourStepText(parent.stepTexts, "step6"),
        position: isDesktopView() ? "left" : "top",
        disableInteraction: false
      },
      {
        element: document.querySelector("#boolean-query-filters"),
        intro: getTourStepText(parent.stepTexts, "step7"),
        position: "left"
      },
      {
        element: document.querySelector("#new-search-keyword"),
        intro: getTourStepText(parent.stepTexts, "step8"),
        position: "left"
      },
      {
        element: document.querySelector("#show-all-query-terms"),
        intro: getTourStepText(parent.stepTexts, "step9"),
        position: "left",
        disableInteraction: false
      },
      {
        element: document.querySelector("#law-areas"),
        intro: getTourStepText(parent.stepTexts, "step10"),
        position: "left"
      },
      {
        element: document.querySelector("#execute-search"),
        intro: getTourStepText(parent.stepTexts, "step11"),
        position: "left",
        disableInteraction: false
      },
      {
        intro: getTourStepText(parent.stepTexts, "step12")
      }
    ];
    parent.tour = introJs();
    parent.tour.setOptions({
      steps: steps,
      showStepNumbers: false,
      exitOnOverlayClick: false,
      keyboardNavigation: false,
      hidePrev: true,
      hideNext: true,
      exitOnEsc: false,
      disableInteraction: true,
      skipLabel: tourLabel.cancel,
      nextLabel: tourLabel.next,
      doneLabel: tourLabel.closeTour,
      tooltipClass: "li-introjs-tooltip",
      showProgress: true,
      showBullets: false,
      scrollToElement: true
    });
    parent.tour.oncomplete(function () {
      parent.onContinue();
    });
    parent.tour.onskip(function () {
      var queryAssistant = $("#query-assistant");
      if (queryAssistant.is(":visible")) {
        queryAssistant.css("position", "");
        if (isMobileView()) {
          queryAssistant.css("display", "block");
        }
      }
    });
    parent.tour.onbeforeexit(function () {
      parent.onExit();
    });
    parent.tour.onchange(function () {
      var currentStep = parent.currentStep();
      if (currentStep === 0) {
        parent.tour.setOption("nextLabel", tourLabel.start);
      } else {
        $(".introjs-nextbutton").text(tourLabel.next);
      }
    });
    parent.tour.onbeforechange(function () {
      var currentStep = parent.currentStep();
      $(".introjs-prevbutton").hide();
      parent.isNextSkipButtonVisible(true);
      if (currentStep === 1) {
        parent.onStart();
        if ($(".topmenu-mobile").is(":visible")) {
          $(".topmenu-mobile").trigger("click");
        }
      } else if (currentStep === 4) {
        $("#query-assistant").css("position", "absolute");
      }
    });
    parent.tour.onafterchange(function (targetElement) {
      var currentStep = parent.currentStep();
      if ($(".introjs-nextbutton").length > 0) {
        $(".introjs-nextbutton").addClass("bg-secondary-imp");
      }
      if ($(".introjs-donebutton").length > 0) {
        $(".introjs-donebutton").addClass("bg-secondary-imp");
      }
      setHeaderForTour(tourCode.JustiBot);
      switch (currentStep) {
        case 2:
          parent.isNextSkipButtonVisible(false);
          $(targetElement).addClass("bg-primary").css("padding", "0");
          break;
        case 3:
          $("#query-assistant-result").hide();
          if (isMobileView()) {
            $("html, body").animate({ scrollTop: 0 }, 500);
          }
          break;
        case 5:
          parent.isNextSkipButtonVisible(false);
          if ($("#search-description").val() === null || $("#search-description").val() === "") {
            $("#search-description").val(window.removeUnsafeCharacter(parent.searchDescription));
          }
          break;
        case 6:
          if (!$("#suggested-query-terms").is(":visible")) {
            parent.previousStep();
          } else if (isMobileView()) {
            $("#query-assistant").css("display", "table");
          }
          break;
        case 8:
          parent.isNextSkipButtonVisible(false);
          if (!$("#show-all-query-terms").is(":visible")) {
            parent.nextStep();
          }
          break;
        case 9:
          parent.isHideTour(false);
          break;
        case 10:
          parent.isNextSkipButtonVisible(false);
          break;
        case 11:
          $(".introjs-skipbutton").text(tourLabel.closeTour);
          break;
        default:
          $(".introjs-skipbutton").text(tourLabel.cancel);
      }
    });
    parent.tour.start();
    if (parent.goToStepId != null && parent.goToStepId > 0) {
      parent.tour.goToStepNumber(parent.goToStepId);
    }
    parent.isRunning = true;
  },
  currentStep: function () {
    return this.tour !== null ? this.tour._currentStep : 0;
  },
  nextStep: function () {
    this.tour.nextStep();
  },
  onStart: function () {
    this.logStart();
  },
  onComplete: function (exitTour) {
    if (exitTour) {
      this.tour.exit();
    }
    this.logComplete();
  },
  onContinue: function () {
    this.onComplete(false);
  },
  onExit: function () {
    resetHeaderForTour(tourCode.JustiBot);
    this.isRunning = false;
  },
  refresh: function () {
    this.tour.refresh();
  },
  logStart: function () {
    logStartTour(tourCode.JustiBot);
  },
  logComplete: function () {
    logCompleteTour(tourCode.JustiBot);
  },
  goToStepNumber: function (stepNumber) {
    this.tour.goToStepNumber(stepNumber);
  },
  tourExit: function () {
    this.isRunning = false;
    this.tour.exit();
  },
  isNextSkipButtonVisible: function (isShow) {
    if (isShow) {
      $(".introjs-nextbutton").show();
      $(".introjs-skipbutton").show();
    } else {
      $(".introjs-nextbutton").hide();
      $(".introjs-skipbutton").hide();
    }
  },
  previousStep: function () {
    this.tour.previousStep();
  },
  isHideTour: function (isHide) {
    if (isHide) {
      $(".introjs-helperLayer, .introjs-tooltipReferenceLayer").addClass("introjs-hidden");
    } else {
      $(".introjs-helperLayer, .introjs-tooltipReferenceLayer").removeClass("introjs-hidden");
    }
  }
};

function startTour() {
  mainPageIntroTour.start();
  alertPageIntroTour.start();
  searchIntroTour.start();
  tourOverviewIntroTour.start();
  dossiersIntroTour.start();
  personalHomepageIntroTour.start();
  advanceSearchIntroTour.start();
  newslettersIntroTour.start();
  infoPanelIntroTour.start();
  academicBookshopBasicIntroTour.start();
  academicBookshopIntroTour.start();
  justiBotIntroTour.start();
}

function getCustomButton(className, text, tabindex) {
  return "<a class=\"introjs-button " + className + "\" role=\"button\" tabindex=\"" + tabindex + "\">" + text + "</a>";
}

function logStartTour(tourCode) {
  $.ajax({
    type: "POST",
    url: logStartTourUrl,
    data: addRequestVerificationToken({ tourCode: tourCode }),
    dataType: "json",
    async: true
  });
}

function logCompleteTour(tourCode) {
  $.ajax({
    type: "POST",
    url: logCompleteTourUrl,
    data: addRequestVerificationToken({ tourCode: tourCode }),
    dataType: "json",
    async: true
  });
}

function setTourReminder(tourCode, remindMe) {
  $.ajax({
    type: "POST",
    url: setTourReminderUrl,
    data: addRequestVerificationToken({ tourCode: tourCode, remindMe: remindMe }),
    dataType: "json",
    async: true
  });
}

function getTourStepText(steps, key) {
  if (steps !== undefined && steps !== null) {
    for (var i = 0, len = steps.length; i < len; i++) {
      if (steps[i].key === key) {
        return steps[i].text;
      }
    }
  }
  return key;
}

function resetHeaderForTour(currentTourCode) {
  switch (currentTourCode) {
    case tourCode.MainPage:
    case tourCode.TourOverview:
    case tourCode.AcademicBookshopBasic:
    case tourCode.JustiBot:
      $(".top-bar").css("position", $(".topmenu-mobile").is(":visible") ? "" : "fixed");
      break;
    case tourCode.Dossiers:
    case tourCode.Sources:
      $(".filtered-info").css("position", "fixed");
      $(".top-bar").css("position", $(".topmenu-mobile").is(":visible") ? "" : "fixed");
      break;
    case tourCode.AlertPage:
      $(".top-bar,.new-logo,#menu-awareness").removeAttr("style");
      $(".filtered-info,.top-bar").css("position", $(".topmenu-mobile").is(":visible") ? "" : "fixed");
      $(".new-logo,#menu-awareness").removeClass("bg-primary");
      break;
    case tourCode.AdvancedSearch:
      $("#txtMustOccur,#mustOccurForTour,.filtered-info").removeAttr("style");
      $(".filtered-info,.top-bar").css("position", $(".topmenu-mobile").is(":visible") ? "" : "fixed");
      break;
    case tourCode.Newsletters:
      $(".filtered-info").css("position", "fixed");
      $(".top-bar").css("position", $(".topmenu-mobile").is(":visible") ? "" : "fixed");
      if (!isDesktopView()) {
        $('article[data-header=sticky]').css({ position: "relative", top: "", left: "", width: "" });
      }
      if ($(".introjs-showElement").find(".view-more").length > 0) {
        $(".introjs-showElement").find(".view-more").removeAttr("style");
      }
      if ($(".introjs-showElement").find(".tags-outer").length > 0) {
        $(".introjs-showElement").find(".tags-outer").removeAttr("style");
      }
      break;
    default:
  }
}

function setHeaderForTour(currentTourCode) {
  switch (currentTourCode) {
    case tourCode.MainPage:
    case tourCode.InfoPanel:
    case tourCode.TourOverview:
    case tourCode.AcademicBookshopBasic:
    case tourCode.JustiBot:
      $(".top-bar").css("position", "absolute");
      break;
    case tourCode.Dossiers:
      $(".filtered-info").css("position", "absolute");
      break;
    case tourCode.AlertPage:
      $(".filtered-info").css("position", "absolute");
      break;
    case tourCode.AdvancedSearch:
      $(".filtered-info").css("position", "absolute");
      break;
    case tourCode.Newsletters:
      $(".filtered-info").css("position", "absolute");
      break;
    case tourCode.Sources:
      $(".filtered-info").css("position", "absolute");
      break;
    case tourCode.AcademicBookshop:
      $(".filtered-info").css("position", "absolute");
      break;
    default:
  }
}

function setOverlayForWebsiteTour() {
  $(".popup").css("border", "1px solid black");
  $("#fade").css("display", "none");
  $(".introjs-overlay").css("opacity", "0.5");
}

function isActiveTour(tourCode) {
  var isActive = false;
  $.ajax({
    type: 'GET',
    url: isActiveTourUrl,
    cache: false,
    async: false,
    data: { websiteTourCode: tourCode },
    success: function (result) {
      isActive = result;
    }
  });
  return isActive;
}