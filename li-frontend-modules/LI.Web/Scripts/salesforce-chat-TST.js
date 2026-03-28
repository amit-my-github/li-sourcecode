var initESW = function (gslbBaseURL) {
  embedded_svc.settings.extraPrechatInfo = [{
    "entityFieldMaps": [{
      "isExactMatch": false,
      "fieldName": "FirstName",
      "doCreate": false,
      "doFind": false,
      "label": chatFirstNameLabel !== null && chatFirstNameLabel !== "" ? chatFirstNameLabel : "Voornaam"
    }, {
      "isExactMatch": false,
      "fieldName": "LastName",
      "doCreate": false,
      "doFind": false,
      "label": chatLastNameLabel !== null && chatLastNameLabel !== "" ? chatLastNameLabel : "Achternaam"
    }, {
      "doCreate": false,
      "doFind": true,
      "fieldName": "Email",
      "isExactMatch": true,
      "label": chatEmailLabel !== null && chatEmailLabel !== "" ? chatEmailLabel : "E-mail"
    }],
    "entityName": "Contact",
    "linkToEntityName": "Case",
    "linkToEntityField": "ContactId",
    "saveToTranscript": "ContactId",
  }];
  embedded_svc.settings.extraPrechatFormDetails = [{
    "label": chatFirstNameLabel !== null && chatFirstNameLabel !== "" ? chatFirstNameLabel : "Voornaam",
    "transcriptFields": ["First_Name__c"]
  }, {
    "label": chatLastNameLabel !== null && chatLastNameLabel !== "" ? chatLastNameLabel : "Achternaam",
    "transcriptFields": ["Last_Name__c"]
  }, {
    "label": chatEmailLabel !== null && chatEmailLabel !== "" ? chatEmailLabel : "E-mail",
    "transcriptFields": ["Email__c"]
  }];
  embedded_svc.settings.displayHelpButton = true; //Or false
  embedded_svc.settings.language = fullLanguageCode !== null && fullLanguageCode !== '' ? fullLanguageCode : 'nl-NL'; //For example, enter 'en' or 'en-US'

  //embedded_svc.settings.defaultMinimizedText = '...'; //(Defaults to Chat with an Expert)
  //embedded_svc.settings.disabledMinimizedText = '...'; //(Defaults to Agent Offline)

  //embedded_svc.settings.loadingText = ''; //(Defaults to Loading)
  //embedded_svc.settings.storageDomain = 'yourdomain.com'; //(Sets the domain for your deployment so that visitors can navigate subdomains during a chat session)

  // Settings for Chat
  //embedded_svc.settings.directToButtonRouting = function(prechatFormData) {
  // Dynamically changes the button ID based on what the visitor enters in the pre-chat form.
  // Returns a valid button ID.
  //};
  //embedded_svc.settings.prepopulatedPrechatFields = {}; //Sets the auto-population of pre-chat form fields
  //embedded_svc.settings.fallbackRouting = []; //An array of button IDs, user IDs, or userId_buttonId
  //embedded_svc.settings.offlineSupportMinimizedText = '...'; //(Defaults to Contact Us)

  embedded_svc.settings.enabledFeatures = ['LiveAgent'];
  embedded_svc.settings.entryFeature = 'LiveAgent';

  embedded_svc.init(
    'https://wkleu--uat.my.salesforce.com',
    'https://wkleu--uat.sandbox.my.salesforce-sites.com/LRprechat',
    gslbBaseURL,
    '00D5r000000H6fF',
    'LR_NL_Support_LI',
    {
      baseLiveAgentContentURL: 'https://c.la3-c1cs-fra.salesforceliveagent.com/content',
      deploymentId: '57208000000sXuP',
      buttonId: '57308000000kDJw',
      baseLiveAgentURL: 'https://d.la3-c1cs-fra.salesforceliveagent.com/chat',
      eswLiveAgentDevName: 'EmbeddedServiceLiveAgent_Parent04I08000000XcHHEA0_1836b64edb3',
      isOfflineSupportEnabled: false
    }
  );
};

if (!window.embedded_svc) {
  var s = document.createElement('script');
  s.setAttribute('src', 'https://wkleu--uat.my.salesforce.com/embeddedservice/5.0/esw.min.js');
  s.onload = function () {
    initESW(null);
  };
  document.body.appendChild(s);
} else {
  initESW('https://service.force.com');
}