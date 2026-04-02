var changeText = function (id) {
    item = document.querySelector(id);

    // item.animate(...) returns an Animation (refer to https://developer.mozilla.org/en-US/docs/Web/API/Element/animate)
    let animation = item.animate([
        // keyframes
        { transform: 'translateY(0px)', opacity: '1' },
        { transform: 'translateY(1px)', opacity: '0.9' },
        { transform: 'translateY(4px)', opacity: '0.7' },
        { transform: 'translateY(9px)', opacity: '0.5' },
        { transform: 'translateY(14px)', opacity: '0.3' }

    ], {
        // timing options
        duration: 500,

    });


}