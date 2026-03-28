var util;
var findChild;
var getNodeName;
var simpleXPathWithTextNodesJQuery;
var temporarySelectionRange;
var temporarySelectionText;
var mouseKeyPressTimer;
var touchTimer;
var getAnnotationUrl;
var saveAnnotationUrl;
var deleteAnnotationUrl;
var loadSaveAnnotationUrl;
var loadAddAnnotationUrl;
var annotationToDelete;
var simpleXPathJQuery;
var simpleXPathPure;
var annotationMode;
var annotationQuote;
var saveHeaderTitle;
var crossRangeWarning;
var outsideRangeWarning;
var overlapWarning;
var outdateWarning;
var hightlightExistWarning;
var notExist;
var forLink;
var highLightClass = "annotator-hl";
var outdatedAnnotations;
var loadOutdatedAnnotationUrl;
var outdateText;
var outdateQuote;
var annotationTooltip;
var annotationCrossReferenceTechnicalErrorMessage;
var mode = {
  Read: "R",
  Write: "W",
  Delete: "D"
};
var isAnnotationEnable;
var invalidDataMessage;
var isUserloggedin = false;
var arrangementText = "";
var articleText = "";

var __hasProp = {}.hasOwnProperty;
var __extends = function (child, parent) {
  for (var key in parent) {
    if (__hasProp.call(parent, key)) child[key] = parent[key];
  }

  function ctor() { this.constructor = child; }

  ctor.prototype = parent.prototype;
  child.prototype = new ctor();
  child.__super__ = parent.prototype;
  return child;
};
function isAnnotatedTextClicked() {
  var selection = window.getSelection();
  return selection != '' && selection.rangeCount != null && selection.getRangeAt(0).commonAncestorContainer != null && selection.getRangeAt(0).commonAncestorContainer.localName != 'body' && selection.getRangeAt(0).startContainer != null && selection.getRangeAt(0).startContainer.parentNode != null && selection.getRangeAt(0).startContainer.parentNode.className != highLightClass;
}

$(function () {
  if (!window.sessionStorage.length) {
    localStorage.setItem('getSessionStorage', Date.now());
  }
  window.addEventListener('storage', function (event) {
    if (event.key == 'getSessionStorage') {
      localStorage.setItem('OfflineAnnotations', JSON.stringify(window.sessionStorage));
      localStorage.removeItem('OfflineAnnotations');
    } else if (event.key == 'OfflineAnnotations' && !window.sessionStorage.length) {
      var data = event.newValue != null && event.newValue.length ? JSON.parse(event.newValue) : "";
      for (var key in data) {
        window.sessionStorage.setItem(key, data[key]);
      }
    }
  });

  $('#localPresentationContent').bind("mousedown", function () {
    if (isAnnotationEnable && !isIPadView()) {
      clearTimeout(mouseKeyPressTimer);
    }
  });
  $('#localPresentationContent').bind("mouseup", function (e) {
    if (isAnnotationEnable && !isIPadView()) {
      mouseKeyPressTimer = window.setTimeout(function () {
        var selection = window.getSelection();
        var annotationLinks = $('#action-links');
        if (selection != '' && isAnnotatedTextClicked()) {
          var calLeft;
          var calTop;
          var lp = document.getElementById("localPresentationContent").getBoundingClientRect();
          if (e.pageX + annotationLinks.width() > lp.right) {
            calLeft = e.pageX - annotationLinks.width();
          } else {
            calLeft = e.pageX;
          }

          if (e.pageY + annotationLinks.height() + 20 > lp.bottom) {
            calTop = e.pageY - annotationLinks.height();
          } else {
            calTop = e.pageY;
          }
          annotationLinks.show();
          annotationLinks.addClass("active");
          annotationLinks.attr("style", "top:" + calTop + "px;left:" + calLeft + "px;position:absolute; z-index: 9999; opacity: 1.0;display:block");
        } else {
          annotationLinks.hide();
        }
      }, 100);
    }
  });
  $("#localPresentationContent").on('touchstart touchend', function () {
    if (isAnnotationEnable && !isIPadView()) {
      touchTimer = window.setTimeout(function () {
        var selection = window.getSelection();
        var annotationLinks = $('#action-links');
        if (selection != '' && isAnnotatedTextClicked()) {
          annotationLinks.show();
          annotationLinks.addClass("active");
          annotationLinks.attr("style", "bottom:40px;right:20px;position:absolute; z-index: 9999; opacity: 1.0;display:block");
        } else {
          annotationLinks.hide();
        }
      }, 1500);
    }
  });
});

$ = jQuery;
util = {};

util.xpathFromNode = function (el, relativeRoot) {
  var result;
  try {
    result = simpleXPathJQuery.call(el, relativeRoot);
  } catch (e) {
    result = simpleXPathPure.call(el, relativeRoot);
  }
  return result;
};

simpleXPathJQuery = function (relativeRoot) {
  var jq;
  jq = this.map(function () {
    var elem, idx, path, tagName;
    path = '';
    elem = this;
    while ((elem != null ? elem.nodeType : void 0) === Node.ELEMENT_NODE && elem !== relativeRoot) {
      if (elem != null) {
        tagName = elem.tagName.replace(":", "\\:");
        idx = $(elem.parentNode).children(tagName).index(elem) + 1;
        idx = "[" + idx + "]";
        path = "/" + elem.tagName.toLowerCase() + idx + path;
        elem = elem.parentNode;
      }
    }
    return path;
  });
  return jq.get();
};

simpleXPathPure = function (relativeRoot) {
  var getPathSegment, getPathTo, jq, rootNode;
  getPathSegment = function (node) {
    var name, pos;
    name = getNodeName(node);
    pos = getNodePosition(node);
    return "" + name + "[" + pos + "]";
  };
  rootNode = relativeRoot;
  getPathTo = function (node) {
    var xpath;
    xpath = '';
    while (node !== rootNode) {
      if (node == null) {
        throw new Error("Called getPathTo on a node which was not a descendant of @rootNode. " + rootNode);
      }
      xpath = (getPathSegment(node)) + '/' + xpath;
      node = node.parentNode;
    }
    xpath = '/' + xpath;
    xpath = xpath.replace(/\/$/, '');
    return xpath;
  };
  jq = this.map(function () {
    var path;
    path = getPathTo(this);
    return path;
  });
  return jq.get();
};

var getNodePosition = function (node) {
  var pos, tmp;
  pos = 0;
  tmp = node;
  while (tmp) {
    if (tmp.nodeName === node.nodeName) {
      pos++;
    }
    tmp = tmp.previousSibling;
  }
  return pos;
};

util.nodeFromXPath = function (xp, root) {
  var idx, name, node, step, steps, i, len, ref1;
  steps = xp.substring(1).split("/");
  node = root;
  for (i = 0, len = steps.length; i < len; i++) {
    step = steps[i];
    ref1 = step.split("[");
    name = ref1[0];
    idx = ref1[1];
    idx = idx != null ? parseInt((idx.split("]"))[0]) : 1;
    node = findChild(node, name.toLowerCase(), idx);
  }
  return node;
};

util.flatten = function (array) {
  var flatten;
  flatten = function (ary) {
    var el, flat, i, len;
    flat = [];
    for (i = 0, len = ary.length; i < len; i++) {
      el = ary[i];
      flat = flat.concat(el && $.isArray(el) ? flatten(el) : el);
    }
    return flat;
  };
  return flatten(array);
};

util.getTextNodes = function (jq) {
  var getTextNodes;
  getTextNodes = function (node) {
    var nodes;
    if (node && node.nodeType !== Node.TEXT_NODE) {
      nodes = [];
      if (node.nodeType !== Node.COMMENT_NODE) {
        node = node.lastChild;
        while (node) {
          nodes.push(getTextNodes(node));
          node = node.previousSibling;
        }
      }
      return nodes.reverse();
    } else {
      return node;
    }
  };
  return jq.map(function () {
    return util.flatten(getTextNodes(this));
  });
};

util.getFirstTextNodeNotBefore = function (n) {
  var result; switch (n.nodeType) { case Node.TEXT_NODE: return n; case Node.ELEMENT_NODE: if (n.firstChild != null) { result = util.getFirstTextNodeNotBefore(n.firstChild); if (result != null) { return result; } } break; } n = n.nextSibling; if (n != null) { return util.getFirstTextNodeNotBefore(n); } else { return null; }
};

util.getLastTextNodeUpTo = function (n) { var result; switch (n.nodeType) { case Node.TEXT_NODE: return n; case Node.ELEMENT_NODE: if (n.lastChild != null) { result = util.getLastTextNodeUpTo(n.lastChild); if (result != null) { return result; } } break; } n = n.previousSibling; if (n != null) { return util.getLastTextNodeUpTo(n); } else { return null; } };

findChild = function (node, type, index) {
  var child, children, found, name, i, len;
  if (!node.hasChildNodes()) {
    throw new Error("XPath error: node has no children!");
  }
  children = node.childNodes;
  found = 0;
  for (i = 0, len = children.length; i < len; i++) {
    child = children[i];
    name = getNodeName(child);
    if (name === type) {
      found += 1;
      if (found === index) {
        return child;
      }
    }
  }
  throw new Error("XPath error: wanted child not found.");
};

getNodeName = function (node) {
  var nodeName;
  nodeName = node.nodeName.toLowerCase();
  switch (nodeName) {
    case "#text":
      return "text()";
    case "#comment":
      return "comment()";
    case "#cdata-section":
      return "cdata-section()";
    default:
      return nodeName;
  }
};

simpleXPathWithTextNodesJQuery = function (relativeRoot) {
  var jq;
  jq = this.map(function () {
    var elem, idx, path, tagName;
    var textNode, textNodeIndex, textNodePath;
    path = '';
    elem = $(this)[0].parentNode;
    textNode = $(this)[0];
    var textNodeList = $.grep(this.parentNode.childNodes, function (txtNode) {
      return txtNode.nodeType == Node.TEXT_NODE;
    });

    textNodeIndex = Array.prototype.indexOf.call(textNodeList, textNode) + 1;
    textNodeIndex = "[" + textNodeIndex + "]";
    textNodePath = "/text()" + textNodeIndex;
    while ((elem != null ? elem.nodeType : void 0) === Node.ELEMENT_NODE && elem !== relativeRoot) {
      if (elem != null) {
        tagName = elem.tagName.replace(":", "\\:");
        idx = $(elem.parentNode).children(tagName).index(elem) + 1;
        idx = "[" + idx + "]";
        path = "/" + elem.tagName.toLowerCase() + idx + path;
        elem = elem.parentNode;
      }
    }
    return path + textNodePath;
  });
  return jq.get();
};

Range = {};

Range.sniff = function (r) {
  if (r.commonAncestorContainer != null) {
    return new Range.BrowserRange(r);
  } else if (typeof r.start === "string") {
    return new Range.SerializedRange(r);
  } else if (r.start && typeof r.start === "object") {
    return new Range.NormalizedRange(r);
  } else {
    return false;
  }
};

Range.nodeFromXPath = function (xpath, root) {
  var customResolver, evaluateXPath, namespace, node, segment;
  if (root == null) {
    root = document;
  }
  evaluateXPath = function (xp, nsResolver) {
    if (nsResolver == null) {
      nsResolver = null;
    }
    try {
      return document.evaluate('.' + xp, root, nsResolver, window.XPathResult.FIRST_ORDERED_NODE_TYPE, null).singleNodeValue;
    } catch (error) {
      return util.nodeFromXPath(xp, root);
    }
  };
  if (!$.isXMLDoc(document.documentElement)) {
    return evaluateXPath(xpath);
  } else {
    customResolver = document.createNSResolver(document.ownerDocument === null ? document.documentElement : document.ownerDocument.documentElement);
    node = evaluateXPath(xpath, customResolver);
    if (!node) {
      xpath = ((function () {
        var k, len2, ref1, results;
        ref1 = xpath.split('/');
        results = [];
        for (k = 0, len2 = ref1.length; k < len2; k++) {
          segment = ref1[k];
          if (segment && segment.indexOf(':') === -1) {
            results.push(segment.replace(/^([a-z]+)/, 'xhtml:$1'));
          } else {
            results.push(segment);
          }
        }
        return results;
      })()).join('/');
      namespace = document.lookupNamespaceURI(null);
      customResolver = function (ns) {
        if (ns === 'xhtml') {
          return namespace;
        } else {
          return document.documentElement.getAttribute('xmlns:' + ns);
        }
      };
      node = evaluateXPath(xpath, customResolver);
    }
    return node;
  }
};

Range.RangeError = (function (superRange) {
  __extends(RangeError, superRange);

  // ReSharper disable InconsistentNaming
  function RangeError(type, message, parent) {
    // ReSharper restore InconsistentNaming
    this.type = type;
    this.message = message;
    this.parent = parent != null ? parent : null;
    RangeError.__super__.constructor.call(this, this.message);
  }

  return RangeError;

})(Error);

Range.BrowserRange = (function () {
  // ReSharper disable InconsistentNaming
  function BrowserRange(obj) {
    // ReSharper restore InconsistentNaming
    this.commonAncestorContainer = obj.commonAncestorContainer;
    this.startContainer = obj.startContainer;
    this.startOffset = obj.startOffset;
    this.endContainer = obj.endContainer;
    this.endOffset = obj.endOffset;
  }

  BrowserRange.prototype.normalize = function () {
    var n, node, nr, r;
    if (this.tainted) {
      return false;
    } else {
      this.tainted = true;
    }
    r = {};
    if (this.startContainer.nodeType === Node.ELEMENT_NODE) {
      r.start = util.getFirstTextNodeNotBefore(this.startContainer.childNodes[this.startOffset]);
      r.startOffset = 0;
    } else {
      r.start = this.startContainer;
      r.startOffset = this.startOffset;
    }
    if (this.endContainer.nodeType === Node.ELEMENT_NODE) {
      node = this.endContainer.childNodes[this.endOffset];
      if (node != null) {
        n = node;
        while ((n != null) && (n.nodeType !== Node.TEXT_NODE)) {
          n = n.firstChild;
        }
        if (n != null) {
          r.end = n;
          r.endOffset = 0;
        }
      }
      if (r.end == null) {
        node = this.endContainer.childNodes[this.endOffset - 1];
        r.end = util.getLastTextNodeUpTo(node);
        r.endOffset = r.end.nodeValue.length;
      }
    } else {
      r.end = this.endContainer;
      r.endOffset = this.endOffset;
    }
    nr = {};
    if (r.startOffset > 0) {
      if (r.start.nodeValue.length > r.startOffset) {
        nr.start = r.start.splitText(r.startOffset);
      } else {
        nr.start = r.start.nextSibling == null ? r.start.parentElement.nextSibling : r.start.nextSibling; //changed for node who does not have next sibling 
      }
    } else {
      nr.start = r.start;
    }
    if (r.start === r.end) {
      if (nr.start.nodeValue.length > (r.endOffset - r.startOffset)) {
        nr.start.splitText(r.endOffset - r.startOffset);
      }
      nr.end = nr.start;
    } else {
      if (r.end.nodeValue.length > r.endOffset) {
        r.end.splitText(r.endOffset);
      }
      nr.end = r.end;
    }
    nr.commonAncestor = this.commonAncestorContainer;
    while (nr.commonAncestor.nodeType !== Node.ELEMENT_NODE) {
      nr.commonAncestor = nr.commonAncestor.parentNode;
    }
    return new Range.NormalizedRange(nr);
  };

  BrowserRange.prototype.serialize = function (root, ignoreSelector) {
    return this.normalize(root).serialize(root, ignoreSelector);
  };

  return BrowserRange;

})();

Range.NormalizedRange = (function () {
  // ReSharper disable InconsistentNaming
  function NormalizedRange(obj) {
    // ReSharper restore InconsistentNaming
    this.commonAncestor = obj.commonAncestor;
    this.start = obj.start;
    this.end = obj.end;
  }

  NormalizedRange.prototype.normalize = function () {
    return this;
  };

  NormalizedRange.prototype.limit = function (bounds) {
    var nodes, parent, startParents, k, len2, ref1;
    nodes = $.grep(this.textNodes(), function (node) {
      return node.parentNode === bounds || $.contains(bounds, node.parentNode);
    });
    if (!nodes.length) {
      return null;
    }
    this.start = nodes[0];
    this.end = nodes[nodes.length - 1];
    startParents = $(this.start).parents();
    ref1 = $(this.end).parents();
    for (k = 0, len2 = ref1.length; k < len2; k++) {
      parent = ref1[k];
      if (startParents.index(parent) !== -1) {
        this.commonAncestor = parent;
        break;
      }
    }
    return this;
  };

  NormalizedRange.prototype.serialize = function (root, ignoreSelector) {
    var end, serialization, start;
    serialization = function (node, isEnd) {
      var n, nodes, offset, origParent, textNodes, xpath, k, len2;
      if (ignoreSelector) {
        origParent = $(node).parents(":not(" + ignoreSelector + ")").eq(0);
      } else {
        origParent = $(node).parent();
      }
      xpath = util.xpathFromNode(origParent, root)[0];
      textNodes = util.getTextNodes(origParent);
      nodes = textNodes.slice(0, textNodes.index(node));
      offset = 0;
      for (k = 0, len2 = nodes.length; k < len2; k++) {
        n = nodes[k];
        offset += n.nodeValue.length;
      }
      if (isEnd) {
        return [xpath, offset + node.nodeValue.length];
      } else {
        return [xpath, offset];
      }
    };
    start = serialization(this.start);
    end = serialization(this.end, true);
    return new Range.SerializedRange({
      start: start[0],
      end: end[0],
      startOffset: start[1],
      endOffset: end[1]
    });
  };

  NormalizedRange.prototype.text = function () {
    var node;
    return ((function () {
      var k, len2, ref1, results;
      ref1 = this.textNodes();
      results = [];
      for (k = 0, len2 = ref1.length; k < len2; k++) {
        node = ref1[k];
        results.push(node.nodeValue);
      }
      return results;
    }).call(this)).join('');
  };

  NormalizedRange.prototype.textNodes = function () {
    var end, start, textNodes, ref1;
    textNodes = util.getTextNodes($(this.commonAncestor));
    ref1 = [textNodes.index(this.start), textNodes.index(this.end)];
    start = ref1[0];
    end = ref1[1];
    return $.makeArray(textNodes.slice(start, +end + 1 || 9e9));
  };

  NormalizedRange.prototype.toRange = function () {
    var range;
    range = document.createRange();
    range.setStartBefore(this.start);
    range.setEndAfter(this.end);
    return range;
  };

  return NormalizedRange;

})();

Range.SerializedRange = (function () {
  // ReSharper disable InconsistentNaming
  function SerializedRange(obj) {
    // ReSharper restore InconsistentNaming
    this.start = obj.start;
    this.startOffset = obj.startOffset;
    this.end = obj.end;
    this.endOffset = obj.endOffset;
  }

  SerializedRange.prototype.normalize = function (root) {
    var contains, e, length, node, p, range, targetOffset, tn, k, l, len2, len3, ref1, ref2;
    range = {};
    ref1 = ['start', 'end'];
    for (k = 0, len2 = ref1.length; k < len2; k++) {
      p = ref1[k];
      try {
        node = Range.nodeFromXPath(this[p], root);
      } catch (error) {
        e = error;
        throw new Range.RangeError(p, ("Error while finding " + p + " node: " + this[p] + ": ") + e, e);
      }
      if (!node) {
        throw new Range.RangeError(p, "Couldn't find " + p + " node: " + this[p]);
      }
      length = 0;
      targetOffset = this[p + 'Offset'];
      if (p === 'end') {
        targetOffset--;
      }
      ref2 = util.getTextNodes($(node));
      for (l = 0, len3 = ref2.length; l < len3; l++) {
        tn = ref2[l];
        if (length + tn.nodeValue.length > targetOffset) {
          range[p + 'Container'] = tn;
          range[p + 'Offset'] = this[p + 'Offset'] - length;
          break;
        } else {
          length += tn.nodeValue.length;
        }
      }
      if (range[p + 'Offset'] == null) {
        throw new Range.RangeError("" + p + "offset", "Couldn't find offset " + this[p + 'Offset'] + " in element " + this[p]);
      }
    }
    contains = document.compareDocumentPosition == null ? function (a, b) {
      return a.contains(b);
    } : function (a, b) {
      return a.compareDocumentPosition(b) & 16;
    };
    $(range.startContainer).parents().each(function () {
      if (contains(this, range.endContainer)) {
        range.commonAncestorContainer = this;
        return false;
      }
      // ReSharper disable NotAllPathsReturnValue
    });
    // ReSharper restore NotAllPathsReturnValue
    return new Range.BrowserRange(range).normalize(root);
  };

  SerializedRange.prototype.serialize = function (root, ignoreSelector) {
    return this.normalize(root).serialize(root, ignoreSelector);
  };

  SerializedRange.prototype.toObject = function () {
    return {
      start: this.start,
      startOffset: this.startOffset,
      end: this.end,
      endOffset: this.endOffset
    };
  };

  return SerializedRange;

})();

function getNextNode(node) {
  if (node.firstChild) {
    return node.firstChild;
  }
  while (node) {
    if (node.nextSibling) {
      return node.nextSibling;
    }
    node = node.parentNode;
  }
  // ReSharper disable NotAllPathsReturnValue
}
// ReSharper restore NotAllPathsReturnValue

function getNodesInRange(range) {
  var start = range.startContainer.childNodes[range.startOffset] || range.startContainer;
  var end = range.endContainer.childNodes[range.endOffset] || range.endContainer;
  var commonAncestor = range.commonAncestorContainer;
  var nodes = [];
  var node;
  for (node = start.parentNode; node; node = node.parentNode) {
    nodes.push(node);
    if (node == commonAncestor)
      break;
  }
  nodes.reverse();
  for (node = start; node; node = getNextNode(node)) {
    if (!$(node.parentNode).closest(commonAncestor)[0]) break;
    nodes.push(node);
    if (node == end)
      break;
  }
  return nodes;
}

function isAnnotationAppliedInRange() {
  var nodes = getNodesInRange(temporarySelectionRange);
  var annotatatedNode = $.grep(nodes, function (node) {
    return $(node).attr("class") == highLightClass;
  });
  return annotatatedNode != null && annotatatedNode.length >= 1;

}

function getXPath(root, ignoreSelector) {
  var end, serialization, start, range;
  root = root == undefined ? $("#localPresentationContent")[0] : root;
  serialization = function (node, isEnd) {
    var n, nodes, offset, origParent, textNodes, xpath, k, len2;
    if (ignoreSelector) {
      origParent = $(node).parents(":not(" + ignoreSelector + ")").eq(0);
    } else {
      origParent = $(node).parent();
    }
    xpath = util.xpathFromNode(origParent, root)[0];
    textNodes = util.getTextNodes(origParent);
    nodes = textNodes.slice(0, textNodes.index(node));
    offset = 0;
    for (k = 0, len2 = nodes.length; k < len2; k++) {
      n = nodes[k];
      offset += n.nodeValue.length;
    }
    if (isEnd) {
      return [xpath, offset + node.nodeValue.length];
    } else {
      return [xpath, offset];
    }
  };
  var selection = temporarySelectionRange;
  var br = new Range.BrowserRange(selection).normalize(root);
  if (!isOverlapped(br.start) && !isOverlapped(br.end) && !isAnnotationAppliedInRange()) {
    start = serialization(br.start);
    end = serialization(br.end, true);
    temporarySelectionRange = '';

    var rangePath = {
      start: start[0],
      end: end[0],
      startOffset: start[1],
      endOffset: end[1]
    };
    range = { success: true, rangePath: rangePath };

  } else {
    range = { success: false, rangePath: null };
  }
  return range;
}

function isOverlapped(node) {
  return $(node).parent().attr("class") == highLightClass;
}

function saveAnnotation() {
  var quote = $("#Quote").val();
  var documentId = $("#DocumentId").val();
  var form = $('#frmLightBox');
  if (form.valid()) {
    displayLoader();
    if (documentId != '' && documentId.length > 0) {
      callSaveAnnotation(null, "", "", quote, documentId, isAnnotationExistOffline(documentId));
    } else if (temporarySelectionRange != undefined) {
      var startDocumentId = getDocumentId(temporarySelectionRange.startContainer);
      if (!isHighlightingApplied([startDocumentId])) {
        var endDocumentId = getDocumentId(temporarySelectionRange.endContainer);
        if (startDocumentId != 'undefined' && startDocumentId != null && endDocumentId != 'undefined' && endDocumentId != null) {
          if (startDocumentId == endDocumentId) {
            var root = $('div[documentid=' + startDocumentId + ']')[0] == undefined ? $("#localPresentationContent")[0] : $('div[documentid=' + startDocumentId + ']')[0];
            var range = getXPath(root, '.' + highLightClass);
            if (range != undefined) {
              if (range.success) {
                window.setTimeout(function () {
                  callSaveAnnotation(range.rangePath, startDocumentId, temporarySelectionText, quote, '');
                }, 500);
              } else {
                hideLoader();
                showPopupErrorMessage(overlapWarning);
              }
            }
          } else {
            hideLoader();
            showPopupErrorMessage(crossRangeWarning);
          }
        } else {
          hideLoader();
          showPopupErrorMessage(outsideRangeWarning);
        }
      } else {
        hideLoader();
        showPopupErrorMessage(hightlightExistWarning);
      }
    }
  }
  else {
    $(".validation-summary-errors").show();
  }
}

function highLightSelectedrange(rangePath, root, documentId) {
  var annotation = {};
  annotation.quote = [];
  annotation.range = {};
  annotation.highlights = [];
  var normed = Range.sniff(rangePath).normalize(root);
  annotation.quote.push($.trim(normed.text()));
  annotation.range = normed.serialize(root, '.' + highLightClass);
  $.merge(annotation.highlights, this.highlightRange(normed, null, documentId, ""));
  annotation.quote = annotation.quote.join(' / ');
  $(annotation.highlights).data('annotation', annotation);
  return annotation;
}

function callSaveAnnotation(rangePath, forDocumentId, text, quote, documentId, isAuthenticationRequired) {
  var range = null;
  if (rangePath != null) {
    range = { Start: rangePath.start, End: rangePath.end, StartOffset: rangePath.startOffset, EndOffset: rangePath.endOffset };
  }
  var alternetValue = $('#hdnTreeSource').val().length > 0 ? $('#hdnTreeSource').val() : $('#hdnMainDocID').val();
  var model =
  {
    Range: range,
    Quote: quote,
    Text: text,
    ForDocumentId: forDocumentId,
    DocumentId: documentId,
    Source: window.isLawBrowser ? $('#hdnLawID').val() : alternetValue,
    IsAuthenticationRequired: isAuthenticationRequired
  };
  $.ajax({
    type: 'POST',
    url: saveAnnotationUrl,
    data: addRequestVerificationToken({ model: model }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        if (documentId == '') {
          var root = $('div[documentid=' + forDocumentId + ']')[0] == undefined ? $("#localPresentationContent")[0] : $('div[documentid=' + forDocumentId + ']')[0];
          highLightSelectedrange(rangePath, root, result.DocumentId);
          addOfflineAnnotations(result.DocumentId, text, quote, range, forDocumentId);
        } else {
          updateOfflineAnnotations(documentId, quote);
        }
        closeAllLightBox();
      } else if (documentId == '') {
        showPopupErrorMessage(overlapWarning);
      } else {
        alert(invalidDataMessage);
      }
      hideLoader();
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function getCurrentNodeMetadata(node) {
  var selectedElementPath = $(node).parents();
  var documentId = '';  
  var nodeLength = 1;
  $.each(selectedElementPath, function (key, value) {
    documentId = $(value).attr("documentid");
    if (documentId != null && documentId.length > 0) {
      return false;
    } else {      
      nodeLength++;
    }    
  });  
  return nodeLength + "|" + documentId;
}

function getDocumentAnnotations(forDocumentId) {
  if (isAnnotationEnable && !isIPadView() && isUserloggedin) {
    window.setTimeout(function () {
      $.ajax({
        type: 'POST',
        cache: false,
        url: getAnnotationUrl,
        data: addRequestVerificationToken({ forDocumentId: forDocumentId }),
        dataType: 'json',
        success: function (result) {
          if (result != null && result.response != null && result.response.length > 0) {
            updateProcessedAnnotationsAndLoad(result.response, forDocumentId, loadAnnotations);
            loadAnnotations(result.response, forDocumentId);
          } else {
            updateProcessedAnnotationsAndLoad(null, forDocumentId, loadAnnotations);
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }, 900);
  }
}

function isHighlightingApplied(forDocumentId) {
  var highlightElement;
  var highlightLpElement;
  var highlightLpSingleElement;
  var isSingleDocument = !($(".jstree") != null && $(".jstree").length > 0);
  highlightElement = $('div[documentid="' + forDocumentId + '"]').find('span.highlight');
  highlightLpElement = $('div[documentid="' + forDocumentId + '"]').find('b[data-highlight]');
  highlightLpSingleElement = $('b[data-highlight]');
  return (highlightElement != null && highlightElement.length > 0) || (!isSingleDocument && highlightLpElement != null && highlightLpElement.length > 0) || (isSingleDocument && highlightLpSingleElement != null && highlightLpSingleElement.length > 0);
}

function applyEventOnSelection(documentId) {
  $("mark[data-id=" + documentId + "]").bind("click", function () {
    openSaveAnnotation($(this).attr("data-id"));
  });
}

function openSaveAnnotation(documentId) {
  $("#action-links").hide();

  openLightBox("annotation-popup", 580, loadSaveAnnotationUrl, "", JSON.stringify({ documentId: documentId, isAuthenticationRequired: isAnnotationExistOffline(documentId) }), openSaveAnnotationCallback);
}

function openAddAnnotation() {
  var selection = window.getSelection();
  if (selection != '') {
    temporarySelectionRange = selection.getRangeAt(0);
    temporarySelectionText = selection.toString();
    $("#action-links").hide();
    openLightBox("annotation-popup", 580, loadAddAnnotationUrl, "", null, openAddAnnotationCallback);
  }
}

function openDeleteAnnotation(documentId) {
  closeAllLightBox();
  openLightBox("delete-annotation-popup", 580, window.loadDeleteAnnotationUrl, "", JSON.stringify({ documentId: documentId }), openDeleteAnnotationCallback);
}

function deleteAnnotation() {
  displayLoader();
  var documentId = $("#DocumentId").val();
  $.ajax({
    type: 'POST',
    url: deleteAnnotationUrl,
    data: addRequestVerificationToken({ documentId: documentId, isAuthenticationRequired: isAnnotationExistOffline(documentId) }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        removeRange(documentId);
        deleteOfflineAnnotations(documentId, true);
        hideLoader();
        closeAllLightBox();
      } else {
        hideLoader();
        alert(invalidDataMessage);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function removeRange(documentId) {
  $('mark[data-id=' + documentId + ']').contents().unwrap();
}

function showAnnotationInCrossRef(documentId, isLaw, articleNumber) {
  if (isDesktopView()) {
    $(".col3 #LPLeftClose").show();
  }
  if (isAnnotationEnable && !isIPadView()) {
    CrossRefProgressBar.show();
    var article = articleNumber == "" || isLaw ? " " + window.arrangementText + " " : " " + window.articleText + " " + articleNumber;
    var htmlControls = "<li id=\"cross-ref-annotations\"  data-id=\"" + documentId + "\" class=\"crosslink_list\"><a>" + forLink + (article) + "</a>";
    var controls = "";
    $.ajax({
      type: 'POST',
      cache: false,
      url: getAnnotationUrl,
      data: addRequestVerificationToken({ forDocumentId: documentId }),
      dataType: 'json',
      success: function (result) {
        if ((result != 'undefined' && result != null && result.response != null && result.response.length > 0) || isOfflineAnnotationsExist(documentId)) {
          var onlineAnnotations = null;
          $("#cross-ref-annotations").remove();
          if (result != 'undefined' && result != null && result.response != null && result.response.length > 0) {
            onlineAnnotations = result.response;
            $.each(result.response, function (key, value) {
              var outdated = $.inArray(value.DocumentId, outdatedAnnotations) >= 0;
              var text = value.Quote != null && value.Quote != '' ? value.Quote : value.Text;
              text = checkMaxLengthAndApplyFormatText(text, 100, false, 4);
              if (outdated) {
                controls = controls + "<p class=\"red-link-box\"><a href='javascript:void(0)' class='outdated-cross-ref' onclick=\"showOutdated('" + value.DocumentId + "','" + value.Text.replace(/'/g, "\\'") + "','" + value.Quote.replace(/'/g, "\\'") + "')\">" + text + "</a></p>";
              } else {
                controls = controls + "<p class=\"red-link-box\"><a href='javascript:void(0)' class='red-link c-primary' onclick=\"jumpToSelectedText('" + value.DocumentId + "')\">" + text + "</a></p>";
              }
            });
          }
          var annotations = updateProcessedAnnotationsAndLoad(onlineAnnotations, documentId, null);
          window.setTimeout(function () {
            if (annotations != null && annotations.length > 0) {
              $.each(annotations, function (annotationKey, annotationValue) {
                var text = annotationValue.Quote != null && annotationValue.Quote != '' ? annotationValue.Quote : annotationValue.Text;
                text = checkMaxLengthAndApplyFormatText(text, 100, false, 4);
                controls = controls + "<p class=\"red-link-box\"><a href='javascript:void(0)' class='red-link c-primary' onclick=jumpToSelectedText('" + annotationValue.DocumentId + "')>" + text + "</a></p>";
              });
            }
            controls = htmlControls + controls + "</li>";
            $('#annotations-right-panel').append(controls);
            CrossRefProgressBar.hide();
          }, 800);
        } else {
          controls = htmlControls + "<p>" + notExist + "</p></li>";
          $("#cross-ref-annotations").remove();
          $('#annotations-right-panel').append(controls);
          CrossRefProgressBar.hide();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        controls = htmlControls + "<p>" + annotationCrossReferenceTechnicalErrorMessage + "</p></li>";
        $("#cross-ref-annotations").remove();
        $('#annotations-right-panel').append(controls);
        showAjaxRequestFailMessage(xhr, errorThrown);
        CrossRefProgressBar.hide();
      }
    });
  }
 }

function jumpToSelectedText(documentId) {
  if (!isDesktopView()) {
    adjustCrossRefPanel(false);
  }
  var control = $('mark[data-id=' + documentId + ']');
  control.first().scrollintoview({ duration: 500 });
  highlightObject(control);
}

function getDocumentId(node) {
  var documentId;
  var data = getCurrentNodeMetadata(node).split("|");
  if (data != null && data.length > 1 && data[1] != "undefined") {
    documentId = data[1];
  } else {
    documentId = getTopDocumentId(node);
  }
  return documentId;
}

function getTopDocumentId(node) {
  var documentId = '';
  if (node != null) {
    var nodeParents = $(node).parents();
    $.each(nodeParents, function (key, value) {
      if ($(value).attr("id") == "localPresentationContent") {
        documentId = $("#hdnMainDocID").val();
        return false;
      }
      // ReSharper disable NotAllPathsReturnValue
    });
    // ReSharper restore NotAllPathsReturnValue
  }
  return documentId;
}

function loadAnnotations(annotations, documentId) {
  var loader;
  var annotationList = annotations;
  loader = function (annList) {
    var n, now, k, len2;
    if (annList == null) {
      annList = [];
    }
    now = annList.splice(0, 10);
    for (k = 0, len2 = now.length; k < len2; k++) {
      n = now[k];
      setupAnnotation(n, documentId);
    }
    if (annList.length > 0) {
      return setTimeout((function () {
        return loader(annList);
      }), 10);
    }
    // ReSharper disable NotAllPathsReturnValue
  };
  // ReSharper restore NotAllPathsReturnValue
  loader(annotationList);
}

function setupAnnotation(annotation, forDocumentId) {
  var normed, normedRanges, r, root, l, len3, ref1;
  root = $('div[documentid=' + forDocumentId + ']')[0] == undefined ? $("#localPresentationContent")[0] : $('div[documentid=' + forDocumentId + ']')[0];
  normedRanges = [];
  annotation.range = convertRangeObjectToLowerCase(annotation);
  ref1 = annotation.range;
  r = ref1;
  try {
    normedRanges.push(Range.sniff(r).normalize(root));
  } catch (error) {
    if (outdatedAnnotations == null) {
      outdatedAnnotations = [];
    }
    outdatedAnnotations.push(annotation.DocumentId);
    return false;
  }
  annotation.quote = [];
  annotation.range = {};
  annotation.highlights = [];
  for (l = 0, len3 = normedRanges.length; l < len3; l++) {
    normed = normedRanges[l];
    annotation.quote.push($.trim(normed.text()));
    annotation.range = normed.serialize(root, '.' + highLightClass);
    $.merge(annotation.highlights, this.highlightRange(normed, null, annotation.DocumentId, annotation.Text));
  }
  annotation.quote = annotation.quote.join(' / ');
  $(annotation.highlights).data('annotation', annotation);
  return annotation;
}

function highlightRange(normedRange, cssClass, documentId, text) {
  var hl, node, white, k, len2, ref1, results;
  if (cssClass == null) {
    cssClass = highLightClass;
  }
  white = /^\s*$/;
  hl = $("<mark class='" + cssClass + "' data-id='" + documentId + "' title='" + annotationTooltip + "'></mark>");
  ref1 = normedRange.textNodes();
  results = [];
  var nodeText = "";
  var textNodesLength = ref1.length;
  if (textNodesLength > 1) {
    $.each(ref1, function (key, value) {
      nodeText = nodeText + value.textContent;
    });
  } else {
    nodeText = ref1[0].textContent;
  }
  for (k = 0, len2 = textNodesLength; k < len2; k++) {
    node = ref1[k];
    if (!white.test(node.nodeValue)) {
      nodeText = nodeText.replace(/[^\x20-\x7E]/gmi, "").replace(/ /g, '');
      text = text.replace(/[^\x20-\x7E]/gmi, "").replace(/ /g, '');
      if (text == "" || nodeText == text) { // text == "" while adding
        results.push($(node).wrapAll(hl).parent().show()[0]);
      } else {
        if (outdatedAnnotations == null) {
          outdatedAnnotations = [];
        }
        outdatedAnnotations.push(documentId);
      }
    }
  }
  window.setTimeout(function () {
    applyEventOnSelection(documentId);
  }, 500);
  return results;
}

function highlightRanges(normedRanges, cssClass) {
  var highlights, r, k, len2;
  if (cssClass == null) {
    cssClass = highLightClass;
  }
  highlights = [];
  for (k = 0, len2 = normedRanges.length; k < len2; k++) {
    r = normedRanges[k];
    $.merge(highlights, highlightRange(r, cssClass));
  }
  return highlights;
}

function convertRangeObjectToLowerCase(annotation) {
  if (annotation.range == undefined && annotation.Range != undefined) {
    annotation.range = {};
    annotation.range =
    {
      start: annotation.Range.Start,
      end: annotation.Range.End,
      startOffset: annotation.Range.StartOffset,
      endOffset: annotation.Range.EndOffset,
    };
  }
  return annotation.range;
}

function openEditAnnotation() {
  $(".popup-icon-text").text(saveHeaderTitle);
  closeProcessedActions();
  closeReadSection();
  openWriteSection();
  openWriteActions();
  addFocusToQuote();
}

function openSaveAnnotationCallback() {
  $("#action-links").hide();
  if (annotationMode == mode.Read) {
    openReadSection();
    openProcessedActions();
    $("#annotation-popup").addClass("open read");
  } else if (annotationMode == mode.Write) {
    closeProcessedActions();
    closeReadSection();
    openWriteSection();
    openWriteActions();
    addFocusToQuote();
  }
}

function openAddAnnotationCallback() {
  $("#action-links").hide();
  openWriteSection();
  openWriteActions();
  addFocusToQuote();
}

function addFocusToQuote() {
  var control = $('#Quote');
  if (control.length > 0) {
    setTimeout(function () { control.focus(); }, 200);
  }
}

function openDeleteAnnotationCallback() {
  closeProcessedActions();
  closeReadSection();
  closeWriteActions();
  closeWriteActions();
  openDeleteSection();
  openDeleteActions();
}

function openReadSection() {
  $("#read-section").addClass("active");
}

function closeReadSection() {
  $("#read-section").removeClass("active");
}

function openWriteSection() {
  $("#write-section").addClass("active");
}

function openDeleteSection() {
  $("#delete-section").addClass("active");
}

function openProcessedActions() {
  $("#processed-actions").addClass("active");
}

function closeProcessedActions() {
  $("#processed-actions").removeClass("active");
}

function openWriteActions() {
  $("#write-actions").addClass("active");
}

function closeWriteActions() {
  $("#write-actions").removeClass("active");
}

function openDeleteActions() {
  $("#delete-actions").addClass("active");
}

function showPopupErrorMessage(message) {
  clearPopupActionMessages();
  $("#popup-error").show();
  $("#popup-error").find("span").html(message);
}

function clearPopupActionMessages() {
  $(".validation-summary-errors").hide();
  $("#popup-error").hide();
}

function showOutdated(documentId, text, quote) {
  outdateText = text;
  outdateQuote = quote;
  if (!isDesktopView()) {
    adjustCrossRefPanel(false);
  }
  openLightBox("outdated-popup", 580, loadOutdatedAnnotationUrl, "", JSON.stringify({ documentId: documentId }), showOutdatedCallback);
}

function showOutdatedCallback() {
  $("#text").text(outdateText);
  $("#quote").text(outdateQuote);
  $("#outdated-popup").addClass("open");
}

function highlightObject(obj) {
  var children;
  if (obj != null && obj.children() != null && obj.children().length > 0) {
    children = obj.children();
    var id = obj.attr("data-id");
    children.attr("data-id", id);
    obj = $("[data-id='" + id + "']");
  }
  if (obj != null) {
    obj.animate({ backgroundColor: '#059C9C' }, 1500, function () {
      obj.animate({ backgroundColor: 'yellow' }, 1500, function () {
        obj.removeAttr("style");
        if (children != null) {
          children.removeAttr("data-id");
        }
      });
    });
  }
}

function addRequestVerificationToken(data) {
  data.__RequestVerificationToken = $('input[name=__RequestVerificationToken]').val();
  return data;
}

function addOfflineAnnotations(documentId, text, quote, range, forDocumentId) {
  var annotations = window.sessionStorage.getItem("OfflineAnnotations") != null ? JSON.parse(window.sessionStorage.getItem("OfflineAnnotations")) : [];
  annotations.push({ DocumentId: documentId, Text: text, Quote: quote, Range: range, ForDocumentId: forDocumentId, IsDeleted: false });
  window.sessionStorage.setItem("OfflineAnnotations", JSON.stringify(annotations));
}

function updateOfflineAnnotations(documentId, quote) {
  var annotations = window.sessionStorage.getItem("OfflineAnnotations") != null ? JSON.parse(window.sessionStorage.getItem("OfflineAnnotations")) : [];
  $.each(annotations, function (annotationKey, annotationValue) {
    if (annotationValue.DocumentId == documentId) {
      annotationValue.Quote = quote;
    }
  });
  window.sessionStorage.setItem("OfflineAnnotations", JSON.stringify(annotations));
}

function deleteOfflineAnnotations(documentId, isSoftDelete) {
  var annotations = window.sessionStorage.getItem("OfflineAnnotations") != null ? JSON.parse(window.sessionStorage.getItem("OfflineAnnotations")) : [];
  if (isSoftDelete) {
    $.each(annotations, function (annotationKey, annotationValue) {
      if (annotationValue.DocumentId == documentId) {
        annotationValue.IsDeleted = true;
      }
    });
  } else {
    annotations = $.grep(annotations, function (annotation) {
      return annotation.DocumentId != documentId;
    });
  }
  window.sessionStorage.setItem("OfflineAnnotations", JSON.stringify(annotations));
}

function getOfflineAnnotations(forDocumentId) {
  var annotations = window.sessionStorage.getItem("OfflineAnnotations") != null ? JSON.parse(window.sessionStorage.getItem("OfflineAnnotations")) : [];
  return $.grep(annotations, function (annotation) {
    return annotation.ForDocumentId == forDocumentId && !annotation.IsDeleted;
  });
}

function updateProcessedAnnotationsAndLoad(onlineAnnotations, forDocumentId, callback) {
  deleteProcessedAnnotations(onlineAnnotations, forDocumentId);
  var offlineAnnotations = null;
  if (isOfflineAnnotationsExist(forDocumentId)) {
    offlineAnnotations = getOfflineAnnotations(forDocumentId);
    if (onlineAnnotations != null && onlineAnnotations.length > 0) {
      var existAnnotations = [];
      $.each(offlineAnnotations, function (currentDocumentAnnotaionKey, currentDocumentAnnotaionValue) {
        $.each(onlineAnnotations, function (onlineAnnotationKey, onlineAnnotationValue) {
          if (onlineAnnotationValue.DocumentId == currentDocumentAnnotaionValue.DocumentId) {
            existAnnotations.push(onlineAnnotationValue.DocumentId);
          }
        });
      });
      if (existAnnotations.length > 0) {
        $.each(existAnnotations, function (key, value) {
          offlineAnnotations = $.grep(offlineAnnotations, function (annotationDocument) {
            return annotationDocument.DocumentId != value;
          });
        });
        window.sessionStorage.setItem("OfflineAnnotations", JSON.stringify(offlineAnnotations));
      }
      window.setTimeout(function () {
        if (callback != null) {
          var offlineList = getOfflineAnnotations(forDocumentId);
          if (offlineList != null && offlineList.length > 0) {
            callback(offlineList, forDocumentId);
          }
        }
      }, 500);
    } else if (callback != null) {
        var offlineAnnotationList = getOfflineAnnotations(forDocumentId);
        if (offlineAnnotationList != null && offlineAnnotationList.length > 0) {
          callback(offlineAnnotationList, forDocumentId);
        }
      }
  }
  window.setTimeout(function () { }, 300);
  return offlineAnnotations;
}

function deleteProcessedAnnotations(onlineAnnotations, forDocumentId) {
  var annotations = window.sessionStorage.getItem("OfflineAnnotations") != null ? JSON.parse(window.sessionStorage.getItem("OfflineAnnotations")) : [];
  if (annotations.length > 0) {
    annotations = $.grep(annotations, function (annotation) {
      return annotation.ForDocumentId == forDocumentId && annotation.IsDeleted;
    });
    if (annotations.length > 0) {
      $.each(annotations, function (key, value) {
        var isExist = false;
        if (onlineAnnotations != null && onlineAnnotations.length > 0) {
          $.each(onlineAnnotations, function (onlineAnnotationKey, onlineAnnotationValue) {
            isExist = onlineAnnotationValue.DocumentId == value.DocumentId;
          });
        }
        if (!isExist) {
          deleteOfflineAnnotations(value.DocumentId, false);
        }
      });
    }
  }
}

function isOfflineAnnotationsExist(forDocumentId) {
  var annotations = window.sessionStorage.getItem("OfflineAnnotations") != null ? JSON.parse(window.sessionStorage.getItem("OfflineAnnotations")) : [];
  annotations = $.grep(annotations, function (annotation) {
    return annotation.ForDocumentId == forDocumentId && !annotation.IsDeleted;
  });
  return annotations != null && annotations.length > 0;
}

function isAnnotationExistOffline(documentId) {
  var annotations = window.sessionStorage.getItem("OfflineAnnotations") != null ? JSON.parse(window.sessionStorage.getItem("OfflineAnnotations")) : [];
  var selectedAnnotation = $.grep(annotations, function (annotation) {
    return annotation.DocumentId == documentId;
  });
  return selectedAnnotation == null || selectedAnnotation.length == 0;
}