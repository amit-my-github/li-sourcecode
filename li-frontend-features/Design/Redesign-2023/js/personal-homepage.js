$(document).ready(function () {    
    setOffCanvasPosition();   
    setSidebarMenuBehaviour(); 
      
    $('#search-result').hide();
    $('#naslagwerken-result').hide();
    $('#brontype-result').hide();
    $('#uitgever-result').hide();
    $('#rechtsgebied-result').hide();
    
  
    $('.search-icon').click(function () {
      $('#back-to-main').hide();
      $('#search-result').show();
    });
  
    $('.back-to-search').click(function () {
      $('#back-to-main').show();
      $('#search-result').hide(); 
      $('#naslagwerken-result').hide();
      $('#brontype-result').hide();
      $('#uitgever-result').hide();
      $('#rechtsgebied-result').hide();
    });
  
    $('.on-click-naslagwerken').click(function () {
      $('#naslagwerken-result').show();
      $('#search-result').hide();
      $('#back-to-main').hide();
      $('#brontype-result').hide();
      $('#uitgever-result').hide();
      $('#rechtsgebied-result').hide();
    });
  
    $('.on-click-brontype').click(function () {
      $('#naslagwerken-result').hide();
      $('#search-result').hide();
      $('#back-to-main').hide();
      $('#brontype-result').show();
      $('#uitgever-result').hide();
      $('#rechtsgebied-result').hide();
    });
  
    $('.on-click-uitgever').click(function () {
      $('#naslagwerken-result').hide();
      $('#search-result').hide();
      $('#back-to-main').hide();
      $('#brontype-result').hide();
      $('#uitgever-result').show();
      $('#rechtsgebied-result').hide();
    });
  
    $('.on-click-rechtsgebied').click(function () {
      $('#naslagwerken-result').hide();
      $('#search-result').hide();
      $('#back-to-main').hide();
      $('#brontype-result').hide();
      $('#uitgever-result').hide();
      $('#rechtsgebied-result').show();
    });
  });
  
  function switchColumnView() {
    $("#user-widgets").toggleClass("row-cols-md-3").toggleClass("row-cols-md-2");
  }

  function closeCreatePassword() {
    $("#create-password").fadeOut();
  }