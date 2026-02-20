$(document).ready(function () {
    $("#filterToggle").on("click", function () {

        if ($("#filterToggle").find('span').hasClass("listing-filter-active-aqua")) {

            $("#filterwidth").hide(500);
            $("#FiltersTab").hide(500);
            $(".auto-width-wrapper").css({ "width": "100%", "transition": "2s" });
            $("#filterToggle").css("margin-left", "20px");
            $("#filterToggle").find('span').removeClass("listing-filter-active-aqua");
        } else {
            $("#filterwidth").show(500);
            $("#FiltersTab").show(500);
            $(".auto-width-wrapper").css({ "width": "76%", "transition": "1s" });
            $("#filterToggle").css("margin-left", "305px");
            $("#filterToggle").find('span').addClass("listing-filter-active-aqua");
        }
    });
});