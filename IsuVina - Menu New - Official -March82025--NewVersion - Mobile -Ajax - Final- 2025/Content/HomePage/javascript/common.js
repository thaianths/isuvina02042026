$j=jQuery.noConflict();
$j(function(){
	var id_name;
	$j("#gnbmenu").hover(
		function() {
			$j('.submenu').stop(true,true).delay(200).slideDown(300);
			$j('.bg-submenu').stop(true,true).delay(200).slideDown(300);
			$j(".mainmenu>li").on('mouseover', function () {
				var class_name = $j(this).attr('class');
				var class_num = class_name.substr(5,6)
				$j( ".mainmenu>li" ).each(function(i) {
					if(class_num==i) {
						$j(".mainmenu>li.menu-"+i).find('a').addClass('active')
					} else {
						$j(".mainmenu>li.menu-"+i).find('a').removeClass('active')
					}
				});
			});
			$j(".sec").on('mouseover', function () {
				id_name = $j(this).attr('id');
				var id_num = id_name.substr(4,5)
				$j( ".mainmenu>li" ).each(function(i) {
					if(id_num==i) {
						$j(".mainmenu>li.menu-"+i).find('a').addClass('active')
					} else {
						$j(".mainmenu>li.menu-"+i).find('a').removeClass('active')
					}
				});
			});
			
		},
		function() {
			
			$j( ".mainmenu>li" ).each(function(i) {	
				$j(".mainmenu>li.menu-"+(i+1)).find('a').removeClass('active')
			});
			$j('.submenu').stop(true,true).slideUp(0);
			$j('.bg-submenu').stop(true,true).slideUp(0);
		}
	);
});

$l=jQuery.noConflict();
$l(document).ready(function (){
	
	AOS.init({
		easing: 'ease-in-out',
		duration: 1000,
	
	});

	$l(".view-more").click(function () {
			

		$l('.submn').slideDown(300);
		
		
	});
	
});	



$l(document).click(function() {
	container = $l(".view-more");
	if (!container.is(event.target) &&
		!container.has(event.target).length) {
		$l('.submn').slideUp(300);
	}
});

// window resize


var jqCalled = 0;
function jqueryResize() {
 
	var widthOfScreen = ($l(window).width());

	if(widthOfScreen < 990) {

		$l('#pc-header').css('display','none');
		$l('#mobile-header').css('display','block');

		//console.log('스크린사이즈 작을때 : '+ widthOfScreen )
	} else {
		$l('#mobile-header').css('display','none');
		$l('#pc-header').css('display','block');
		//console.log('스크린사이즈 클때 : '+ widthOfScreen )
	}
	
	
}

$l(window).on('resize', jqueryResize);



//Native Javascript solution
var jsCalled = 0;
function jsResize() {
    //document.getElementById('#containers').innerHTML = ++jsCalled;
    //document.getElementById('heightSpan-js').innerHTML = window.innerHeight;
   // document.getElementById('#containers').innerHTML = window.innerWidth;
}

window.onresize = jsResize;

// set initial values

jqueryResize();
jsResize();


var prevScrollpos = window.pageYOffset;
window.onscroll = function() {
  var currentScrollPos = window.pageYOffset;
  if (prevScrollpos > currentScrollPos) {
    //document.getElementById("mobile-header").style.top = "0";
  } else {
    //document.getElementById("mobile-header").style.top = "-74px";
  }
  prevScrollpos = currentScrollPos;
}

$o=jQuery.noConflict();
$o(document).ready(function(){
	var langKo = $o('.header-lang-new .lang-ko');
	var langEn = $o('.header-lang-new .lang-en');
	$o('.header-lang-new button').on('click',function(){
		$o('.header-lang-new').addClass('on');
	})
	$o('.header-lang-new a').on('click',function(){
		var nextItem = $o(this).siblings('a');
		$o(nextItem).insertAfter(this);
		$o(this).addClass('on');
		$o(this).siblings().removeClass('on');
		$o('.header-lang-new').removeClass('on');
	});
	$o('body').on("click", function (e) {
		if($o('.header-lang-new').hasClass('on')){
			if(!$o('.header-lang-new').has(e.target).length) {
				$o('.header-lang-new').removeClass('on');
			}  
			}
	});
});

// 모바일 헤더 스크롤
$o=jQuery.noConflict();
$o(window).scroll(function(){
    // 현재 스크롤바의 위치값을 저장하는 변수 sct를 만듬.
    var sct = $o(window).scrollTop();
    /*
    스크롤 위치에 맞춰 헤더모양 바꾸기
    만약 현재 스크롤 위치값이 150px이상이면 #header에 fix클래스 추가하기
    */
    if(sct >= 100) {
        $o("#mobile-header").addClass("fix");
    } else {
        $o("#mobile-header").removeClass("fix");
    }
}); // 스크롤 이벤트 끝

