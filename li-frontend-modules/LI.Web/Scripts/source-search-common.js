function removeBookmark(bookmarkId) {
  $("#row_" + bookmarkId).remove();
}

function removeSelectedBookmark(bookmarkId) {
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.removeBookmarksPageUrl,
    data: addRequestVerificationToken({ bookmarkId: bookmarkId }),
    dataType: 'json',
    success: function () {
      removeBookmark(bookmarkId);
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}