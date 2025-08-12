
var count = 0;

 $('.menu-btn').click(function(){
  count += 1;
  if(count % 2 == 0){
    $('.menu_iphone').removeClass('now');
  }else{
    $('.menu_iphone').addClass('now');
  }
});

  // back to top
  if($(window).width()>568){
    if($("#back-to-top").length > 0)
    {
      $(window).scroll(function () 
      {
        var e = $(window).scrollTop();
        if (e > 165) 
        {
          $("#back-to-top").show();
        } 
        else
        {
          $("#back-to-top").hide();
        }
      });
      $("#back-to-top").click(function (){
        $('body,html').animate({scrollTop: 0},1000)
      })
    }
  }

  $(window).scroll(function (){
    var d = $(window).scrollTop();
    if (d > 76) 
    {
      $("#content .content_header").addClass('fixed');
    } 
    else
    {
      $("#content .content_header").removeClass('fixed');
    }
  });

  $('.menu .menu_click').click(function(){
    // $('.menu').css('transform','none');
    count += 1;
    if(count % 2 == 0){
      $('.menu').css('transform','translateX(-284px)');
      $('.menu_click .fa').removeClass('fa-hand-o-left');
      $('.menu_click .fa').addClass('fa-hand-o-right');
    }else{
      $('.menu').css('transform','translateX(0)');
      $('.menu_click .fa').removeClass('fa-hand-o-right');
      $('.menu_click .fa').addClass('fa-hand-o-left');
    }
  });

  var ScreenHeight = $(window).height();
  console.log(ScreenHeight)
  var ScreenWidth = $(window).width();
  var HeaderHeight = $('.header').height();

  var FooterHeight = $('#footer').height();
  
  var ContentHeight = ScreenHeight - (HeaderHeight + FooterHeight) - 1;

  $('#content').css({'min-height':ContentHeight});
  // $('#main_content').css({'min-height':ContentHeight})


