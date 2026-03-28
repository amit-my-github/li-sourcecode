var isEligibleUnderUsageCriteriaUrl = "";
var npsUsageCriteria = null;

(function ($) {
  function feedbackCampaignUsageCriteria(options) {
    var defaults = {
      hasNPSCampaignInitiated: false,
      isEligibleUnderUsageCriteria: false,
      checkEligibleUsageCriteria: false,
      isIntervalSet: false,
      sessionEventDetails: new CurrentSessionEventDetails(),
      timer: null,
      time: 120000,
      usageCriteriaTriggeredPoint: null
    }

    var feedbackCampaignCriteria = this;

    feedbackCampaignCriteria.settings = {}

    function init() {
      feedbackCampaignCriteria.settings = $.extend({}, defaults, options);
    }

    init();
  }

  $.FeedbackCampaignUsageCriteria = feedbackCampaignUsageCriteria;

  $.FeedbackCampaignUsageCriteria.prototype = {
    npsTriggerType: {
      search: "SEARCH_RESULT",
      alert: "ALERT",
      dossier: "DOSSIER",
      source: "SOURCE"
    },

    updateTime: function () {
      this.settings.sessionEventDetails.lastEventLoggedTime = new Date();
      if (window.triggeredFrom !== this.npsTriggerType.search) {
        npsUsageCriteria.clearVariableInterval();
        npsUsageCriteria.setVariableInterval();
      }
    },

    usageCriteriaTriggeredPointType: {
      searchWithFilter: "SEARCH_WITH_FILTER",
      searchWithoutFilter: "SEARCH_WITHOUT_FILTER"
    },

    usageCriteriaType: {
      QueryCount: "QC",
      FilterCount: "FC",
      DocumentCount: "DC",
      PaginationCount: "PC"
    },

    updateEventCount: function (type) {
      var npsObject = this.settings.sessionEventDetails;
      switch (type) {
        case this.usageCriteriaType.QueryCount:
          npsObject.queryCount = npsObject.queryCount + 1;
          break;
        case this.usageCriteriaType.FilterCount:
          npsObject.filterCount = npsObject.filterCount + 1;
          break;
        case this.usageCriteriaType.DocumentCount:
          npsObject.documentCount = npsObject.documentCount + 1;
          break;
        case this.usageCriteriaType.PaginationCount:
          npsObject.paginationCount = npsObject.paginationCount + 1;
          break;
      }
      this.updateTime();
    },

    isUserEligibleForUsageCriteria: function () {
      var sessionCriteria = this.settings;
      var sessionEventDetails = sessionCriteria.sessionEventDetails;
      if (sessionCriteria.hasNPSCampaignInitiated && sessionCriteria.isEligibleUnderUsageCriteria && window.triggeredFrom !== null) {
        if (window.triggeredFrom === this.npsTriggerType.search) {
          var searchWithoutFilter = sessionEventDetails.queryCount === 2 && sessionEventDetails.documentCount >= 2 && sessionEventDetails.paginationCount <= 2;
          var searchWithFilter = sessionEventDetails.queryCount >= 1 && sessionEventDetails.documentCount >= 3 && sessionEventDetails.filterCount >= 1 && sessionEventDetails.paginationCount <= 1;
          if (searchWithoutFilter) {
            sessionCriteria.usageCriteriaTriggeredPoint = this.usageCriteriaTriggeredPointType.searchWithoutFilter;
          }
          if (searchWithFilter) {
            sessionCriteria.usageCriteriaTriggeredPoint = this.usageCriteriaTriggeredPointType.searchWithFilter;
          }
          return (
            this.getTimeDifference(sessionEventDetails.sessionStartedTime, true) >= 2 && (searchWithoutFilter || searchWithFilter) && this.getTimeDifference(sessionEventDetails.lastEventLoggedTime, false) >= 12);
        }
        else {
          return this.getTimeDifference(sessionEventDetails.lastEventLoggedTime, false) >= 8 && !(($(sessionCriteria.lightBoxId) !== undefined && $(sessionCriteria.lightBoxId) !== null && $(sessionCriteria.lightBoxId).is(":visible")) || ($(sessionCriteria.lightBoxClass) !== undefined && $(sessionCriteria.lightBoxClass) !== null && $(sessionCriteria.lightBoxClass).is(":visible")));
        }
      }
      else {
        return false;
      }
    },

    getTimeDifference: function (dateTime, isMinute) {
      var endTime = new Date();
      var startTime = new Date(dateTime);
      if (isMinute)
        return Math.round((Math.abs(endTime.getTime() - startTime.getTime()) / 1000) / 60);
      else
        return Math.round((endTime - startTime) / 1000);
    },

    logForFeedbackCampaignTriggered: function (loggingUrl, feedbackCampaignCode, triggeredFrom, trackingId) {
      var npsFeedbackCampaignLogViewModel = {
        UrlTriggered: window.location.href,
        LogType: feedbackCampaignCode,
        TriggeredFrom: triggeredFrom,
        TrackingId: trackingId
      };
      $.ajax({
        type: "POST",
        url: loggingUrl,
        data: addRequestVerificationToken({ npsFeedbackCampaignLogViewModel: npsFeedbackCampaignLogViewModel }),
        dataType: "json",
        async: true
      });
    },

    setVariableInterval: function () {
      this.settings.timer = setInterval(function () {
        allowFeedbackCampaign();
      }, this.settings.isTriggeredManually ? 0 :  this.settings.time);
    },

    clearVariableInterval: function () {
      clearInterval(this.settings.timer);
    }
  }
}(jQuery));

function CurrentSessionEventDetails() {
  this.sessionStartedTime = new Date();
  this.lastEventLoggedTime = new Date();
  this.queryCount = this.filterCount = this.documentCount = this.paginationCount = 0;
}

var allowFeedbackCampaign = function () {
  if (window.npsUsageCriteria !== null) {
    if (window.npsUsageCriteria.settings.isTriggeredManually || window.npsUsageCriteria.settings.feedbackCampaignCode == window.feedbackCampaign.QueryAssistant || window.npsUsageCriteria.settings.feedbackCampaignCode == window.feedbackCampaign.ParallelPrecedents || (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria.isUserEligibleForUsageCriteria() && !isEmpty(window.npsFeedbackCampaignTriggeredUrl))) {
        if (typeof (window.npsFeedbackCampaign) !== "undefined" && window.npsFeedbackCampaign !== undefined && window.npsFeedbackCampaign !== null) {
          window.npsFeedbackCampaign.options.usageCriteriaTriggeredPoint = window.npsUsageCriteria.settings.isTriggeredManually ? window.npsUsageCriteria.usageCriteriaTriggeredPointType.searchWithoutFilter : window.npsUsageCriteria.settings.usageCriteriaTriggeredPoint;
          window.npsFeedbackCampaign.init();
      }
      if (!window.npsUsageCriteria.settings.isTriggeredManually || (window.npsUsageCriteria.settings.isTriggeredManually && window.npsUsageCriteria.settings.isNpsStored)) {
        window.npsUsageCriteria.logForFeedbackCampaignTriggered(npsFeedbackCampaignTriggeredUrl, window.npsFeedbackCampaign.options.feedbackCampaignCode, window.triggeredFrom, window.trackingId);
      }
      clearNpsUsageCriteria();
    }
  }
}

function clearNpsUsageCriteria() {
  window.npsUsageCriteria.clearVariableInterval();
  window.npsUsageCriteria = null;
}

function checkEligibleForUsageCriteria() {
  var isEligibleUnderUsageCriteria = false;
  $.ajax({
    type: "GET",
    url: isEligibleUnderUsageCriteriaUrl,
    data: addRequestVerificationToken({ feedbackCampaignCode: window.currentFeedbackCampaignCode, triggeredFrom: window.triggeredFrom }),
    cache: false,
    async: false,
    success: function (isEligible) {
      isEligibleUnderUsageCriteria = isEligible;
    }
  });
  return isEligibleUnderUsageCriteria;
}