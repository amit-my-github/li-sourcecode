$(document).ready(function () {
    $(".on-click-hide").show();
    $(".on-click-show").hide();
    $(".on-btn-click").click(function () {
      $(".on-click-hide").hide();
      $(".on-click-show").show();
    });
    $(".on-back").click(function () {
      $(".on-click-hide").show();
      $(".on-click-show").hide();
    });
  });