var autocompleteTopicsSubtopicsUrl = "";
var helpCenterMinimumCharacterForAutoCompleteMessage = "";
var noResultFoundMessage = "";
var searchingMessage = "";

function topicSubtopicAutocomplete() {
  $("#help-center-search").select2({
    ajax: {
      url: autocompleteTopicsSubtopicsUrl,
      dataType: 'json',
      data: function (params) {
        return {
          query: params.term
        };
      },
      processResults: function (data) {
        return {
          results: $.map(data.suggestions, function (suggestions) {
            return { id: suggestions.value, text: suggestions.value, topicId: suggestions.TopicId, subtopicId: suggestions.SubtopicId };
          })
        };
      }
    },
    minimumInputLength: 2,
    language: {
      noResults: function () { return noResultFoundMessage; },
      searching: function () { return searchingMessage; },
      inputTooShort: function () { return helpCenterMinimumCharacterForAutoCompleteMessage; }
    }
  });
  $("#help-center-search").on("select2:selecting", function (result) {
    var topicId = result.params.args.data.topicId;
    var subtopicId = result.params.args.data.subtopicId;
    window.location = window.websiteBaseUrl + "helpcenter/topics/" + topicId + "/subtopics/" + subtopicId + "/steps";
  });
}