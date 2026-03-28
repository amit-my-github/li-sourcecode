var selectedAttributeHighlighterId = "data-highlighter-id";
var dataHighlightTypeAttr = "data-highlight-type";
var dataHighlightAttr = "data-highlight";
var dataChunkIdAttr = "data-chunkid";
var chunkIds = [];
var findSimilarCaseUrl = "";
var searchOtherReferencesUrl = "";
var isAdvanceMode = false;
var isEnableHighlightTypeMode = false;
var advanceJurisprudenceLegalGroundsSearch = "";
var advanceJurisprudenceSelectItemForSearch = "";
var advanceJurisprudenceLegalGroundRequired = "";
var advanceJurisprudenceSelectionOutOfRange = "";
var advanceJurisprudenceValidationForSelectingLargeText = "";
var advanceJurisprudenceItemsSelected = "";
var advanceJurisprudenceFindSimilarCaseNotFound = "";
var loadAdvanceJurisprudenceSelectionOverviewUrl = "";
var deselectSelectedItems = [];

let dataHighlightedTypes = {
  LegalGround: "legal-ground",
  Facts: "facts",
  Other: "other"
};

$(document).ready(function () {
  if ($("span[" + dataHighlightTypeAttr + "='" + dataHighlightedTypes.LegalGround + "']").length === 0 && $("span[" + dataHighlightTypeAttr + "='" + dataHighlightedTypes.Facts + "']").length === 0) {
    $("#search-similar-docs").addClass("button-disabled");
    $("#showErrorMessage").show();
    $("#error_message").text(advanceJurisprudenceFindSimilarCaseNotFound);
  }

  if (isAdvanceMode) {
    $("#chk-facts, #chk-legal-ground").prop('checked', true);
    applyFactsChecked();
    applyLegelGroundChecked();
  }

  $("#chk-facts").change(function () {
    applyFactsChecked();
  });

  $("#chk-legal-ground").change(function () {
    applyLegelGroundChecked();
  });

  $("#open-selection-overview").click(function () {
    if (isAdvanceMode) {
      displayLoader();
      openSelectionOverview();
    }
  });
  $("#search-similar-docs").click(function () {
    displayLoader();
    let selectedChunkIds = getChunkIds();
    if (isAdvanceMode && selectedChunkIds.length > 30) {
      $("#showErrorMessage").show();
      $("#error_message").text(isEnableHighlightTypeMode ? advanceJurisprudenceSelectionOutOfRange.replace("{0}", selectedChunkIds.length) : advanceJurisprudenceValidationForSelectingLargeText);
      $("#highlight_selection_info").hide();
      $("#search-similar-docs").addClass("button-disabled");
      hideLoader();
    } else if (isAdvanceMode && $("span[" + dataHighlightTypeAttr + "='" + dataHighlightedTypes.LegalGround + "'][data-highlighted='true']").length == 0) {
      $("#showErrorMessage").show();
      $("#error_message").text(advanceJurisprudenceLegalGroundRequired);
      $("#highlight_selection_info").hide();
      $("#search-similar-docs").addClass("button-disabled");
      hideLoader();
    } else {
      if (selectedChunkIds.length > 1) {
        selectedChunkIds = selectedChunkIds.filter(function (item, index, inputArray) { return inputArray.indexOf(item) == index; });
      }
      findSimilarCase(selectedChunkIds);
    }
  });

  $("#search-other-references-docs").click(function () {
    displayLoader();
    searchOtherReferences();
  });

  $("span[" + dataHighlightTypeAttr + "='" + dataHighlightedTypes.LegalGround + "']").click(function (e) {
    e.preventDefault();
    if (isAdvanceMode) {
      $("#search-similar-docs").addClass("button-disabled");
      setDataHighlightedAttribute($(e.target));
      showSelectionMessage();
    }
  });

  $("span[" + dataHighlightTypeAttr + "='" + dataHighlightedTypes.Facts + "']").click(function (e) {
    e.preventDefault();
    if (isAdvanceMode) {
      $("#search-similar-docs").addClass("button-disabled");
      setDataHighlightedAttribute($(e.target));
      showSelectionMessage();
    }
  });

  $(document).on("mouseup", "#localContent", function (e) {
    if (isAdvanceMode && e.which == 1) {
      let targetedElement = $(e.target);
      let closestHighlightedElement = targetedElement.closest("span");
      let closestHighlightedDataAttr = closestHighlightedElement.attr(selectedAttributeHighlighterId);
      if (typeof closestHighlightedDataAttr !== "undefined") {
        removeHighlight(closestHighlightedDataAttr);
      } else if (typeof closestHighlightedDataAttr === "undefined") {
        e.preventDefault();
        let selectedText = getSelectedText();
        if (!isEmpty(selectedText.toString()) && !selectedText.getRangeAt(0).collapsed) {
          chunkIds = [];
          highlight(selectedText, getGuid());
        }
      }
    }
  });
});

function checkSelectedItems(selectedItem) {
  if (isAdvanceMode) {
    let dataHighlightType = selectedItem.getAttribute(dataHighlightTypeAttr);
    let chunkId = selectedItem.getAttribute(dataChunkIdAttr);

    if ($(selectedItem).is(":checked") && deselectSelectedItems.length > 0 && isDeselectSelectedItemExists(dataHighlightType, chunkId)) {
      removeFromDeselectedList(dataHighlightType, chunkId);
    } else {
      deselectSelectedItems.push({ HighlightType: dataHighlightType, ChunkId: chunkId });
    }
  }
}

function isDeselectSelectedItemExists(highlightType, chunkId) {
  return $.grep(deselectSelectedItems, function (item) {
    return item.ChunkId === chunkId && item.HighlightType === highlightType;
  }).length > 0;
}

function removeFromDeselectedList(highlightType, chunkId) {
  deselectSelectedItems.forEach(function (item, index, object) {
    if (item.ChunkId === chunkId && item.HighlightType === highlightType && deselectSelectedItems.filter(val => val.chunkId === item.chunkId && val.HighlightType === item.HighlightType)) {
      object.splice(index, 1);
    }
  });
}

function deselectAllItems() {
  if (isAdvanceMode) {
    deselectSelectedItems = [];
    $(".selected-category").each(function (index, item) {
      let selectedItem = $(item);
      selectedItem.prop('checked', false);
      deselectSelectedItems.push({ HighlightType: selectedItem.attr(dataHighlightTypeAttr), ChunkId: selectedItem.attr(dataChunkIdAttr) });
    })
  }
}

function saveUserSelection() {
  if (isAdvanceMode && deselectSelectedItems.length > 0) {
    deselectSelectedItems.forEach(function (item) {
      $("span[" + dataHighlightTypeAttr + "='" + item.HighlightType + "'][" + dataChunkIdAttr + "='" + item.ChunkId + "']").each(function (n, item) {
        setDataHighlightedAttribute($(item));
      });
    });
    showSelectionMessage();
    deselectSelectedItems = [];
  }
  closeAllLightBox();
}

function closeLightBox() {
  deselectSelectedItems = [];
  closeAllLightBox();
}

function openSelectionOverview() {
  if (isAdvanceMode) {
    let request = {
      LegalGrounds: [],
      Facts: [],
      Other: []
    }
    $("span[data-highlighted='true']").each(function (n, item) {
      let dataHighlightType = item.getAttribute(dataHighlightTypeAttr);
      let chunkId = item.getAttribute(dataChunkIdAttr);
      if (typeof chunkId !== "undefined" && !isEmpty(chunkId)) {
        if (dataHighlightType === dataHighlightedTypes.LegalGround) {
          request.LegalGrounds.push({ Type: dataHighlightType, ChunkId: chunkId, DisplayText: $(item).text() });
        } else if (dataHighlightType === dataHighlightedTypes.Facts) {
          request.Facts.push({ Type: dataHighlightType, ChunkId: chunkId, DisplayText: $(item).text() });
        } else {
          request.Other.push({ Type: dataHighlightType, ChunkId: chunkId, DisplayText: $(item).text() });
        }
      }
    });
    openLightBox("div-advance-jurisprudence-selection-overview", 700, loadAdvanceJurisprudenceSelectionOverviewUrl, null, JSON.stringify({ request: request }));
  }
}

function applyFactsChecked() {
  let factsSpan = $("span[" + dataHighlightTypeAttr + "='" + dataHighlightedTypes.Facts + "']");
  if (factsSpan.length > 0) {
    if (isAdvanceMode) {
      factsSpan.css('cursor', "pointer");
    }
    if ($("#chk-facts").is(':checked')) {
      isEnableHighlightTypeMode = true;
      factsSpan.attr(dataHighlightAttr, "true");
    } else {
      factsSpan.removeAttr(dataHighlightAttr).removeAttr("style");
      if (!$("#chk-legal-ground").is(":checked")) {
        isEnableHighlightTypeMode = false;
      }
    }
    showSelectionMessage();
  }
}

function applyLegelGroundChecked() {
  let legalGroundSpan = $("span[" + dataHighlightTypeAttr + "='" + dataHighlightedTypes.LegalGround + "']");
  if (legalGroundSpan.length > 0) {
    if (isAdvanceMode) {
      legalGroundSpan.css('cursor', "pointer");
    }
    if ($("#chk-legal-ground").is(':checked')) {
      isEnableHighlightTypeMode = true;
      legalGroundSpan.attr(dataHighlightAttr, "true");
      if (isAdvanceMode) {
        legalGroundSpan.attr("data-highlighted", "true");
      }
    } else {
      legalGroundSpan.removeAttr(dataHighlightAttr).removeAttr("style");
      if (isAdvanceMode) {
        legalGroundSpan.removeAttr("data-highlighted");
      }
      if (!$("#chk-facts").is(":checked")) {
        isEnableHighlightTypeMode = false;
      }
    }
    showSelectionMessage();
  }
}

function showSelectionMessage() {
  if (isEnableHighlightTypeMode) {
    let selectedChunkIds = getChunkIds();
    if (selectedChunkIds.length > 0) {
      $("#highlight_selection_info").show().text(advanceJurisprudenceItemsSelected.replace("{0}", selectedChunkIds.length));
      $("#similar_case_selection_info").text(advanceJurisprudenceSelectItemForSearch);
    } else {
      $("#highlight_selection_info").hide();
      $("#similar_case_selection_info").text(advanceJurisprudenceLegalGroundsSearch);
    }
  }
  else {
    $("#highlight_selection_info").hide();
    $("#similar_case_selection_info").text(advanceJurisprudenceLegalGroundsSearch);
  }
  $("#showErrorMessage").hide();
  $("#search-similar-docs").removeClass("button-disabled");
}

function setDataHighlightedAttribute(that) {
  let dataHighlight = that.attr(dataHighlightAttr);
  let dataHighlighted = that.attr("data-highlighted");
  if (typeof dataHighlight !== "undefined" && dataHighlight === "true") {
    if (typeof dataHighlighted === "undefined") {
      that.attr("data-highlighted", "true");
    } else {
      that.removeAttr("data-highlighted");
    }
  } else if (typeof dataHighlighted !== "undefined") {
    if (dataHighlighted !== "true") {
      that.attr("data-highlighted", "true");
    } else {
      that.removeAttr("data-highlighted");
    }
  }
}

function getSelectedText() {
  let selectedText = "";
  if (window.getSelection) {
    selectedText = window.getSelection();
  } else if (document.getSelection) {
    selectedText = document.getSelection();
  } else {
    let selection = document.selection && document.selection.createRange();
    if (selection.text) {
      selectedText = selection.text;
    }
  }
  return selectedText;
}

function getChunkIds() {
  chunkIds = [];
  $("span[data-highlighted='true']").each(function (n, item) {
    let dataHighlightType = item.getAttribute(dataHighlightTypeAttr);
    if (dataHighlightType === dataHighlightedTypes.LegalGround || dataHighlightType === dataHighlightedTypes.Facts || dataHighlightType === dataHighlightedTypes.Other) {
      let chunkId = item.getAttribute(dataChunkIdAttr);
      if (typeof chunkId !== "undefined" && !isEmpty(chunkId)) {
        chunkIds.push(chunkId);
      }
    }
  });
  return chunkIds;
}

function displayLoader() {
  if ($('#loading-middle')) {
    $('#loading-middle').show();
  }
  if ($('#fadeloader')) {
    $('#fadeloader').show();
  }
}

function hideLoader() {
  if ($('#loading-middle')) {
    $('#loading-middle').hide();
  }
  if ($('#fadeloader')) {
    $('#fadeloader').hide();
  }
}

function findSimilarCase(chunkIds) {
  if ($("#hdnMainDocID").length > 0 && parseInt($("#hdnMainDocID").val()) > 0) {
    let request = {
      SourceDocumentId: $("#hdnMainDocID").val(),
      SearchSessionId: $("#hdnParallelPrecedentsSearchSessionId").val(),
      ChunkIds: chunkIds
    };
    $.ajax({
      type: "POST",
      cache: false,
      url: findSimilarCaseUrl,
      data: addRequestVerificationToken({ request: request }),
      dataType: 'json',
      async: false,
      success: function (result) {
        if (result != null) {
          if (!isEmpty(result.RedirectUrl)) {
            window.location = window.websiteBaseUrl + result.RedirectUrl;
          } else {
            customToastr.error(result.Message);
          }
        }
        hideLoader();
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function searchOtherReferences() {
  if ($("#hdnMainDocID").length > 0 && parseInt($("#hdnMainDocID").val()) > 0) {
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.searchOtherReferencesUrl,
      data: addRequestVerificationToken({ documentId: $("#hdnMainDocID").val() }),
      dataType: 'json',
      async: false,
      success: function (result) {
        if (result != null) {
          if (!isEmpty(result.RedirectUrl)) {
            window.location = window.websiteBaseUrl + result.RedirectUrl;
          } else {
            customToastr.error(result.Message);
          }
        }
        hideLoader();
      },
      error: function (xhr, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function removeHighlight(dataHighlightId) {
  let highlighted = document.querySelectorAll('[data-highlighter-id="' + dataHighlightId + '"]');
  let i = highlighted.length;
  while (i--) {
    let node = highlighted[i];
    $(node).removeAttr("data-highlighted").removeAttr(selectedAttributeHighlighterId);
    let dataHighlightType = $(node).attr(dataHighlightTypeAttr);
    if (dataHighlightType === dataHighlightedTypes.LegalGround || dataHighlightType === dataHighlightedTypes.Facts || dataHighlightType === dataHighlightedTypes.Other) {
      chunkIds.splice($(node).attr(dataChunkIdAttr), 1);
    } else {
      node.parentNode.replaceChild(node.firstChild, node);
    }
  }
  showSelectionMessage();
}

function highlight(selectedText, guid) {
  const range = selectedText.getRangeAt(0);
  const { commonAncestorContainer, startContainer, endContainer, startOffset, endOffset } = range;
  const nodes = [];
  let isCollapsed = false;
  if (startContainer === endContainer) {
    const span = document.createElement("span");
    span.className = "selected-text-highlight";
    span.setAttribute(selectedAttributeHighlighterId, guid);
    range.surroundContents(span);
    nodes.push(startContainer);
    return;
  }

  function getNodes(childList) {
    childList.forEach((node) => {
      const nodeSel = selectedText.containsNode(node, true);
      if (!nodeSel) { return; }

      const tempStr = node.nodeValue;
      if (node.nodeType === 3 && tempStr.replace(/(?:^\s+)|(?:\s+$)/g, '') !== "") {
        nodes.push(node);
      }

      if (node.nodeType === 1) {
        let selectedNodeAttribute = $(node).attr(selectedAttributeHighlighterId);
        let dataHighlightType = $(node).attr(dataHighlightTypeAttr);
        if (typeof dataHighlightType !== "undefined" && (dataHighlightType === dataHighlightedTypes.LegalGround || dataHighlightType === dataHighlightedTypes.Facts || dataHighlightType === dataHighlightedTypes.Other)) {
          $(node).attr("data-highlighted", "true").attr(selectedAttributeHighlighterId, guid);
          let chunkId = $(node).attr(dataChunkIdAttr);
          if (typeof chunkId !== "undefined" && !isEmpty(chunkId)) {
            chunkIds.push(chunkId);
            showSelectionMessage();
          }
        }

        if (typeof selectedNodeAttribute === "undefined") {
          if (node.childNodes) getNodes(node.childNodes);
        } else {
          isCollapsed = true;
        }
      }
    });
  }

  getNodes(commonAncestorContainer.childNodes);

  if (isCollapsed) {
    nodes.length = 0;
  }

  nodes.forEach((node, index, listObj) => {
    const { nodeValue, parentNode } = node;
    let text, prevText, nextText;

    if (index === 0) {
      prevText = nodeValue.substring(0, startOffset);
      text = nodeValue.substring(startOffset);
    } else if (index === listObj.length - 1) {
      text = nodeValue.substring(0, endOffset);
      nextText = nodeValue.substring(endOffset);
    } else {
      text = nodeValue;
    }

    const span = document.createElement("span");
    span.className = "selected-text-highlight";
    span.setAttribute(selectedAttributeHighlighterId, guid);
    span.append(document.createTextNode(text));

    parentNode.replaceChild(span, node);

    if (prevText) {
      const prevDOM = document.createTextNode(prevText);
      parentNode.insertBefore(prevDOM, span);
    }

    if (nextText) {
      const nextDOM = document.createTextNode(nextText);
      parentNode.insertBefore(nextDOM, span.nextSibling);
    }
  });

  selectedText.removeRange(range);
}