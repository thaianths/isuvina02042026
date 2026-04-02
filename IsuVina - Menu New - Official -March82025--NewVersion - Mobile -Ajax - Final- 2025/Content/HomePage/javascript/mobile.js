$u=jQuery.noConflict();
$u(".btn-top").click(function(){
	event.preventDefault();
	$u("html, body").animate({
		scrollTop:0
	},"slow");

});



$u(document).ready(function(){
	
	$u('.open-menu').click(function(){
		
			$u('.layer-mask').fadeIn(100);
			
			$u('.gnb-wrapper').animate({right: 0}, 400 );
			$u('.gnb-wrapper').css({'width': '70%'});
			
		
		
		
	});
	
	
	$u('.close-menu').click(function(){
		
		$u('.gnb-wrapper').animate({right:'-200%'}, 100, function(){
				
			$u('.layer-mask').fadeOut(300);	
			
			
		});
		
	});
	
	
	$u('.layer-mask').on('click', function(){
		
		$u('.gnb-wrapper').animate({right:'-200%'}, 100, function(){
				
			$u('.layer-mask').fadeOut(300);	
			
			
		});
		
	});

	
	
})





$u(window).resize(function(){
	
	if($u(window).width() > 990) {
		//$u('.layer-mask').trigger('click');
	}
});

$u(document).ready(function(){
	var headerHeight = $u('.header').height(), navShow = false;
	//sub menu animation
	is_open_sub_menu = -1;
	$u('.mnb .m-gnb .gnb_box li a').click(function(){
		if($u('.open-menu').css('display') != 'none'){
			if($u(this).parent('li').hasClass('has_children')){
				if(is_open_sub_menu == -1){
					$u('.mnb .m-gnb .gnb_box li .gnb_sub').slideUp();
					$u('.mnb .m-gnb .gnb_box li .gnb_sub').removeClass('opens');
					$u(this).parent('li').children('ul').slideDown();
					$u(this).parent().addClass('opens');
					$u(this).parent().addClass('selected');
				
					is_open_sub_menu =  $u(this).parent('li').index();
					
					
				}else{
					//close all item opening
					$u('.mnb .m-gnb .gnb_box li .gnb_sub').slideUp();
					$u('.mnb .m-gnb .gnb_box li').removeClass('opens');
					$u('.mnb .m-gnb .gnb_box li').removeClass('selected');
					console.log('aaaa');
					
					if(is_open_sub_menu == $u(this).parent('li').index()){
						is_open_sub_menu = -1;
					}else{
						$u(this).parent('li').children('ul').slideDown();
						$u(this).parent().addClass('opens');
						$u(this).parent().addClass('selected');
						is_open_sub_menu =  $u(this).parent('li').index();

					}
					
					
				}
				return false;
			}else{
				return true;
			}
		}
		
	});

	/*
	$u('.open-menu').click(function(){
		
		//close all item opening
		//$u('.mnb ul li ul').slideUp();
		if(navShow == false){
			navShow = true;
			//$u('.mnb').slideDown();
			//$u(this).css('background-position', 'bottom');
			$u('.open-menu').addClass('open');
			//$u('.mobile-bg').fadeIn(200);
			
		}else{
			navShow = false;
			//$u('.mnb').slideUp();
			//$u(this).css('background-position', 'top');
			$u('.open-menu').removeClass('open');
			$u('.mnb ul li').removeClass('opens');
			$u('.mnb ul li').removeClass('selected');
			//$u('.mobile-bg').fadeOut(200);
			
		}
	});*/
});

/*
$u(document).ready(function(){
	
		if($u('.m-lang a.eng').hasClass('active')){
			$u('.m-location a.en').css('display') != 'block';
		}else{
			$u('.m-location a.ko').css('display') != 'block';
		}
});
*/

/*m-lang tab*/
$u(document).ready(function(){
	$u(".m-lang a").click(function(){
		var i = $u(this).index();
		$u(".m-lang a").removeClass("active");
		$u(this).addClass("active");
		$u(".m-gnb .gnb_box").removeClass("view");
		$u(".m-gnb .gnb_box").eq(i).addClass("view");
		return false;
	});
});

$u(document).ready(function(){
	
		if($u('.m-lang a.eng').hasClass('active')){
			$u('.m-location a').removeClass('dis_bl');
			$u('.m-location a.en').addClass('dis_bl');
		}else{
			$u('.m-location a').removeClass('dis_bl');
			$u('.m-location a.ko').addClass('dis_bl');
		}
});
$u(document).ready(function(){
	
		$u('.m-lang a.eng').click(function(){
			$u('.m-location a').removeClass('dis_bl');
			$u('.m-location a.en').addClass('dis_bl');
		});
		$u('.m-lang a.kor').click(function(){
			$u('.m-location a').removeClass('dis_bl');
			$u('.m-location a.ko').addClass('dis_bl');
		});
});

