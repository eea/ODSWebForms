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
            },
            error: function (data) {
                ReportError(data);
            }
        });
    }
}

function SaveAjaxFormAndGoTo(targetUrl, httpMethod, serializedForm, pURL) {
    if (formIsValid()) {
        $.ajax({
            type: httpMethod,
            url: targetUrl,
            data: serializedForm,
            cache: false,
            async: true,
            success: function (data) {
                location.href = pURL;
            },
            error: function (data) {
                ReportError(data);
            }
        });
    }
}

function SaveAjaxFormAndAlert(targetUrl, httpMethod, serializedForm, onSuccess) {
    if (formIsValid()) {
        $.ajax({
            type: httpMethod,
            url: targetUrl,
            data: serializedForm,
            cache: false,
            async: true,
            success: function (data) {
                alert(onSuccess);
            },
            error: function (data) {
                ReportError(data);
            }
        });
    }
}

function SaveAjaxFormAndContinueTo(targetUrl, httpMethod, serializedForm) {
    if (formIsValid()) {
        $.ajax({
            type: httpMethod,
            url: targetUrl,
            data: serializedForm,
            cache: false,
            async: true,
            success: function (data) {
                window.location.href = data;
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
    var url = $(this).data("url");
    SaveAjaxFormAndAlert(url, 'POST', $("form").serialize(), "Report saved successfully");
});

$(document).on("click", "#tabSaveBtn", function (e) {
    var url = $(this).data("url");
    var returnUrl = $(this).data("returnurl");
    SaveAjaxFormAndGoTo(url, 'POST', $("form").serialize(), returnUrl);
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
        $(".dDimension:contains('" + dInput + "')").css("display", "block");
    });
});


$(document).on("click", "#saveAndCloseBtn", function (e) {
    var url = $(this).data("url");
    var returnUrl = $(this).data("return");
    SaveAjaxFormAndGoTo(url, 'POST', $("form").serialize(), returnUrl);
});

$(document).on("click", "#nextStepBtn", function (e) {
    var url = $("#reportForm").attr("action");
    var form = $("form[id=reportForm]").serialize();
    form = form + "&submit=Next";
    //SaveAjaxForm(url, 'POST', form, data => { window.location.href = data; });
    //SaveAjaxFormAndContinueTo(url, 'POST', $("form").serialize());
    SaveAjaxFormAndContinueTo(url, 'POST', form);
})

$(document).on("click", "#previousStepBtn", function (e) {
    var url = $("#reportForm").attr("action");
    var form = $("form[id=reportForm]").serialize();
    form = form + "&submit=Previous";
    SaveAjaxFormAndContinueTo(url, 'POST', form);
})

$(document).on("click", "#runQABtn", function (e) {
    var url = $("#reportForm").attr("action");
    var form = $("form[id=reportForm]").serialize();
    form = form + "&submit=Run QA";
    SaveAjaxFormAndContinueTo(url, 'POST', form);
})


//Compatibility with IE
if (!String.prototype.startsWith) {
    String.prototype.startsWith = function (searchString, position) {
        position = position || 0;
        return this.substr(position, searchString.length) === searchString;
    };
}
if (!String.prototype.includes) {
    String.prototype.includes = function (match) {
        return this.indexOf(match) !== -1;
    }
}

function getFileFromBLOB(pData, pFilename, pType) {
    if (window.navigator.msSaveOrOpenBlob) {
        blob = new Blob(pData);
    }
    else {
        blob = new File(pData, pFilename, { type: pType });
    }
    return blob;
}