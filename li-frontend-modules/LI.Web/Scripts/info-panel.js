var infoPanelUrl = "";
var indexUrl = "";
var infoPanelTopic = "";
var contentDisplayLimitLargeScreen = 5;
var contentDisplayLimitSmallScreen = 3;

function showSupportPanel() {
  if (isMobileView()) {
    $("#top-navigation,#info-panel-main,#user-details ").css({ 'display': 'none' });
  }  
  var supportPanel = $("#info-panel");
  if (supportPanel.is(':visible'))
  {
    supportPanel.hide();
    return;
  }
  setSidebarElement("#info-panel"); 
  supportPanel.show();
  displayInfoPanelLoader("infoPanelLoader");
  $("#info-panel-contact-details").hide();
  ajaxRequest("post", infoPanelUrl, JSON.stringify({ infoPanelTopic: infoPanelTopic }))
    .done(function (result) {
      $(".info-panel-main-content, .info-panel-topic-title, .info-panel-title-link, .info-panel-all-content-link, #info-panel-email").remove();
      var topicAllContent = $.trim($("#topic-all-content").html());
      var topicId;
      var topic = "";
      hideInfoPanelLoader("infoPanelLoader");
      if (result?.SubtopicList != null && result.SubtopicList.length > 0) {
        var topicTitle = $.trim($("#topic-Title").html()).replace(/{{TopicTitle}}/ig, result.TopicTitle);
        $(".info-panel-section").append(topicTitle);
        var subtopicContent = $.trim($("#subtopic-content").html());
        $.each(result.SubtopicList, function (index, obj) {
          topicId = obj.TopicId;
          if (((isDesktopView() || isTabletView) && index >= contentDisplayLimitLargeScreen) || (isMobileView() && index >= contentDisplayLimitSmallScreen)) {
            return;
          }
          var subtopicDetails = subtopicContent.replace(/{{Title}}/ig, obj.Title).replace(/{{Icon}}/ig, obj.Icon).replace(/{{TopicId}}/ig, obj.TopicId).replace(/{{Id}}/ig, obj.Id).replace(/{{indexUrl}}/ig, indexUrl);
          $(".subtopic-container").append(subtopicDetails);
        });
        if ((result.SubtopicList.length > contentDisplayLimitLargeScreen && (isDesktopView() || isTabletView)) || (result.SubtopicList.length > contentDisplayLimitSmallScreen && isMobileView())) {
          topic = topicAllContent.replace(/{{TopicId}}/ig, topicId).replace(/{{indexUrl}}/ig, indexUrl).replace(/{{subtopics}}/ig, "subtopics");
        }
      } 
      else if (result?.TopicList != null && result.TopicList.length > 0) {
        $(".info-panel-section").remove();
        var topicContent = $.trim($("#topic-content").html());
        $.each(result.TopicList,
          function (index, obj) {
            if (((isDesktopView() || isTabletView) && index >= contentDisplayLimitLargeScreen) || (isMobileView() && index >= contentDisplayLimitSmallScreen)) {
              return;
            }
            var topicDetails = topicContent.replace(/{{Title}}/ig, obj.Title).replace(/{{Icon}}/ig, obj.Icon).replace(/{{Id}}/ig, obj.Id).replace(/{{indexUrl}}/ig, indexUrl);
            $(".topic-container").append(topicDetails);
          });
        if ((result.TopicList.length > contentDisplayLimitLargeScreen && (isDesktopView() || isTabletView)) || (result.TopicList.length > contentDisplayLimitSmallScreen && isMobileView())) {
          topic = topicAllContent.replace(/{{TopicId}}/ig, "").replace(/{{indexUrl}}/ig, indexUrl).replace(/{{subtopics}}/ig, "").replace("//", " ");
        }
      }
      if(topic !== null && topic !== "") {
        $(".info-panel-all-content").append(topic);
      }
      displayInfoPanelLoader("infoPanelEmailLoader");
      if (result.HelpdeskEmail !== null && result.HelpdeskEmail !== "") {
        $("#info-panel-contact-details").hide();
        hideInfoPanelLoader("infoPanelEmailLoader");
        var helpdeskEmail = $.trim($("#info-panel-contact-email").html()).replace(/{{HelpdeskEmail}}/ig, result.HelpdeskEmail);
        $(".info-panel-email").append(helpdeskEmail);
      } else {
        hideInfoPanelLoader("infoPanelEmailLoader");
        $("#info-panel-contact-details").show();
      }
    })
    .fail(function (xhr) {
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      if (typeof (window.infoPanelIntroTour) !== "undefined" && window.infoPanelIntroTour.isRunning && window.infoPanelIntroTour.currentStep() === 1) {
        window.infoPanelIntroTour.nextStep();
      }
    });
}

function hideSupportPanel() {
  if (typeof (window.infoPanelIntroTour) !== "undefined" && window.infoPanelIntroTour.isRunning && window.infoPanelIntroTour.currentStep() === 2) {
    return;
  }
  var supportPanel = $("#info-panel");
  supportPanel.hide();
}

function displayInfoPanelLoader(loaderId) {
  var loader = $("#" + loaderId);
  if (loader) {
    loader.show();
  }
}

function hideInfoPanelLoader(loaderId) {
  var loader = $("#" + loaderId);
  if (loader) {
    loader.hide();
  }
}