var orderItemsVM = {
    selectedOrder: ko.observable(),
    setUrl: function (documentId) {
        var url = "#";
        if (documentId !== "") {
            url = getSourcePermaLink(documentId);
        }
        return url;
    },
    orderItems: function () {
        hideValidationSummary();
        clearActionMessages();
        displayLoader();
        function onSuccess(result) {
            if (result != null && result.OrderInformation != null ) {
                var arr = [];
                for (var i = 0, len = result.OrderInformation.OrderItems.length; i < len; i++) {
                    arr.push(new OrderItem(result.OrderInformation.OrderItems[i].Authors, result.OrderInformation.OrderItems[i].Publisher, result.OrderInformation.OrderItems[i].ProductId, result.OrderInformation.OrderItems[i].ProductName, result.OrderInformation.OrderItems[i].ActualPrice, result.OrderInformation.OrderItems[i].FormattedActualPrice,
                        result.OrderInformation.OrderItems[i].DocumentId, result.OrderInformation.OrderItems[i].RegularPrice, result.OrderInformation.OrderItems[i].FormattedRegularPrice, result.OrderInformation.OrderItems[i].HasDiscount));
                }
                orderItemsVM.selectedOrder(new Order(result.OrderInformation.FormattedOrderTotal,
                    result.OrderInformation.OrderDate,
                    result.OrderInformation.Status,
                    result.OrderInformation.CustomerOrderReference,
                    result.OrderInformation.OrderTotal,
                    result.OrderInformation.OrderCurrency,
                    arr, result.OrderInformation.PaymentProviderName,result.OrderStatus, result.OrderInformation.Discount, result.OrderInformation.FormattedDiscount));
            } 
        }
        function onFailed(xhr) {
            $("#top-content").show();
            $("#page-content").show();
            resetMultiSelectDummyDiv();
            hideValidationSummary();
            if (!sessionTimeOutErrorHandler(xhr)) {
                displayValidationSummary(getApplicationErrorMessage(xhr));
            }
        }
        function onComplete() {
            hideLoader();
            adjustTop();
            $("#divSelection").show();
        }
        ajaxRequest("post", window.getOrderItemsUrl, ko.toJSON({ orderId: window.request.OrderId }))
            .done(onSuccess)
            .fail(onFailed)
            .complete(onComplete);
    },
    closeAllLightBox: function () {
        $(".popup").remove();
        $("#fade").hide();
    }
};

function OrderItem(authors, publisher, productId, productName, actualPrice, formattedActualPrice, documentId, regularPrice, formattedRegularPrice, hasDiscount) {
    this.Authors = authors;
    this.Publisher = publisher;
    this.ProductId = productId;
    this.ProductName = productName;
    this.ActualPrice = actualPrice;
    this.FormattedActualPrice = formattedActualPrice;
    this.DocumentId = documentId;
    this.RegularPrice = regularPrice;
    this.FormattedRegularPrice = formattedRegularPrice;
    this.HasDiscount = hasDiscount;
}

function Order(formattedOrderTotal, orderDate, status, customerOrderReference, orderTotal, orderCurrency, items, paymentProviderName, ordersStatus, discount, formattedDiscount) {
    this.FormattedOrderTotal = formattedOrderTotal;
    this.OrderDate = orderDate;
    this.Status = status;
    this.CustomerOrderReference = customerOrderReference;
    this.OrderTotal = orderTotal;
    this.OrderCurrency = orderCurrency;
    this.OrderItems = ko.observableArray(items);
    this.ItemsCounts = items.length;
    this.PaymentProviderName = paymentProviderName;
    this.OrdersStatus = ordersStatus;
    this.Discount = discount;
    this.FormattedDiscount = formattedDiscount;
}



function adjustTop() {
    var wH = $(window).height();
    var lH = $("#divSelection").height();
    var scrollTop = $(window).scrollTop();
    var lTop = $(window).scrollTop();
    if (wH >= lH) {
        lTop = ($(window).height() / 2 - $("#divSelection").height() / 2 + scrollTop);
        $("#divSelection").css("top", lTop);
    }
    else if (wH < scrollTop) {
        lTop = scrollTop;
        $("#divSelection").css("top", lTop);
    }

}







