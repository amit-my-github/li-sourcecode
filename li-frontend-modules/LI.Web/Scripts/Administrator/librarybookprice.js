function updateLibraryBookPrice() {
  displayLoader();
  var libraryBookEditPriceViewModel = {
    DocumentId: $("#id").val(),
    Price: $("#price").val(),
    PublishingStatus: $("#status").val()
  };
  $.ajax({
    type: 'POST',
    url: window.updateLibraryBookPriceUrl,
    cache: false,
    data: addRequestVerificationToken({ libraryBookEditPriceViewModel: libraryBookEditPriceViewModel }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        if (result.response.FrontEndActionMessageViewModel !== null) {
          $("#successActionMessageBar").show();
          $("#successActionMessageBar").find("span").html(result.response.FrontEndActionMessageViewModel.Message);
          $("#errorActionMessageBar").hide();
        }
        hideLoader();
        return true;
      } else {
        if (result.response.FrontEndActionMessageViewModel !== null) {
          $("#successActionMessageBar").hide();
          $("#errorActionMessageBar").show();
          $("#errorActionMessageBar").find("span").html(result.response.FrontEndActionMessageViewModel.Message);
        }
        hideLoader();
        return false;
      }
    },
    error: function (xhr, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
      closeLightBox("divUpdateLibraryBookPrice");
      hideLoader();
    }
  });
}