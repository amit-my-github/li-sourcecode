var npsFeedbackCampaign = null;
var currentFeedbackCampaignCode = "";
var feedbackCampaign = { Nps: "NPS", QueryAssistant: "QUERY_ASSISTANT", ParallelPrecedents: "PARALLEL_PRECEDENTS" };
var defaultRatingOptions = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10"];

(function (factory) {
  'use strict';
  if (typeof define === 'function' && define.amd) {
    // AMD. Register as an anonymous module.
    define(['jquery'], factory);
  } else if (typeof exports === 'object' && typeof require === 'function') {
    // Browserify
    factory(require('jquery'));
  } else {
    // Browser globals
    factory(jQuery);
  }
}(function ($) {
  function NpsSurvey(data, options) {
    var that = this;
    var defaults = {
      classes: null,
      result: {},
      url: "",
      feedbackSteps: null,
      CurrentFeedbackStep: null,
      isNext: false,
      stepCount: 0,
      currentStep: 0,
      StepType: null,
      FormType: null,
      ContainerId: "nps-survey",
      npsSurveyForm: "nps_feedback_form",
      triggeredFrom: "",
      trackingId: "",
      surveyDetails: new SurveyDetails(),
      usageCriteriaTriggeredPoint: null,
      getUsageTypeUrl: "",
      getTelephoneNumberUrl: "",
      emailRegex: "",
      telephoneRegex: "",
      isNpsDisabled: false,
      feedbackCampaignCode: feedbackCampaign.Nps
    }
    that.el = $('.nps-popup-container');
    that.Container = null;
    that.FormContainer = null;
    that.options = $.extend({}, defaults, options);
    if (that.checkUndefined(data) || that.isEmpty(data)) {
      if (this.options.feedbackCampaignCode == feedbackCampaign.QueryAssistant) {
        data = queryAssitantSurveySteps;
      }
      else if (this.options.feedbackCampaignCode == feedbackCampaign.ParallelPrecedents) {
        data = parallelPrecedentsSurveySteps;
      }
      else {
        data = surveySteps;
      }
    }
    that.options.feedbacksteps = data;
    that.options.stepCount = data.length - 1;
  }

  $.NpsSurvey = NpsSurvey;

  $.NpsSurvey.prototype = {
    init: function () {
      var that = this;
      that.options.classes = that.classes();
      that.options.StepType = that.StepType();
      that.options.FormType = that.FormType();
      that.Container = $('<div id="nps-survey"></div>');
      var feedbackPreviewElement = $('<div id="nps-feedback"></div>');
      var previewElement = $('<div class="li-feedback bottomRight li-widget-discard"><div>');
      that.FormContainer = $('<form action="#" id="nps_feedback_form"></form>');
      that.Container.appendTo(this.el);
      previewElement.append(that.FormContainer);
      feedbackPreviewElement.append(previewElement);
      that.Container.append(feedbackPreviewElement);
      that.getCurrentFeedbackStep();
      that.generateSurveyElement();
      that.el.show();
      that.FormContainer.on('click', 'input[type="radio"][data-feedback-type="nps"]', function (e) {
        e.preventDefault();
        that.options.surveyDetails.score = e.target.value;
        that.next();
      });

      that.FormContainer.on("click", 'input[type="radio"][data-feedback-type = "QUERY_ASSISTANT"]', function (e) {
        e.preventDefault();
        queryAssistantOptions.forEach(function (option) {
          if (option.Key === e.target.id) {
            that.options.surveyDetails.drivers.NpsFeedbackCampaignDriverData.push({ Code: e.target.id });
          }
        });
        that.next();
      })

      that.FormContainer.on('click', '#suggestionNext', function (e) {
        e.preventDefault();
        $("#suggestion").val(removeUnsafeCharacter($("#suggestion").val()));
        that.options.surveyDetails.comment = $('textarea[name=' + that.options.CurrentFeedbackStep.name + ']').val();
        that.next();
      });

      that.FormContainer.on('click', '#driverNext', function (e) {
        e.preventDefault();
        that.next();
      });

      that.FormContainer.on('click', "#nps-no-button, #nps-yes-button", function (e) {
        e.preventDefault();
        that.options.surveyDetails.allowContactToUser = e.target.id === 'nps-yes-button' ? true : false;
        if (that.options.surveyDetails.allowContactToUser) {
          var email = $('#email').val();
          if (email !== "") {
            if (!validateEmail(email, that.options.emailRegex)) {
              $('#email').addClass("li-input-validate");
              return false;
            } else {
              $('#email').removeClass("li-input-validate");
              that.options.emailAddress = $('#email').val();
            }
          } else {
            that.options.emailAddress = $('#email').val();
          }
          var telephone = $('#telephone').val();
          if (telephone !== "") {
            if (!validateTelephone(telephone, that.options.telephoneRegex)) {
              $('#telephone').addClass("li-input-validate");
              return false;
            } else {
              $('#telephone').removeClass("li-input-validate");
              that.options.telephoneNumber = $('#telephone').val();
            }
          } else {
            that.options.telephoneNumber = $('#telephone').val();
          }
        }
        that.options.surveyDetails.remarks = $("#user-remarks").val();
        that.next();
      });

      that.FormContainer.on('click', ".li-feedback-close, #completeCampaign", function (e) {
        e.preventDefault();
        that.completed();
      });

      that.FormContainer.on("change", 'input[type="checkbox"][data-stepType = "drivers"]', function (e) {
        var currentElement = $(this),
          $ul = currentElement.parents().find('> ul.li-driver-subLevel');
        var code = currentElement.context.id;
        if (currentElement.is(':checked')) {
          if (code !== "" && code.indexOf("OTHERS") >= 0) {
            var othersId = "#" + code + "_subLevel";
            $(othersId).css({ display: "block" });
          }
          that.options.surveyDetails.drivers.NpsFeedbackCampaignDriverData.push({ Code: code, Remarks: "" });
          $ul.show();
        } else {
          that.options.surveyDetails.drivers.NpsFeedbackCampaignDriverData.forEach(function (option, i) {
            if (option.Code === code) {
              that.options.surveyDetails.drivers.NpsFeedbackCampaignDriverData.splice(i, 1);
            }
          });
          var subLevelElement = currentElement.parent().siblings("ul.li-driver-subLevel");
          var childElements = subLevelElement.children('li').find("[type=checkbox]");
          if (childElements.is(':checked')) {
            childElements.prop("checked", false);
            childElements.each(function (index) {
              var id = $(this).attr('id');
              if (id !== "" && id.indexOf("OTHERS") >= 0) {
                var hideId = "#" + id + "_subLevel";
                $(hideId).css({ display: "none" });
                $(hideId).val("");
              }
              that.options.surveyDetails.drivers.NpsFeedbackCampaignDriverData.forEach(function (option, i) {
                if (option.Code === id) {
                  that.options.surveyDetails.drivers.NpsFeedbackCampaignDriverData.splice(i, 1);
                }
              });
            });
          }
          subLevelElement.hide();
          currentElement.hide();
          if (code !== "" && code.indexOf("OTHERS") >= 0) {
            var hideId = "#" + code + "_subLevel";
            $(hideId).css({ display: "none" });
            $(hideId).val("");
          }
        }
      });

      that.FormContainer.on("focusout", 'textarea[data-stepType = "driversTextArea"]', function (e) {
        var textareaElement = $(this).context.id;
        that.options.surveyDetails.drivers.NpsFeedbackCampaignDriverData.forEach(function (option) {
          var id = option.Code + "_subLevel";
          if (textareaElement === id) {
            option.Remarks = $("textarea[id=" + id + "]").val();
          }
        });
      });

      that.FormContainer.on('click', ".li-nps-disabled", function (e) {
        e.preventDefault();
        that.options.isNpsDisabled = true;
        that.completed();
      });
    },

    removeURLParameter: function (url, parameter) {
      var urlParts = url.split('?');
      if (urlParts.length >= 2) {
        var queryKey = encodeURIComponent(parameter) + "=";
        var keyValues = urlParts[1].split(/&/g);
        for (var i = keyValues.length - 1; i >= 0; i--) {
          if (keyValues[i].lastIndexOf(queryKey, 0) !== -1) {
            keyValues.splice(i, 1);
          }
        }
        return urlParts[0] + (keyValues.length > 0 ? "?" + keyValues.join("&") : "");
      }
      return url;
    },

    export: function () {
      var url = this.options.surveyDetails.url;
      if (this.options.isTriggeredManually) {
        url = this.removeURLParameter(url, "nps");
        url = this.removeURLParameter(url, "usagetype");
        url = this.removeURLParameter(url, "storenps");
      }

      var npsFeedbackViewModel = {
        url: url,
        comment: this.options.surveyDetails.comment,
        allowContactToUser: this.options.surveyDetails.allowContactToUser,
        score: this.options.surveyDetails.score,
        contact: this.options.surveyDetails.contact,
        triggeredFrom: this.options.triggeredFrom,
        trackingId: this.options.trackingId,
        usageCriteriaTriggeredPoint: this.options.usageCriteriaTriggeredPoint,
        isTriggeredManually: this.options.isTriggeredManually,
        usageType: this.options.usageType,
        surveyDrivers: this.options.surveyDetails.drivers.NpsFeedbackCampaignDriverData,
        telephone: this.options.telephoneNumber,
        emailAddress: this.options.emailAddress,
        remarks: this.options.surveyDetails.remarks,
        isNpsDisabled: this.options.isNpsDisabled,
        isNpsStored: this.options.isNpsStored,
        feedbackCampaignCode: this.options.feedbackCampaignCode
      };
      $.ajax({
        type: "POST",
        cache: false,
        url: this.options.url,
        data: addRequestVerificationToken({ npsFeedbackViewModel: npsFeedbackViewModel }),
        dataType: "json",
        async: true
      });
    },

    classes: function () {
      return {
        widgetHeader: "li-widget-header",
        widgetLabel: "li-widget-text",
        widgetToggle: "li-widget-toggle",
        closebtn: "li-btn-cross li-feedback-close",
        togglebtn: "li-btn-arrow li-feedback-toggle",
        widgetContainer: "li-widget-container",
        buttonClass: "li-feedback-next",
        widgetFooter: "li-widget-footer",
        widgetContent: "li-widget-content",
        thanksHolder: "li-thanks-holder",
        thanksStep: "li-step-thanks",
        blockStep: "li-step-block",
        npsNumeric: "li-nps-numeric",
        textarea: "li-feedback-required",
        npsLabel: "li-nps-label",
        npsBlock: "li-desc-block",
        step: "li-step",
        widgetButton: "li-btn-widget",
        npsBlockNumeric: "li-area-block li-nps-numeric",
        fadeIn: "li-fade-in",
        blockArea: "li-area-block",
        radioList: "li-radio-list",
        radio: "li-radio",
        npsInput: "li-nps-input",
        checkBox: "li-checkbox li-consent-block",
        consentSwitch: "li-consent-switch",
        driverNode: "li-driver-node",
        driverLevel: "li-driver-level",
        driverSubLevel: "li-driver-subLevel",
        driverInnerCheckbox: "li-checkbox li-driver-inner-checkbox",
        driverTextArea: "li-driver-text-area",
        contactNode: "li-contact-node",
        contactUserInput: "li-contact-input",
        yesButton: "li-btn-widget li-yes-button",
        noButton: "li-btn-widget li-no-button",
        npsDisabled: "li-nps-disabled",
        npsDisabledButton: "li-nps-disabled-button",
        queryAssistantNode: "li-query-assistant-node",
        queryAssistantRadioNode: "li-query-assistant-radio-node",
        remarkTextArea: "li-contact-remark"
      };
    },

    StepType: function () {
      return {
        NPS: "nps", //Net Promoter Score®
        TEXTAREA: "text-field-large", //Free text (large) Like Suggestion or improment, personal detail and etc.
        TEXT: "text-field-small", //Free text (small)
        CHECKBOX: "single-multiple-oneline", //Multiple answer
        CONTACT: "contact", //Multiple choice
        SUCCESS: "success", // show success dialog
        DRIVERS: "drivers", // Show nps survey drivers,
        QUERYASSISTANT: "query-assistant", // Query assistant
      };
    },
    FormType: function () {
      return {
        NPS: "nps",
        CONTACTINFO: "contactInfo",
        SUGGESTION: "suggestion",
        SUCCESS: "success",
        DRIVERS: "drivers",
        QUERYASSISTANT: "queryAssistant"
      };
    },

    isEmpty: function (value) {
      return value == null || value == "" || value == "null";
    },

    checkNull: function (value) {
      return value == null || value == "null";
    },

    checkUndefined: function (value) {
      return typeof (value) == "undefined";
    },

    checkCurrentStep: function () {
      return !this.checkNull(this.options.feedbacksteps) && this.options.currentStep <= this.options.stepCount;
    },

    getCurrentFeedback: function () {
      if (!this.checkNull(this.options.feedbacksteps) && this.options.currentStep <= this.options.stepCount) {
        return this.options.feedbacksteps[this.options.currentStep];
      }
    },

    getCurrentFeedbackStep: function () {
      if (!this.checkNull(this.options.feedbacksteps) && this.options.currentStep <= this.options.stepCount) {
        this.options.CurrentFeedbackStep = this.getCurrentFeedback();
      }
    },

    getWidgetContainerNode: function () {
      return this.createDivNode(this.options.classes.widgetContainer);
    },

    getWidgetContentNode: function () {
      return this.createDivNode(this.options.classes.widgetContent);
    },

    createEmptyDivNode: function () {
      return '<div></div>';
    },

    createStepDivNode: function (className) {
      return '<div class="' + this.options.classes.step + ' ' + className + '"></div>';
    },

    createDivNode: function (className) {
      return '<div class="' + className + '"></div>';
    },

    createLabelNode: function (text) {
      return '<label class="' + this.options.classes.widgetLabel + '">' + text + '</label>';
    },

    createButton: function (text, id) {
      var that = this;
      var button = "<button class='" + that.options.classes.widgetButton + " " + that.options.classes.buttonClass + "' id='" + id + "'>" + text + "</button>";
      return button;
    },

    createHyperlink: function () {
      return "<a href='javascript:void(0)' class='" + this.options.classes.closebtn + "'></a>";
    },

    createTextArea: function (name, id, length) {
      return "<textarea autofocus class='" + this.options.classes.textarea + "' id='" + id + "' maxlength='" + length + "' name=" + name + " cols='30' rows='10'></textarea>";
    },

    createNpsRadioButton: function (value, id) {
      return "<label><input name='nps" + value + "' value='" + value + "' type='radio' data-feedback-type ='" + id + "' step-type='" + id + "' id='" + id + "-" + value + "' class='" + this.options.classes.buttonClass + "'>" + this.createSpan(this.options.classes.npsLabel, value) + "</label>";
    },

    createHeader: function (label) {
      var that = this;
      var headerDiv = $(that.createDivNode(this.options.classes.widgetHeader)).append(that.createLabelNode(label));
      var toggle = $(that.createDivNode(that.options.classes.widgetToggle));
      headerDiv.append(toggle.append(that.createHyperlink()));
      return headerDiv;
    },

    createSpan: function (className, text) {
      if (className !== undefined && className !== null && className !== "") {
        return "<span class=" + className + ">" + text + "</span>";
      }
      else {
        return "<span>" + text + "</span>";
      }
    },

    createUnorderedListNode: function (className) {
      return '<ul class="' + className + '"></ul>';
    },

    createListItemNode: function () {
      return '<li></li>';
    },

    createRadioButtonWithLabel: function (value, id, feedbackCampaignCode) {
      return "<label class='" + this.options.classes.radio + "'><input name = 'radio-" + feedbackCampaignCode + "' value='" + value + "' type='radio' data-feedback-type='" + feedbackCampaignCode + "' id='" + id + "' class='" + this.options.classes.buttonClass + "'>" + this.createSpan(this.options.classes.npsInput, "") + " " + this.createSpan(this.options.classes.npsLabel, value) + "</label>";
    },

    generateFooterButton: function () {
      var that = this;
      var widgetFooter = $(that.createDivNode(that.options.classes.widgetFooter));
      widgetFooter.append(that.createButton(that.options.CurrentFeedbackStep.buttonText, that.options.CurrentFeedbackStep.buttonId));
      return widgetFooter;
    },

    npsNode: function () {
      var that = this;
      var parentDiv = $(that.createEmptyDivNode());
      var npsDiv = $(that.createDivNode(that.options.classes.npsBlockNumeric));
      npsDiv.attr("role", "radiogroup");
      that.options.CurrentFeedbackStep.options.forEach(function (option) {
        npsDiv.append(that.createNpsRadioButton(option, that.options.CurrentFeedbackStep.id));
      });
      parentDiv.append(npsDiv);
      var npsBlockDiv = $(that.createDivNode(that.options.classes.npsBlock));
      npsBlockDiv.append(that.createSpan(undefined, that.options.CurrentFeedbackStep.lowerScoreText));
      npsBlockDiv.append(that.createSpan(undefined, that.options.CurrentFeedbackStep.highestScoreText));
      parentDiv.append(npsBlockDiv);
      if (that.options.feedbackCampaignCode === feedbackCampaign.Nps) {
        var disabledButtonDiv = $(that.createDivNode(that.options.classes.npsDisabledButton));
        disabledButtonDiv.append(that.createSpan(that.options.classes.npsDisabled, that.options.CurrentFeedbackStep.disabledNpsText));
        parentDiv.append(disabledButtonDiv);
      }
      return parentDiv;
    },

    contactNode: function () {
      var that = this;
      var parentDiv = $(that.createDivNode(that.options.classes.contactNode));
      var telephone = "telephone";
      var telephoneDiv = $(that.createEmptyDivNode());
      var telephoneValue = "";
      if (that.options.telephoneNumber != null && that.options.telephoneNumber != "") {
        telephoneValue = that.options.telephoneNumber;
      }
      var telephoneLabel = "<label>" + window.telephoneNumber + "</label>" + "<input maxlength = '30' name='" + telephone + "' value='" + telephoneValue + "' type='textbox' id='" + telephone + "' class='" + that.options.classes.contactUserInput + "'>";
      telephoneDiv.append(telephoneLabel);
      var emailAddress = "email";
      var emailDiv = $(that.createEmptyDivNode());
      var emailValue = "";
      if (that.options.emailAddress != null && that.options.emailAddress != "") {
        emailValue = that.options.emailAddress;
      }
      var emailLabel = "<label>" + window.emailAddress + "</label>" + "<input maxlength = '100' name='" + emailAddress + "' value='" + emailValue + "' type='textbox' id='" + emailAddress + "' class='" + that.options.classes.contactUserInput + "'>";
      emailDiv.append(emailLabel);
      var remarks = window.remarks;
      var remarksDiv = $(that.createEmptyDivNode());
      var remarksLabel = "<label>" + remarks + "</label>" + "<textarea maxlength = '500' id='user-remarks' class='" + that.options.classes.remarkTextArea + "' name= user-remarks" + " cols='30' rows='10'></textarea>";
      remarksDiv.append(remarksLabel);
      var yesButton = "<button class='" + that.options.classes.yesButton + " " + that.options.classes.buttonClass + "' id='nps-yes-button'>" + window.npsYes + "</button>";
      var noButton = "<button class='" + that.options.classes.noButton + " " + that.options.classes.buttonClass + "' id='nps-no-button'>" + window.npsNo + "</button>";
      parentDiv.append(telephoneDiv).append(emailDiv).append(remarksDiv).append(yesButton).append(noButton);
      return parentDiv;
    },

    queryAssistantRadioNode: function () {
      var that = this;
      var radioDiv = $(that.createDivNode(that.options.classes.queryAssistantNode));
      var radioInitialLevel = $(that.createUnorderedListNode(that.options.classes.queryAssistantRadioNode));
      that.options.CurrentFeedbackStep.options.forEach(function (option) {
        var radioLiNode = $(that.createListItemNode());
        var radioButtonLabelNode = $(that.createRadioButtonWithLabel(option.Value, option.Key, feedbackCampaign.QueryAssistant))
        radioLiNode.append(radioButtonLabelNode);
        radioInitialLevel.append(radioLiNode);
      });
      radioDiv.append(radioInitialLevel);
      return radioDiv;
    },

    textAreaNode: function () {
      var that = this;
      var parentDiv = $(that.createEmptyDivNode());
      var areaDiv = $(that.createDivNode(that.options.classes.blockArea));
      areaDiv.append(that.createTextArea(that.options.CurrentFeedbackStep.name, that.options.CurrentFeedbackStep.id, 3000));
      parentDiv.append(areaDiv);
      return parentDiv;
    },

    getRightSvg: function () {
      return '<svg class="li-icon-checked" viewBox="0 0 32 32"> <path d="M18.272 0h-4.544c-10.304 0-13.728 3.424-13.728 13.728v4.576c0 10.272 3.424 13.696 13.728 13.696h4.576c10.304 0 13.728-3.424 13.728-13.728v-4.544c-0.032-10.304-3.456-13.728-13.76-13.728zM30.848 18.112c0 9.536-3.2 12.736-12.736 12.736h-4.224c-9.536 0-12.736-3.2-12.736-12.736v-4.224c0-9.536 3.2-12.736 12.736-12.736h4.256c9.536 0 12.736 3.2 12.736 12.736v4.224zM23.424 10.848c-0.16 0-0.288 0.064-0.384 0.16l-8.768 8.768-5.312-5.312c-0.096-0.096-0.224-0.16-0.384-0.16-0.32 0-0.576 0.256-0.576 0.576 0 0.16 0.064 0.288 0.16 0.416l5.696 5.696c0.096 0.096 0.256 0.16 0.416 0.16s0.32-0.064 0.416-0.16l9.152-9.152c0.096-0.096 0.16-0.256 0.16-0.416 0-0.32-0.256-0.576-0.576-0.576z"></path></svg>';
    },

    successNode: function () {
      var that = this;
      var thanksHolder = $(that.createDivNode(that.options.classes.thanksHolder));
      thanksHolder.append(that.getRightSvg());
      var widgetContentNode = $(that.getWidgetContentNode());
      widgetContentNode.text(that.options.CurrentFeedbackStep.text);
      thanksHolder.append(widgetContentNode);
      thanksHolder.append(that.generateFooterButton());
      return thanksHolder;
    },

    getSurveyWishNode: function (stepType) {
      var stepNode;
      var that = this;
      switch (stepType) {
        case that.options.StepType.NPS:
          stepNode = that.npsNode();
          break;
        case that.options.StepType.DRIVERS:
          stepNode = that.driverNode();
          break;
        case that.options.StepType.QUERYASSISTANT:
          stepNode = that.queryAssistantRadioNode();
          break;
        case that.options.StepType.TEXT:
          break;
        case that.options.StepType.TEXTAREA:
          stepNode = that.textAreaNode();
          break;
        case that.options.StepType.CONTACT:
          stepNode = that.contactNode();
          break;
        case that.options.StepType.SUCCESS:
          stepNode = that.successNode();
          break;

      }
      return stepNode;
    },

    generateStep: function () {
      var that = this;
      var widgetContainer;
      var feedbackStepElement;
      if (that.options.CurrentFeedbackStep.type === that.options.FormType.SUCCESS) {
        feedbackStepElement = $(that.createStepDivNode(this.options.classes.thanksStep));
        feedbackStepElement.addClass(that.options.classes.fadeIn);
        widgetContainer = that.getSurveyWishNode(that.options.CurrentFeedbackStep.type);
        if (widgetContainer == undefined || widgetContainer == null || widgetContainer == "") {
          return;
        }
      }
      else {
        feedbackStepElement = $(that.createStepDivNode(this.options.classes.blockStep));
        feedbackStepElement.addClass(that.options.classes.fadeIn);
        widgetContainer = that.generateWidgetContainer(that.options.CurrentFeedbackStep.type);
        if (widgetContainer == undefined || widgetContainer == null || widgetContainer == "") {
          return;
        }
        feedbackStepElement.append(that.createHeader(that.options.CurrentFeedbackStep.text));
      }
      feedbackStepElement.append(widgetContainer);
      return feedbackStepElement;
    },

    generateWidgetContent: function (stepType) {
      var that = this;
      var widgetContentNode = $(that.getWidgetContentNode());
      var stepNode = that.getSurveyWishNode(stepType);
      if (stepNode == undefined || stepNode == null || stepNode == "") {
        return;
      }
      widgetContentNode.append(stepNode);
      return widgetContentNode;
    },

    generateWidgetContainer: function (stepType) {
      var that = this;
      var widgetContainerNode = $(that.getWidgetContainerNode());
      var widgetContentNode = that.generateWidgetContent(stepType);
      if (widgetContentNode === undefined || widgetContentNode === null || widgetContentNode === "") { return; }
      widgetContainerNode.append(widgetContentNode);
      if (that.options.FormType.NPS !== that.options.CurrentFeedbackStep.id && that.options.FormType.ALLOWCONTACT !== that.options.CurrentFeedbackStep.id && !that.isEmpty(that.options.CurrentFeedbackStep) && !that.checkUndefined(that.options.CurrentFeedbackStep.buttonText) && !that.isEmpty(that.options.CurrentFeedbackStep.buttonText) && !that.checkUndefined(that.options.CurrentFeedbackStep.buttonId) && !that.isEmpty(that.options.CurrentFeedbackStep.buttonId)) {
        widgetContainerNode.append(that.generateFooterButton());
      }
      return widgetContainerNode;
    },

    next: function () {
      var that = this;
      that.options.currentStep++;
      if (that.options.currentStep <= that.options.stepCount) {
        that.FormContainer.children("div:first").remove();
        if (that.options.CurrentFeedbackStep.type === that.options.StepType.NPS) {
          if (that.options.feedbackCampaignCode === feedbackCampaign.Nps) {
            if (that.options.usageType !== null && that.options.usageType !== "") {
              setDrivers(that.options.usageType, that.options);
            } else {
              that.getUsageType(that);
            }
            var score = that.options.surveyDetails.score;
            if (score == 9 || score == 10) {
              that.options.feedbacksteps[1].text = window.npsFeedbackCampaignPromoterText;
            }
            else if (score == 7 || score == 8) {
              that.options.feedbacksteps[1].text = window.npsFeedbackCampaignPassiveText;
            } else {
              that.options.feedbacksteps[1].text = window.npsFeedbackCampaignDetractorText;
            }
          }
        }
        if (that.options.CurrentFeedbackStep.type === that.options.StepType.TEXTAREA && !that.options.showQueryAssistantFeedback) {
          that.getTelephoneNumber(that);
        }
        that.getCurrentFeedbackStep();
        that.generateSurveyElement();
      }
      else {
        that.completed();
      }
    },

    completed: function () {
      var that = this;
      that.Container.remove();
      that.Container = null;
      that.FormContainer = null;
      that.export();
      if (that.options.currentStep <= that.options.stepCount) {
        that.el.hide();
      } else {
        that.el.remove();
      }
    },

    generateSurveyElement: function () {
      var that = this;
      that.FormContainer.append(that.generateStep());
      that.isShowContainer(true);
    },

    isShowContainer: function (isShow) {
      if (isShow) {
        this.Container.show();
      }
      else {
        this.Container.hide();
      }
    },

    driverNode: function () {
      var that = this;
      var mainDiv = $(that.createDivNode(that.options.classes.driverNode));
      var driverInitialLevel = $(that.createUnorderedListNode(that.options.classes.driverLevel));
      that.options.CurrentFeedbackStep.drivers.LEVEL1.forEach(function (option) {
        var mainLiNode = $(that.createListItemNode());
        var checkBox = "<label class='" + that.options.classes.checkBox + "'><input name='" + option.Value + "' value='" + option.Value + "' type='checkbox' data-stepType = 'drivers' id='" + option.Key + "'>" + that.createSpan(that.options.classes.npsInput, "") + " " + that.createSpan(that.options.classes.npsLabel, option.Value) + "</label>";
        mainLiNode.append(checkBox);
        var subLevelNode = $(that.createUnorderedListNode(that.options.classes.driverSubLevel));
        option.LEVEL2.forEach(function (subLevel) {
          var innerLiNode = $(that.createListItemNode());
          var innerCheckbox = "<label class='" + that.options.classes.driverInnerCheckbox + "'><input name='" + subLevel.Value + "' value='" + subLevel.Value + "' type='checkbox' data-stepType = 'drivers' id='" + subLevel.Key + "'>" + that.createSpan(that.options.classes.npsInput, "") + " " + that.createSpan(that.options.classes.npsLabel, subLevel.Value) + "</label>";
          innerLiNode.append(innerCheckbox);
          if (subLevel.Key.indexOf("OTHERS") >= 0) {
            var id = subLevel.Key + "_subLevel";
            var textArea = "<textarea maxlength = '2000' data-stepType ='driversTextArea' class='" + that.options.classes.driverTextArea + "' id='" + id + "' name= driver-others" + " cols='30' rows='10'></textarea>";
            innerLiNode.append(textArea);
          }
          subLevelNode.append(innerLiNode);
          $(mainLiNode).append(subLevelNode);
        });
        driverInitialLevel.append(mainLiNode);
        $(mainDiv).append(driverInitialLevel);
      });
      return mainDiv;
    },

    getTelephoneNumber: function (data) {
      $.ajax({
        type: "POST",
        url: data.options.getTelephoneNumberUrl,
        cache: false,
        dataType: "json",
        async: false,
        success: function (result) {
          if (result != null && result != "") {
            data.options.telephoneNumber = result;
          }
        },
        error: function (xhr, errorThrown) {
          window.showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    },
    getUsageType: function (data) {
      $.ajax({
        type: "GET",
        url: data.options.getUsageTypeUrl,
        cache: false,
        dataType: "json",
        async: false,
        success: function (result) {
          if (result != null && result != "") {
            setDrivers(result, data.options);
          }
        },
        error: function (xhr, errorThrown) {
          window.showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }

  }
}));


function AddRatingStep(titleText, ratingOptions, required) {
  this.text = titleText;
  this.id = "nps";
  this.name = "nps";
  this.required = required;
  this.type = "nps";
  this.options = (ratingOptions != null && typeof ratingOptions === "object" && ratingOptions.length > 0) ? ratingOptions : defaultRatingOptions;
  this.lowerScoreText = window.npsFeedbackCampaignUnlikeText;
  this.highestScoreText = window.npsFeedbackCampaignLikeText;
  this.disabledNpsText = window.feedbackCampaignDisableNpsText
}

function AddFinalSurveyStep() {
  this.text = window.npsFeedbackCampaignSuccess;
  this.id = "success";
  this.type = "success";
  this.name = "success";
  this.required = true;
  this.buttonId = "completeCampaign";
  this.buttonText = window.npsFeedbackCampaignSuccessButtonText;
}

function AddCustomStep(titleText, id, name, required, type, options, buttonId, buttonText) {
  this.text = titleText;
  this.id = id;
  this.name = name;
  this.required = required;
  this.type = type;
  this.drivers = [];
  this.options = options;
  this.buttonId = buttonId;
  this.buttonText = buttonText;
}

function AddOpenFeedbackStep(titleText, required) {
  this.text = titleText;
  this.id = "suggestion";
  this.name = "suggestion";
  this.required = required;
  this.type = "text-field-large";
  this.buttonId = "suggestionNext";
  this.buttonText = npsFeedbackCampaignSuggestionButtonText;
}

function AddContactUsStep(required) {
  this.text = window.npsFeedbackCampaignContactInfo;
  this.id = "contactInfo";
  this.name = "contactInfo";
  this.required = required;
  this.type = "contact";
}

function setDrivers(usageType, data) {
  if (usageType === "FIRST") {
    data.feedbacksteps[1].drivers = FirstUsageTypeDrivers;
  } else {
    if (data.surveyDetails.score == 9 || data.surveyDetails.score == 10) {
      data.feedbacksteps[1].drivers = PromoterDrivers;
    } else {
      data.feedbacksteps[1].drivers = DetractorDrivers;
    }
  }
}

function SurveyDetails() {
  this.url = window.location.href;
  this.comment = this.score = this.contact = null;
  this.allowContactToUser = false;
  this.drivers = { NpsFeedbackCampaignDriverData: [] };
  this.remarks = "";
}

var FirstUsageTypeDrivers =
{
  LEVEL1: [{
    Key: window.activation,
    Value: window.npsFeedbackActivation,
    LEVEL2: [
      {
        Key: window.activationRegisterLogin,
        Value: window.npsFeedbackActivationRegisterLogin
      },
      {
        Key: window.activationConfiguration,
        Value: window.npsFeedbackActivationConfiguration
      },
      {
        Key: window.activationOthers,
        Value: window.npsFeedbackActivationOthers
      }]
  },
  {
    Key: window.help,
    Value: window.npsFeedbackHelp,
    LEVEL2: [
      {
        Key: window.helpOnline,
        Value: window.npsFeedbackHelpOnline
      },
      {
        Key: window.helpQuality,
        Value: window.npsFeedbackHelpQuality
      },
      {
        Key: window.helpOthers,
        Value: window.npsFeedbackHelpOthers
      }]
  },
  {
    Key: window.productExperience,
    Value: window.npsFeedbackProductExperience,
    LEVEL2: [
      {
        Key: window.productExperienceEase,
        Value: window.npsFeedbackProductExperienceEase
      },
      {
        Key: window.productExperienceDesign,
        Value: window.npsFeedbackProductExperienceDesign
      },
      {
        Key: window.productExperienceSearch,
        Value: window.npsFeedbackProductExperienceSearch
      },
      {
        Key: window.productExperienceRelevance,
        Value: window.npsFeedbackProductExperienceRelevance
      },
      {
        Key: window.productExperienceSpeed,
        Value: window.npsFeedbackProductExperienceSpeed
      },
      {
        Key: window.productExperienceReliability,
        Value: window.npsFeedbackProductExperienceReliability
      },
      {
        Key: window.productExperienceResponsive,
        Value: window.npsFeedbackProductExperienceResponsive
      },
      {
        Key: window.productExperienceContentQuality,
        Value: window.npsFeedbackProductExperienceContentQuality
      },
      {
        Key: window.productExperienceConfiguration,
        Value: window.npsFeedbackProductExperienceConfiguration
      }, {
        Key: window.productExperienceDossierUsage,
        Value: window.npsFeedbackProductExperienceDossierUsage
      },
      {
        Key: window.productExperienceAlertUsage,
        Value: window.npsFeedbackProductExperienceAlertUsage
      },
      {
        Key: window.productExperienceSourceUsage,
        Value: window.npsFeedbackProductExperienceSourceUsage
      },
      {
        Key: window.productExperienceSearchUsage,
        Value: window.npsFeedbackProductExperienceAdvancedSearchUsage
      },
      {
        Key: window.productExperienceOthers,
        Value: window.npsFeedbackProductExperienceOthers
      }
    ]
  }]
};

var PromoterDrivers = {
  LEVEL1: [{
    Key: window.promoterOverallExperience,
    Value: window.npsFeedbackOverallExperience,
    LEVEL2: [
      {
        Key: window.promoterOverallExperienceBusiness,
        Value: window.npsFeedbackPromoterOverallExperienceBusiness
      },
      {
        Key: window.promoterOverallExperienceEfficiency,
        Value: window.npsFeedbackPromoterOverallExperienceEfficiency
      },
      {
        Key: window.promoterOverallExperienceUsage,
        Value: window.npsFeedbackPromoterOverallExperienceUsage
      },
      {
        Key: window.promoterOverallExperienceAlternatives,
        Value: window.npsFeedbackPromoterOverallExperienceAlternatives
      }]
  },
  {
    Key: window.promoterContent,
    Value: window.npsFeedbackContent,
    LEVEL2: [
      {
        Key: window.promoterContentReliability,
        Value: window.npsFeedbackPromoterContentReliability
      },
      {
        Key: window.promoterContentUpdated,
        Value: window.npsFeedbackPromoterContentUpdated
      },
      {
        Key: window.promoterContentComplete,
        Value: window.npsFeedbackPromoterContentComplete
      },
      {
        Key: window.promoterContentRelevant,
        Value: window.npsFeedbackPromoterContentRelevant
      }
    ]
  },
  {
    Key: window.promoterProduct,
    Value: window.npsFeedbackProduct,
    LEVEL2: [
      {
        Key: window.promoterProductExpressive,
        Value: window.npsFeedbackPromoterProductExpressive
      },
      {
        Key: window.promoterProductNavigate,
        Value: window.npsFeedbackPromoterProductNavigation
      },
      {
        Key: window.promoterProductFilters,
        Value: window.npsFeedbackPromoterProductFilters
      },
      {
        Key: window.promoterProductDossiers,
        Value: window.npsFeedbackPromoterProductDossiers
      },
      {
        Key: window.promoterProductAlerts,
        Value: window.npsFeedbackPromoterProductAlerts
      },
      {
        Key: window.promoterProductSources,
        Value: window.npsFeedbackPromoterProductSources
      },
      {
        Key: window.promoterProductResponse,
        Value: window.npsFeedbackPromoterProductResponse
      },
      {
        Key: window.promoterProductStability,
        Value: window.npsFeedbackPromoterProductStability
      },
      {
        Key: window.promoterProductInnovative,
        Value: window.npsFeedbackPromoterProductInnovative
      }
    ]
  },
  {
    Key: window.promoterSupport,
    Value: window.npsFeedbackSupport,
    LEVEL2: [
      {
        Key: window.promoterSupportAccessible,
        Value: window.npsFeedbackPromoterSupportAccessible
      },
      {
        Key: window.promoterSupportService,
        Value: window.npsFeedbackPromoterSupportService
      },
      {
        Key: window.promoterSupportSolutions,
        Value: window.nsFeedbackPromoterSupportSolutions
      },
      {
        Key: window.promoterSupportGuidance,
        Value: window.npsFeedbackPromoterSupportGuidance
      }
    ]
  }]
};

var DetractorDrivers = {
  LEVEL1: [{
    Key: window.detractorOverallExperience,
    Value: window.npsFeedbackOverallExperience,
    LEVEL2: [
      {
        Key: window.detractorOverallExperienceBusiness,
        Value: window.npsFeedbackDetractorOverallExperienceBusiness
      },
      {
        Key: window.detractorOverallExperienceEfficiency,
        Value: window.npsFeedbackDetractorOverallExperienceEfficiency
      },
      {
        Key: window.detractorOverallExperienceUsage,
        Value: window.npsFeedbackDetractorOverallExperienceUsage
      },
      {
        Key: window.detractorOverallExperienceAlternatives,
        Value: window.npsFeedbackDetractorOverallExperienceAlternatives
      }]
  },
  {
    Key: window.detractorContent,
    Value: window.npsFeedbackContent,
    LEVEL2: [
      {
        Key: window.detractorContentReliability,
        Value: window.npsFeedbackDetractorContentReliability
      },
      {
        Key: window.detractorContentUpdated,
        Value: window.npsFeedbackDetractorContentUpdated
      },
      {
        Key: window.detractorContentComplete,
        Value: window.npsFeedbackDetractorContentComplete
      },
      {
        Key: window.detractorContentRelevant,
        Value: window.npsFeedbackDetractorContentRelevant
      }
    ]
  },
  {
    Key: window.detractorProduct,
    Value: window.npsFeedbackProduct,
    LEVEL2: [
      {
        Key: window.detractorProductExpressive,
        Value: window.npsFeedbackDetractorProductExpressive
      },
      {
        Key: window.detractorProductNavigate,
        Value: window.npsFeedbackDetractorProductNavigation
      },
      {
        Key: window.detractorProductFilters,
        Value: window.npsFeedbackDetractorProductFilters
      },
      {
        Key: window.detractorProductDossiers,
        Value: window.npsFeedbackDetractorProductDossiers
      },
      {
        Key: window.detractorProductAlerts,
        Value: window.npsFeedbackDetractorProductAlerts
      },
      {
        Key: window.detractorProductSources,
        Value: window.npsFeedbackDetractorProductSources
      },
      {
        Key: window.detractorProductResponse,
        Value: window.npsFeedbackDetractorProductResponse
      },
      {
        Key: window.detractorProductStability,
        Value: window.npsFeedbackDetractorProductStability
      },
      {
        Key: window.detractorProductInnovative,
        Value: window.npsFeedbackDetractorProductInnovative
      }
    ]
  },
  {
    Key: window.detractorSupport,
    Value: window.npsFeedbackSupport,
    LEVEL2: [
      {
        Key: window.detractorSupportAccessible,
        Value: window.npsFeedbackDetractorSupportAccessible
      },
      {
        Key: window.detractorSupportService,
        Value: window.npsFeedbackDetractorSupportService
      },
      {
        Key: window.detractorSupportSolutions,
        Value: window.npsFeedbackDetractorSupportSolutions
      },
      {
        Key: window.detractorSupportGuidance,
        Value: window.npsFeedbackDetractorSupportGuidance
      }
    ]
  }]
};

var surveySteps = [
  new AddRatingStep(window.npsFeedbackCampaignStep, null, true),
  new AddCustomStep("", "driverInfo", "driverInfo", false, "drivers", null, "driverNext", window.npsFeedbackCampaignSuggestionButtonText),
  new AddOpenFeedbackStep(window.npsFeedbackCampaignSuggestion, true),
  new AddContactUsStep(true),
  new AddFinalSurveyStep()
];

function validateEmail(email, emailRegex) {
  var regexExpression = new RegExp(emailRegex);
  return regexExpression.test(email);
}

function validateTelephone(telephone, telephoneRegex) {
  var regexExpression = new RegExp(telephoneRegex);
  return regexExpression.test(telephone);
}

var queryAssistantOptions = [
  {
    Key: window.queryAssistantTooSpecificCode,
    Value: window.queryAssistantFeedbackTooSpecificText
  },
  {
    Key: window.queryAssistantNotSpecificCode,
    Value: window.queryAssistantFeedbackNotSpecificEnoughText
  },
  {
    Key: window.queryAssistantExactlyRightCode,
    Value: window.queryAssistantFeedbackExactlyRightText
  }];

var queryAssitantSurveySteps = [
  new AddRatingStep(window.queryAssistantFeedbackCampaign, null, true),  
  new AddCustomStep(window.queryAssistantFeedbackCampaignOptionsText, "queryAssistant", "queryAssistant", true, "query-assistant", queryAssistantOptions, "", ""),
  new AddOpenFeedbackStep(window.queryAssistantFeedbackCampaignComment, true),
  new AddFinalSurveyStep()
];

var parallelPrecedentsSurveySteps = [
  new AddRatingStep(window.parallelPrecedentsCampaignScorePopupTitle, null, true),    
  new AddOpenFeedbackStep(window.ParallelPrecedentsCampaignFeedbackPopupTitle, true),
  new AddFinalSurveyStep()
];

