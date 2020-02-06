function ReportError(error) {
    alert("An error has occurred while processing the request.");
    console.log(error.statusText);
    window.location.href = "/";
}

function SaveAjaxForm(targetUrl, httpMethod, serializedForm, onSuccess) {
    if (formIsValid()) {
        $.ajax({
            type: httpMethod,
            url: targetUrl,
            data: serializedForm,
            cache: false,
            async: true,
            success: function (data) {
                onSuccess(data);
                console.log("sucess");
            },
            error: function (data) {
                ReportError(data);
            }
        });
    }
}

function SaveAjaxFormAndRedirection(targetUrl, httpMethod, serializedForm, onSuccess) {
    if (formIsValid()) {
        $.ajax({
            type: httpMethod,
            url: targetUrl,
            data: serializedForm,
            cache: false,
            async: true,
            success: function (data) {
                location.href = ("Index", "ReportInfo");
                console.log("sucess");
            },
            error: function (data) {
                ReportError(data);
            }
        });
    }
}

//Validate that every input has its value greter or equal to their minimum value
$(document).on("keyup", "input[id^=val_]", function () {
    if ($(this).val() != "" && $(this).val() < $(this).attr("min"))
        $(this).val($(this).attr("min"));
});

$(document).on("click", "#saveBtn", function (e) {
    console.log("sucess");
    var url = $(this).data("url");
    SaveAjaxForm(url, 'POST', $("form").serialize(), data => { alert("Report saved succesfully"); });
});

$(document).on("click", "#tabSaveBtn", function (e) {
    console.log("sucess");
    var url = $(this).data("url");
    var returnUrl = $(this).data("returnurl");
    SaveAjaxForm(url, 'POST', $("form").serialize(), data => { window.location.href = returnUrl; });
});



function refreshPattern() {
    $('input[type=number]').keypress(function (e) {
        //if the letter is not digit then display error and don't type anything
        if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
            //display error message

            return false;
        }
    });
}

$(document).ready(function () {
    //called when key is pressed in textbox
    $('input[type=number]').keypress(function (e) {
        //if the letter is not digit then display error and don't type anything
        if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
            //display error message

            return false;
        }
    });
});
    

$(document).ready(function () {
    $("#dSuggest").keypress(function () {
        var dInput = $('input:text[name=dSuggest]').val();
        console.log(dInput);
        $(".dDimension:contains('" + dInput + "')").css("display", "block");
    });
});


$(document).on("click", "#saveAndCloseBtn", function (e) {
    var url = $(this).data("url");
    var returnUrl = $(this).data("return");
    console.log(returnUrl);
    SaveAjaxForm(url, 'POST', $("form").serialize(), data => { window.location.href = returnUrl; });
});

$(document).on("click", "#nextStepBtn", function (e) {
    var url = $("#reportForm").attr("action");
    var form = $("form[id=reportForm]").serialize();
    form = form + "&submit=Next";
    SaveAjaxForm(url, 'POST', form, data => { window.location.href = data; });
})

$(document).on("click", "#previousStepBtn", function (e) {
    var url = $("#reportForm").attr("action");
    var form = $("form[id=reportForm]").serialize();
    form = form + "&submit=Previous";
    SaveAjaxForm(url, 'POST', form, data => { window.location.href = data; });
})

$(document).on("click", "#runQABtn", function (e) {
    var url = $("#reportForm").attr("action");
    var form = $("form[id=reportForm]").serialize();
    form = form + "&submit=Run QA";
    SaveAjaxForm(url, 'POST', form, data => { window.location.href = data; });
})