$(document).ready(function () {
  if ($("#request-access").length > 0) {
    $("#request-access").text(window.bookOrderButton);
  }
  $("#request-access").click(function () {
    displayLoader();
    var title = $("#plc-title").text();
    var bibisCode = $("#plc-bibiscode").text();
    openLightBox("book-order", 500, window.parent.loadBookOrderUrl, null, JSON.stringify({ title: title, bibisCode: bibisCode, documentId: window.documentId }));
  });
});