var TestStatusPage = 0;
var AppearOnPage = 0;
var endDate = "";
var testid = 0;
var _allTestLoaded = false;
var DateFormatStart = "";
var DateFormatEnd = "";


function showLoadingMsg(text) {
    $("#loadingBox").html(text);
    $("#loadingBox").show();
}

function hideLoadingMsg(text) {
    $("#loadingBox").html(text);
    setTimeout(function () { $("#loadingBox").hide(); }, 1000)    //if timespan if need some stop before loadingBox dissappears
}

$(document).ready(function () {

    $("#startDateSelection").on("blur", function () {
        $(this).removeClass("error-border");
        $("#customDateFromHelperMsg").hide();
    })

    toastr.remove();
    toastr.info("Loading...");
    $('.popovers').popover({
        html: true
    });

    
    
    $("#startDateSelection").on("dp.change", function (e) {
        
        var selectdate = $("#startDateSelection").val();

        if (selectdate != "") {
            var newdate = new Date(selectdate);
            newdate.setDate(newdate.getDate() + 90);
            var datetime = newdate.toString();
            var test = datetime.replace('00:00:00', '23:59:59')
            var nd = new Date(new Date(formatDateTimeString(test )).getTime());
            $('#endDateSelection').data("DateTimePicker").minDate(e.date);
            $('#endDateSelection').data("DateTimePicker").maxDate(nd);
        }
    });
    
    $("#endDateSelection").on("dp.change", function (e) {
        
        var selectdate = $("#endDateSelection").val();
        var newdate = new Date(selectdate);
        newdate.setDate(newdate.getDate() - 90);
        var nd = new Date(new Date(formatDateTimeString(newdate)).getTime());
        $('#startDateSelection').data("DateTimePicker").minDate(nd);
        $('#startDateSelection').data("DateTimePicker").maxDate(e.date);

    });

    isFromAppearedOnSorting = false;

    $("#testId").select2({});

    $("#testId").on('select2:opening', function (e) {
        
        if (!_allTestLoaded) {
            e.preventDefault();
            $('#testId').html('<option value="-1">Loading...</>');
            LoadAllTest();
        }

    });

   
    $("#asformSubmit").on("click", function (e) {

        //try {
        //    mixpanel.track('live data filter apply button', {
        //        'page name': document.title,
        //        'url': window.location.pathname,
        //        'page type': 'live data',
        //    });
        //}
        //catch (e) {
        //}

        if ($("#appearedOnFilter").val() == "-1") {
            if ($("#startDateSelection").val() == "") {
                $("#startDateSelection").addClass("error-border");
                $("#customDateFromHelperMsg").show();
                $("#customDateFromHelperMsg").html('This field is required');
                return;
            }
        } else {
            $("#startDateSelection").removeClass("error-border");
            $("#customDateFromHelperMsg").hide();
        }

        if ($("#appearedOnFilter").val() == "-1") {

            startDate = $("#startDateSelection").val();
            endDate = $("#endDateSelection").val();

            //---------condition for empty end date ---------
            if (startDate != "" && endDate == "") {

                var newdate = new Date(startDate);
                newdate.setDate(newdate.getDate() + 90);
                var datetime = new Date(formatDateTimeString(newdate)).getTime();
                var tt = new Date().getTime();
                if (datetime > new Date().getTime()) {
                    endDate = formatDateTimeString(new Date());
                }
                else {
                    endDate = formatDateTimeString(new Date(datetime))
                }

                //---------Code for set value to end date selector in its format---------
                var year = parseInt(new Date(endDate).getFullYear().toString().replace('-', ''));
                var day = new Date(endDate).getDate();
                var month = new Date(endDate).getMonth();
                var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                var thisMonth = months[month];
                var today = (day + '-' + thisMonth + '-' + year)
                $("#endDateSelection").val(today);

                //---------Code for selection restriction---------
                var selectdate = today;
                var newdate = new Date(selectdate);
                newdate.setDate(newdate.getDate() - 90);
                var nd = new Date(newdate);
                $('#startDateSelection').data("DateTimePicker").minDate(nd);
                var newdate1 = new Date(selectdate);
                newdate1.setDate(newdate1.getDate());
                var nd1 = new Date(newdate1);
                $('#startDateSelection').data("DateTimePicker").maxDate(nd1);
            }

            //---------if start date and end date is non empty ---------
            if (startDate != "" && endDate != "") {

                startDate = formatDateTimeString(startDate);
                endDate = new Date(endDate).toString().replace('00:00:00', '23:59:59');
                endDate = formatDateTimeString(endDate);
            }

        }

        TestStatusPage = $("#testStatus option:selected").text();
        AppearOnPage = $("#appearedOnFilter").val();

        showLoadingMsg("Loading...");
        page = 1;
        start = 0;
        tblCandidateReportInitialise(1);
    });

    //reset button click -> clear stateMachine obj &ajax call to fill grid with all tests data
    $("#resetFiltersYes").on("click", function () {
        

        //clearing stateMachine object
        clearStateMachineObject();

        defaultFiltersFilling();//to fill filters with default values"          //need reevaluation
        isFromAppearedOnSorting = false;
        

        $("#resetModal").modal("hide");
        $("#testId").trigger("change");
       
    });
    //dateRange dropdown selection(custom)
    $("#appearedOnFilter").on("change", function () {

        if ($(this).val() == "-1") { //custom = '-1'   

            $("#CustomDate").attr("disabled", false).show();
            $("#startDateSelection").attr("disabled", false).show();
            $("#endDateSelection").attr("disabled", false).show();
            $("#startDateSelection").val('');
            $("#endDateSelection").val('');
            $('#customDateFromHelperMsg').text('');
            //$("#startDateSelection").data("DateTimePicker").destroy();
            $("#startDateSelection").datetimepicker({
                useCurrent: false,
                showClear: true,
                format: 'DD-MMM-YYYY',
                minDate: '-2012/01/01',
                ignoreReadonly: false,
                widgetPositioning: { vertical: 'bottom' },
                maxDate: new Date()

            });
            //$("#endDateSelection").data("DateTimePicker").destroy();
            $("#endDateSelection").datetimepicker({
                useCurrent: false,
                showClear: true,
                format: 'DD-MMM-YYYY',
                minDate: '-2012/01/01',
                ignoreReadonly: false,
                widgetPositioning: { vertical: 'bottom' },
                maxDate: new Date()
            });
        } else {
            $("#startDateSelection").val("").removeClass("error-border");
            $("#CustomDate").attr("disabled", true).hide();
            $("#startDateSelection").val("");
            $("#endDateSelection").val("");
            $("#customDateFromHelperMsg").hide();
            
        }

        startDate = "";
        endDate = "";

        //date range updation
        if ($("#appearedOnFilter").val() == "7") {
            startDate = getDateRange(7);
            endDate = formatDateTimeString(new Date());
        } else if ($("#appearedOnFilter").val() == "90") {
            startDate = getDateRange(90);
            endDate = formatDateTimeString(new Date());
        } else if ($("#appearedOnFilter").val() == "30") {  // default 30 days will get covered here itself(if user doesnt apply any date range selection->30 is default)
            startDate = getDateRange(30);
            endDate = formatDateTimeString(new Date());
        }

    });

    $("#testId").on("change", function () {
        page = 1;
        start = 0;
        totalLength = 0;
        
        testid = $('#testId').val()
        showLoadingMsg("Loading...");
        
        if ($("#testId").val() != -1) { //not all tests
            $("#appearedOnFilter").val(90);
            endDate = formatDateTimeString(new Date(new Date().getFullYear(), new Date().getMonth(), (new Date().getDate() + 1), 23, 59, 59, 0));
            startDate = getDateRange(90);
            $('#sort5').attr('name', 'desc');
            $("#asc5").hide();
            $("#desc5").show();
            $("#startDateSelection").val("");
            $("#endDateSelection").val("");
            $("#CustomDate").attr("disabled", true).hide();
            $("#testStatus").val(-1);
            $("#asc4").css("display", "block");
            tblCandidateReportInitialise(1);
        }
        else {
            $("#asc4").css("display", "none");
            $("#desc4").css("display", "none");
            defaultFiltersFilling();//setting default values in filters & putting Advancedsearch in default state            
            clearStateMachineObject();
            showLoadingMsg("Loading...");
            tblCandidateReportInitialise(1);
        }
        $(this).blur();
    });

    $("#btnsearch").on("click", function () {
        tblCandidateReportInitialise(1);
        $("#searchBoxMsg").html("");
    });

    $("#SwitchUser").on('click', function () {
        $("#SwitchUserModal").modal('show');
    })

});

function LoadAllTest() {
    $.ajax({
        type: "POST",
        url: "/Candidates/GetAllTestDropDownData",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            $('#testId').html('');
            $('#testId').html('<option value="-1">All Tests</>');
            $.each(data, function (key, val) {
                $('#testId').append('<option value="' + val.TestId + '">' + val.TestName + '</option>');
            });
            _allTestLoaded = true;
            $('#testId').select2('open');
        },
        failure: function () {
            alert("Failed!");
        }
    });
}

function getDateRange(duration) {
    
    var today = new Date();
    var StartDate = formatDateTimeString(new Date(new Date(today).getFullYear(), new Date(today).getMonth(), ((new Date(today).getDate() + 1) - duration), 0, 0, 0, 0));
    return StartDate;
}

function defaultFiltersFilling() {

    $('#testId').val(-1).attr("disabled", false);//added attr() on 6-11-2018
    $('#txtSearchTest').val('');
    $("#appearedOnFilter").val(90);
    if ($("#appearedOnFilter").val() == 90) {
        endDate = formatDateTimeString(new Date(new Date().getFullYear(), new Date().getMonth(), (new Date().getDate() + 1), 23, 59, 59, 0));
        startDate = getDateRange(90);
    }
    $("#testStatus").val(-1);
    $("#candidateStatus").val(-1);
    $("#CustomDate").attr("disabled", true).hide();
    $("#departmentFilter").val(-1);
    $("#departmentFilter").trigger("change");
    $("#jobroleFilter").val(-1);
    $("#jobroleFilter").trigger("change");
}

function clearStateMachineObject() {
    //clearing stateMachine object
   
    _columnIndex = 0;

    orderDirction = "desc";
    $('#asc0').css('display', 'none');

    $('#sort0').attr('name', 'desc');
    $('#desc0').css('display', 'inline');

    $('#asc5').css('display', 'none');

    $('#sort5').attr('name', 'desc');
    $('#desc5').css('display', 'none');


}

function blankTextSearchResue() {
    
    if ($("#txtSearchTest").val() == "") {
        showFlyMessage("Loading..."); //-------------new
        isFromAppearedOnSorting = false;
        tblCandidateReportInitialise(1);
    }
}

//---------- Added by vijay to get date format to compatible with all browser
function formatDateTimeString(date) {

    var year = parseInt(new Date(date).getFullYear().toString().replace('-', ''));
    var day = new Date(date).getDate();
    var month = new Date(date).getMonth() + 1;
    var hh = new Date(date).getHours();
    var mm = new Date(date).getMinutes();

    var amPmString = "AM";

    if (hh / 12 >= 1) {
        hh = hh % 12;
        amPmString = "PM";
    }
    var DateString = "" + month + "/" + day + "/" + year + ", " + hh + ":" + mm + ":00 " + amPmString;

    return DateString;
}



