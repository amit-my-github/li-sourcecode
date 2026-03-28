var printPath;
var printTree;
var applicationErrorMessage = "Er is een fout in de applicatie. Probeer het opnieuw.";
var isPrintContentLoding = false;

var printContentLocking = {
  lock: function () {
    isPrintContentLoding = true;
  },
  unlock: function () {
    isPrintContentLoding = false;
  },
  status: function () {
    return isPrintContentLoding;
  }
};

function loadToc() {
  if (window.selectedPrintOption == printType.Normal) {
    $("#pdf-Generator").hide();
  } else {
    $("#openDocumentsPopup").hide();
  }
  printPath = "";
  createTocSection();
  initializeToc(true);
}

function createTocSection() {
  if (window.isLawBrowser) {
    $('#print-tree-box').html("<div id='toc-title' style='display:none;'></div><div id='toc-tree' class='lpTree'></div>");
  } else {
    $('#print-tree-box').html("<div class='tocHeaderTitle'><h3>Inhoudsopgave</h3></div><div id='toc-title' class='tocheader' style='display:none;'></div><div id='toc-tree' class='lpTree'></div>");
  }
}

function getPrintPathAndSource(setPath) {
  var docId = getMainDocumentId();
  if (docId != null && setPath) {
    window.documentsource = null;
    $.ajax({
      url: resourcesBaseURL + 'GetTreePath?sfx=' + encodeURIComponent(docId),
      async: false,
      dataType: 'json',
      success: function (data) {
        var pathElm;
        if (data.error == null) {
          if (data.paths.length > 1) {
            data.paths = getUniquePaths(data.paths);
          }
          for (var i = 0; i < data.paths.length; i++) {
            for (var j = 0; j < data.paths[i].path.length; j++) {
              data.paths[i].path[j] = "p_" + data.paths[i].path[j];
            }
          }
          if (data.paths.length > 1) {
            var displayCodes = [];
            for (pathElm in data.paths) {
              displayCodes.push($.trim(data.paths[pathElm].publicationTitle.displayCode));
            }
            $.ajax({
              url: resourcesBaseURL + "CheckPublicationTitleAccess",
              async: false,
              type: "POST",
              data: JSON.stringify({
                "DisplayCode": displayCodes
              }),
              dataType: "json",
              contentType: "application/json; charset=utf-8",
              success: function (result) {
                if (result != null) {
                  var sources = new Object();
                  var sourceIds = new Object();
                  for (pathElm in data.paths) {
                    if (typeof (data.paths[pathElm].publicationTitle) !== "undefined") {
                      sourceIds[data.paths[pathElm].publicationTitle.displayCode] = data.paths[pathElm].source;
                    }
                  }
                  var resultElm;
                  for (resultElm in result.d) {
                    for (pathElm in data.paths) {
                      if (typeof (data.paths[pathElm].publicationTitle) !== "undefined" && $.trim(data.paths[pathElm].publicationTitle.displayCode) === $.trim(result.d[resultElm])) {
                        sources[data.paths[pathElm].publicationTitle.displayCode] = data.paths[pathElm].path;
                        break;
                      }
                    }
                  }
                  createPrintSourceSelect(sources, sourceIds);
                }
              }
            })
              .error(function () {
                var sources = new Object();
                var sourceIds = new Object();
                for (pathElm in data.paths) {
                  if (typeof (data.paths[pathElm].publicationTitle) !== "undefined") {
                    sourceIds[data.paths[pathElm].publicationTitle.displayCode] = data.paths[pathElm].source;
                  }
                }
                for (pathElm in data.paths) {
                  if (typeof (sources[data.paths[pathElm].source]) == 'undefined') {
                    sources[data.paths[pathElm].source] = data.paths[pathElm].path;
                  }
                }
                createPrintSourceSelect(sources, sourceIds);
                /*Destroy the existing jstree*/
                if (typeof (tree) != 'undefined') {
                  $('#toc-tree').empty();
                  printTree = null;
                }
              });
          } else {
            printPath = data.paths[0].path;
            if (window.isLawBrowser && printPath.length == 1 && printPath[0] == "p_0") {
              printPath = ['p_0', 'p_0/0'];
            }
            if (window.isLawBrowser) {
              window.documentsource = data.paths[0].source;
            }
            else {
              if (typeof (data.paths[0].publicationTitle) !== 'undefined') {
                window.documentsource = data.paths[0].publicationTitle.displayCode;
              }
              if (typeof (data.paths[0].source) !== 'undefined') {
                window.source = data.paths[0].source;
              }

            }
            if ($('#toc-select')) {
              //remove element before add if already exist
              $('#toc-select').remove();
            }
          }
        }
      },
      error: function () {
        var sources = new Object();
        createPrintSourceSelect(sources);
        /*Destroy the existing jstree*/
        if (typeof (tree) != 'undefined') {
          $('#toc-tree').empty();
          window.tree = null;
        }        
      }
    });

  } else {
    window.documentsource = getTreeSource();
    var requestUrl = resourcesBaseURL + "GetTreeRoot?sourceName=" + encodeURIComponent(documentsource);
    $.ajax({
      type: "GET",
      url: requestUrl,
      cache: false,
      async: false,
      dataType: "json",
      success: function (result) {
        if (result.error == null) {
          if (result && result.paths.length > 0 && result.paths[0].source !== null) {
            window.source = result.paths[0].source;
          }
        } else if (result.errorId != null) {
          showErrorMessage(result.errorId);
        }
      },
      error: function () {
        showErrorMessage("");
      }
    });
    printPath = ['p_0', 'p_0/0'];
  }
}

function createPrintSourceSelect(sources, sourceIds) {
  var cnt = 0;
  var defaultSource;
  var tocPrintSelect = '<div id="toc-select"><h3>Toon inhoud voor:</h3><ul>';
  for (var src in sources) {
    if (++cnt == 1) {
      window.source = sourceIds[src];
      window.documentsource = src;
      defaultSource = src;
    } else {
      window.documentsource = '__SELECT__';
    }
    tocPrintSelect += '<li>';
    tocPrintSelect += '<input type="radio" name="source-1" onclick="openPrintTree(\''
      + sourceIds[src] + "', '" + src + '\', \'' + sources[src] + '\', true)" id="ts__' + cnt
      + '"> &nbsp; ';
    tocPrintSelect += '<label for="ts_' + cnt + '">' + src + '</label>';
    tocPrintSelect += '</li>';
  }
  tocPrintSelect += '</ul></div>';
  if (cnt == 1) {
    printPath = sources[documentsource];
  } else {
    $('#tocArea').show();
    $('#pnlContentArea').trigger('undock');
    if ($('#toc-select')) {
      //remove element before add if already exist
      $('#toc-select').remove();
    }
    $(tocPrintSelect).insertBefore('#toc-tree');
    if (defaultSource != null) {
      //Open one TOC by default when multiple TOCs are available 
      $("#ts__1").prop("checked", true);
      openPrintTree(window.source, defaultSource, sources[defaultSource], true);
    }
  }
}

function initializeToc(setPath) {
  getPrintPathAndSource(setPath);
  if (typeof (documentsource) != 'undefined' && documentsource != null && documentsource != "") {
    if (documentsource != '__SELECT__') {
      openPrintTree(source, documentsource, printPath, setPath);
    }
  }
}

function openPrintTree(srcId, src, pth, setPath) {
  window.source = srcId;
  window.documentsource = src;
  if (!jQuery.isArray(pth)) {
    printPath = pth.split(",");
  }
  else {
    printPath = pth;
  }
  if (window.isLawBrowser) {
    $('#toc-title').hide();
  }
  else {
    document.title = documentsource;
    $('#toc-title').show();
    $('#toc-title')[0].innerHTML = documentsource;
  }
  initializePrintTree(setPath);
  window.currentSource = documentsource;
}

function initializePrintTree(setPath) {
  cleanupPrintData();
  if (typeof (tree) != 'undefined') {
    $('#toc-tree').empty();
    $('#toc-tree').jstree("destroy");
  }

  printTree = $("#toc-tree").jstree(
    {
      "json_data":
      {
        "ajax":
        {
          "type": 'GET',
          "dataType": "json",
          "url": resourcesBaseURL + "GetTreeNode",
          "data": function (n) {
            var sourceValue = window.isLawBrowser ? documentsource : source;
            return { "sfx": n.attr ? sourceValue + "/" + n.attr("id") : sourceValue };
          },
          "success": function (newData) {
            if (newData.error == null) {
              if (newData[0].source == null) {
                return newData;
              }
            }
          },
          "error": function () {
            $('#toc-tree').empty();
          }
        },
        "nodeTextMaxLength": lpNodeTextMaxLength
      },
      "checkbox": {
        "keep_selected_style": false
      },
      "ui":
      {
        "select_multiple_modifier": "alt"
      },
      "plugins": ["themes", "json_data", "ui", "checkbox"],
      "themes":
      {
        "theme": userTheme,
        "dots": true,
        "icons": true
      },
    })
    .bind("loaded.jstree",
      function (event, data) {
        var selectedId = $("#tocTree .jstree-clicked").parent().attr("id");
        if (selectedId != null && selectedId.length > 0 && selectedId != '0/0') {
          var parentNode = $("li[id='" + selectedId + "' ]", $("#tocTree"));
          setPrintPath($(parentNode));
        }
        window.setTimeout(function () { loadPrintData(setPath); }, 500);
        $("li[id='p_0'] .jstree-icon", $("#toc-tree")).first().hide();
        $("li[id='p_0'] .jstree-icon", $("#toc-tree")).first().next().hide();
        if (window.isLawBrowser) {
          var topNode = $("li[id='p_0/0'] .jstree-icon", $("#toc-tree"));
          if (topNode.length > 0) {
            topNode.first().hide();
            topNode.first().next().hide();
          }
          $("#toc-tree").addClass("lb");
          $("#toc-tree").find("li:last-child").addClass("lb");
        }
      }
    )
    .bind('check_node.jstree', function (e, data) {
      var id = "";
      if (data != null && data.rslt != null && typeof (data.rslt.obj[0].attributes["id"]) === 'object') {
        id = data.rslt.obj[0].attributes["id"].value.toString();
      }
      else if (data != null && data.rslt != null && typeof (data.rslt.obj[0].attributes["id"]) === 'string') {
        id = data.rslt.obj[0].attributes["id"];
      }
      var node = $("[id='" + id + "']", "#toc-tree");
      $("#toc-tree").jstree("select_node", node);
      window.setTimeout(function () { selectAllChildren(node); }, 500);
    })
    .bind("select_node.jstree",
      function (e, data) {
        var node = $(e.target).closest("li");
        $("#toc-tree").jstree("toggle_node", node[0]);
      }
    );
}

function setPrintPath(node) {
  var grandParent = node;
  var parentNode = node.parent().parent();
  if (parentNode != null && parentNode.hasClass("jstree-open") && !parentNode.hasClass("jstree-last")) {
    insertToPrintPath("p_" + grandParent.attr("id"));
    grandParent = setPrintPath(parentNode);
  } else {
    insertToPrintPath("p_" + grandParent.attr("id"));
  }
  return grandParent;
}

function insertToPrintPath(id) {
  if (printPath.length > 2) {
    printPath.splice(2, 0, id);
  } else {
    printPath.push(id);
  }
}



function selectAllChildren(node) {
  var tree = $.jstree._reference("#toc-tree");
  var children = tree._get_children(node[0]);
  $.each(children, function () {
    openChild($(this));
  }
  );
}

function openChild(node) {
  var noOfChildren = parseInt(node.attr('children'));
  if (noOfChildren > 0) {
    $.jstree._reference("#toc-tree").open_node(node, function () {
      var chtree = $.jstree._reference("#toc-tree");
      var aachildren = chtree._get_children(node);
      $.each(aachildren, function () {
        openChild($(this));
      });
    }, false);
  }

  return false;
}

function loadPrintData(setPath) {
  var tree = $.jstree._reference("#toc-tree");
  var children = tree._get_children($("#p_0"));
  $.each(children, function () {
    var item = $(this).attr('id');
    if (contains(printPath, item)) {
      if (setPath) {
        openPrintChild($(this));
      }
      else {
        openPrintNode($(this));
      }
    }
  }
  );
  return false;
}

function openPrintChild(node) {
  var noOfChildren = parseInt(node.attr('children'));
  if (noOfChildren > 0) {
    $.jstree._reference("#toc-tree").open_node(node, function () {
      var chtree = $.jstree._reference("#toc-tree");
      var aachildren = chtree._get_children(node);
      var isAnyChildOpened = false;
      $.each(aachildren, function () {
        var item = $(this).attr('id');
        if (contains(printPath, item)) {
          openPrintChild($(this));
          isAnyChildOpened = true;
        }
      });
      if (!isAnyChildOpened) {
        var nodeLink = $('a', $(node));
        if (nodeLink.length > 0 && !nodeLink.first().hasClass('jstree-clicked')) {
          nodeLink.first().addClass('jstree-clicked c-primary');
          window.setTimeout(function () {
            var selectedId = $("#tocTree .jstree-clicked").parent().attr("id");
            if (selectedId != null && selectedId.length > 0 && selectedId != '0/0') {
              var parentNode = $("li[id='p_" + selectedId + "' ]", $("#toc-tree"));
              if (parentNode.length > 0) {
                parentNode.removeClass('jstree-unchecked').addClass('jstree-checked');
                parentNode.children("ul").children("li").removeClass('jstree-unchecked').addClass('jstree-checked');
              }
            }
          }, 500);
        }
        window.setTimeout(function () { setTreeFocus(node); }, 600);
      }

    }, false);
  }
  else {
    window.setTimeout(function () { setTreeFocus(node); }, 600);
    $("#toc-tree").jstree("select_node", node);
    if ($(node).parent()) {
      $(node).parent().show();
    }
    var selectedNodeId = $("#tocTree .jstree-clicked").parent().attr("id");
    var parentTopNode = $("li[id='p_" + selectedNodeId + "' ]", $("#toc-tree"));
    if (parentTopNode.length > 0 && selectedNodeId !== "0/0") {
      parentTopNode.removeClass('jstree-unchecked').addClass('jstree-checked');
    }
  }
  return false;
}

function openPrintNode(node) {
  $.jstree._reference("#toc-tree").open_node(node);
  return false;
}

function printDocuments() {
  clearActionMessages();
  var cacheDocumentContainer = $('#selected-documents');
  var checkedDocuments = function (remainingDoc) {
    if (remainingDoc.length > 0) {
      displayLoader();
      var documentId = $(remainingDoc[0]).attr("documentid");
      if (documentId != null) {
        if (!printContentLocking.status()) {
          printContentLocking.lock();
          $.ajax({
            url: resourcesBaseURL + "documents/" + documentId + "?" + getDocOpenParam(),
            async: true,
            cache: false,
            dataType: 'html',
            success: function (data) {
              if (data != null && data.error == null) {
                $('#print-tree-box').hide();
                $('.popup-button').hide();
                cacheDocumentContainer.show();
                cacheDocumentContainer.append(data);
              }
            },
            complete: function () {
              printContentLocking.unlock();
              remainingDoc = remainingDoc.slice(1);
              checkedDocuments(remainingDoc);
            }
          });
        } else {
          checkedDocuments(remainingDoc);
        }
      } else {
        remainingDoc = remainingDoc.slice(1);
        checkedDocuments(remainingDoc);
      }
    } else {
      hideLoader();
      if (cacheDocumentContainer.length > 0) {
        printTreeDocuments();
      }
    }
  }
  var selectedDocuments = $("#toc-tree .jstree-checked, #toc-tree .jstree-undetermined").not(".jstree-last.jstree-open").toArray();
  if (selectedDocuments.length === 0) {
    displayErrorMessage(window.noNodeSelectedMessage);
    $(window).scrollTop();
  }
  else if (selectedDocuments.length > window.maxExportOrPrintDocSize) {
    displayErrorMessage(window.maxDocumentPrintWarningMessage);
    $(window).scrollTop();    
  } else {
    checkedDocuments(selectedDocuments);
  }
}



function printTreeDocuments() {
  var pageHeader;
  var lawName;
  if (window.isLawBrowser) {
    var logoImgPath = websiteBaseUrl + logoImageName;
    pageHeader = '<img alt="" width="247px" height="26px" src="' + logoImgPath + '">';
    lawName = getDocumentHeaderDetails();
    if (lawName !== '') {
      pageHeader = pageHeader + '<br/><br/>' + lawName;
    }
    pageHeader = '<div style="padding:0 13px">' + pageHeader + '<br/><br/></div>';
  } else {
    pageHeader = "<h2><label>" + getDocumentHeaderDetails() + "</label></h2><br/><br/>";
  }
  applyFontAndHeight(localStorage.getItem(fontsizeOption), $("#selected-documents"));
  $("#selected-documents").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    removeInline: false,
    prefixHtml: "",
    suffixHtml: "",
    header: pageHeader,
    footer: null,
    lawName: getDocumentHeaderDetails()
  });
  hideLoader();
  window.setTimeout(function () { closeAllLightBox(); }, 1000);
}

function displayErrorMessage(message) {
  clearActionMessages();
  $("#errorActionMessageBar").show();
  $("#errorActionMessageBar").find("span").html(message);
}

function clearActionMessages() {
  $("#errorActionMessageBar").hide();
}

function addRequestVerificationToken(data) {
  data.__RequestVerificationToken = $('input[name=__RequestVerificationToken]').val();
  return data;
}

function cleanupPrintData() {
  ContentLocking.unlock();
  window.bottomNeighborsData = null;
  window.upNeighborsData = null;
  window.upNeighborsDataID = null;
  window.bottomNeighborsDataID = null;
  $(getMiddleScrollElement()).infiniteScroll('reset');
}