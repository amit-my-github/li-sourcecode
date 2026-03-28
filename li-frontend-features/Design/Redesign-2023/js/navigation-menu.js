$(window).resize(function(){  
    setSidebarMenuBehaviour();
});

$(document).ready(function(){
    $(".sub-btn").click(function () {
        $(this).next(".sub-menu").slideToggle();
        $(this).find(".dropdown").toggleClass("rotate");
      });
})

function setSidebarMenuBehaviour()
{  
  if ($(window).width() > 1024) {
    $(".main-menu").on("mouseenter", function() {
      $("#left-menu").addClass("highlight");
      $(".menu-open").fadeOut("slow");
    });
    
    $(".main-menu").on("mouseleave", function() {
      setTimeout(function() {
        $("#left-menu").removeClass("highlight");
        $(".menu-open").fadeIn("slow");
      }, 300);
    });
  }
}