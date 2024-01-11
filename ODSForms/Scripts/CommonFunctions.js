function ReportError(error) {
    alert(errMsg_ProcessRequest);
    console.log(error.statusText);
    window.location.href = "/";
}

function SaveAjaxForm(targetUrl, httpMethod, serializedForm, onSuccess) {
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

function SaveAjaxFormReportInfo(targetUrl, httpMethod, serializedForm, onSuccess) {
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
            async: false,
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
            async: false,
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
            async: false,
            success: function (data) {
                window.location.href = data;
            },
            error: function (data) {
                ReportError(data);
            }
        });
    }
}

function SaveAjaxFormAndGoToPrevious(targetUrl, httpMethod, serializedForm) {
    $.ajax({
        type: httpMethod,
        url: targetUrl,
        data: serializedForm,
        cache: false,
        async: false,
        success: function (data) {
            window.location.href = data;
        },
        error: function (data) {
            ReportError(data);
        }
    });
}

function fncGetXMLFile() {
    $('#overlay').css("display", "block");
    $.ajax({
        url: urlGenXML, //'@Url.Action("Index","GenerateXML", new { pid = ((ODSForms.Objects.Traveler)Session["TRAVELER"]).ReportId.ToString() })',
        type: "GET",
        dataType: "text",
        async: false,
        success: function (data) {
            var type = "application/xml";
            var filename = defaultFileName
            if (data.startsWith("<?xml")) {
                var blob = getFileFromBLOB([data], filename, type);
                fncUploadXMLToBDR(getFileFromBLOB([data], filename, type), filename);
            }
            else if (data.startsWith("<html")) {
                alert("ODS session is lost. The data will be not uploaded in BDR.");
                $('#overlay').css("display", "none");
                window.location.href = urlEnvelope;
            }
            else {
                alert(errMsg_ErrorInXML);
                $('#overlay').css("display", "none");
            }
        },
        error: function () {
            alert(errMsg_ErrorInXML);
            $('#overlay').css("display", "none");
        }
    });
}

function fncGetXMLFileAndGo() {
    $('#overlay').css("display", "block");
    $.ajax({
        url: urlGenXML, //'@Url.Action("Index","GenerateXML", new { pid = ((ODSForms.Objects.Traveler)Session["TRAVELER"]).ReportId.ToString() })',
        type: "GET",
        dataType: "text",
        async: false,
        success: function (data) {
            var type = "application/xml";
            var filename = defaultFileName
            if (data.startsWith("<?xml")) {
                var blob = getFileFromBLOB([data], filename, type);
                fncUploadXMLToBDRAndClose(blob, filename);
            }
            else if (data.startsWith("<html")) {
                alert("ODS session is lost. The data will be not uploaded in BDR.");
                $('#overlay').css("display", "none");
                window.location.href = urlEnvelope;
            }
            else {
                alert(errMsg_ErrorInXML);
                $('#overlay').css("display", "none");
            }
        },
        error: function () {
            alert(errMsg_ErrorInXML);
            $('#overlay').css("display", "none");
        }
    });
}

function fncGetXMLFileAndGoFromPopUp() {
    $('#overlay').css("display", "block");
    $.ajax({
        url: urlGenXML, //'@Url.Action("Index","GenerateXML", new { pid = ((ODSForms.Objects.Traveler)Session["TRAVELER"]).ReportId.ToString() })',
        type: "GET",
        dataType: "text",
        async: false,
        success: function (data) {
            var type = "application/xml";
            var filename = defaultFileName
            if (data.startsWith("<?xml")) {
                var blob = getFileFromBLOB([data], filename, type);
                fncUploadXMLToBDRAndCloseFromPopUp(blob, filename);
            }
            else if (data.startsWith("<html")) {
                alert("ODS session is lost. The data will be not uploaded in BDR.");
                $('#overlay').css("display", "none");
                window.location.href = urlEnvelope;
            }
            else {
                alert(errMsg_ErrorInXML);
                $('#overlay').css("display", "none");
            }
        },
        error: function () {
            alert(errMsg_ErrorInXML);
            $('#overlay').css("display", "none");
        }
    });
}

function fncUploadXMLToBDR(pBlob, pName) {
    var form_data = new FormData();
    form_data.append('file', pBlob);
    form_data.append('file_id', pName);
    $.ajax({
        url: urlSaveXML,// "@Model.EnvelopeSaveXML",
        type: "POST",
        data: form_data,
        contentType: false,
        cache: false,
        async: false,
        processData: false,
        xhrFields: {
            withCredentials: true
        },
        success: function (data) {
            if (data.startsWith("1")) {
                customAlert();//alert(msg_FileSaved);
                //customAlertPopUp();//alert(msg_FileSaved);
            }
            else {
                alert(errMsg_ErrorInBDR);
            }
            $('#overlay').css("display", "none");
        },
        error: function () {
            alert(errMsg_ErrorInAJAX);
            $('#overlay').css("display", "none");
        }
    });
}

function fncUploadXMLToBDRAndClose(pBlob, pName) {
    var form_data = new FormData();
    form_data.append('file', pBlob);
    form_data.append('file_id', pName);
    $.ajax({
        url: urlSaveXML,// "@Model.EnvelopeSaveXML",
        type: "POST",
        data: form_data,
        contentType: false,
        cache: false,
        async: false,
        processData: false,
        xhrFields: {
            withCredentials: true
        },
        success: function (data) {
            if (data.startsWith("1")) {
                customAlert();//alert(msg_FileSaved);
                window.location.href = urlEnvelope;
            }
            else {
                alert(errMsg_ErrorInBDR);
                $('#overlay').css("display", "none");
            }
        },
        error: function () {
            alert(errMsg_ErrorInAJAX);
            $('#overlay').css("display", "none");
        }
    });
}

function fncUploadXMLToBDRAndCloseFromPopUp(pBlob, pName) {
    var form_data = new FormData();
    form_data.append('file', pBlob);
    form_data.append('file_id', pName);
    $.ajax({
        url: urlSaveXML,// "@Model.EnvelopeSaveXML",
        type: "POST",
        data: form_data,
        contentType: false,
        cache: false,
        async: false,
        processData: false,
        xhrFields: {
            withCredentials: true
        },
        success: function (data) {
            if (data.startsWith("1")) {
                customAlertPopUp();//alert(msg_FileSaved);
                window.location.href = urlEnvelope;
            }
            else {
                alert(errMsg_ErrorInBDR);
                $('#overlay').css("display", "none");
            }
        },
        error: function () {
            alert(errMsg_ErrorInAJAX);
            $('#overlay').css("display", "none");
        }
    });
}


//Validate that every input has its value greter or equal to their minimum value
$(document).on("keyup", "input[id^=val_]", function () {
    if ($(this).val() !== "" && $(this).val() < $(this).attr("min"))
        $(this).val($(this).attr("min"));
});

$(document).on("click", "#saveBtn", function (e) {
    var url = $(this).data("url");
    //SaveAjaxFormAndAlert(url, 'POST', $("form").serialize(), "Report saved successfully");
    SaveAjaxForm(url, 'POST', $("form").serialize(), fncGetXMLFile);
});

$(document).on("click", "#saveBtnReportInfo", function (e) {
    var url = $(this).data("url");
    //SaveAjaxFormAndAlert(url, 'POST', $("form").serialize(), "Report saved successfully");
    SaveAjaxFormReportInfo(url, 'POST', $("form").serialize(), fncGetXMLFile);
});

$(document).on("click", "#tabSaveBtn", function (e) {
    var url = $(this).data("url");
    var returnUrl = $(this).data("returnurl");
    SaveAjaxFormAndGoTo(url, 'POST', $("form").serialize(), returnUrl);
});

$(document).on("click", "#tabSaveBtnCompanyInfo", function (e) {
    var url = $(this).data("url");
    var returnUrl = $(this).data("returnurl");
    SaveAjaxFormAndGoTo(url, 'POST', $("form").serialize(), returnUrl);
});

function refreshPattern() {
    $('input[type=number]').keypress(function (e) {
        //if the letter is not digit then display error and don't type anything
        if (e.which !== 8 && e.which !== 0 && (e.which < 48 || e.which > 57) && e.which !== 46) {
            //display error message

            return false;
        }
    });
}

function refreshPatternV2() {
    $('input.quantity[type=text]').keypress(function (e) {
        //if the letter is not digit then display error and don't type anything
        if (e.which !== 8 && e.which !== 0 && (e.which < 48 || e.which > 57) && e.which !== 46) {
            //display error message

            return false;
        }
    });
}

$(document).ready(function () {
    //called when key is pressed in textbox
    $('input[type=number]').keypress(function (e) {
        //if the letter is not digit then display error and don't type anything
        if (e.which !== 8 && e.which !== 0 && (e.which < 48 || e.which > 57) && e.which !== 46) {
            //display error message

            return false;
        }
    });
});

$(document).ready(function () {
    //called when key is pressed in textbox
    $('input.quantity[type=text]').keypress(function (e) {
        //if the letter is not digit then display error and don't type anything
        if (e.which !== 8 && e.which !== 0 && (e.which < 48 || e.which > 57) && e.which !== 46) {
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
    //urlEnvelope = $(this).data("return");
    SaveAjaxForm(url, 'POST', $("form").serialize(), fncGetXMLFileAndGoFromPopUp);
    document.cookie = "hidePopups=" + false;
});

$(document).on("click", "#saveAndCloseBtnReportInfo", function (e) {
    var url = $(this).data("url");
    //urlEnvelope = $(this).data("return");
    SaveAjaxFormReportInfo(url, 'POST', $("form").serialize(), fncGetXMLFileAndGo);
});

$(document).on("click", "#saveAndCloseBtnSubstances", function (e) {
    var url = $(this).data("url");
    //urlEnvelope = $(this).data("return");
    SaveAjaxForm(url, 'POST', $("form").serialize(), fncGetXMLFileAndGo);
    document.cookie = "hidePopups=" + false;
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
    SaveAjaxFormAndGoToPrevious(url, 'POST', form);
})

$(document).on("click", "#runQABtn", function (e) {
    var url = $("#reportForm").attr("action");
    var form = $("form[id=reportForm]").serialize();
    form = form + "&submit=Run QA";
    SaveAjaxFormAndContinueTo(url, 'POST', form);
})

function getFileFromBLOB(pData, pFilename, pType) {
    if (window.navigator.msSaveOrOpenBlob) {
        blob = new Blob(pData);
    }
    else {
        blob = new File(pData, pFilename, { type: pType });
    }
    return blob;
}

function countDecimals(value) {
    if (Math.floor(value).toString() === value)
        return 0;

    var count = 0;
    if (value.toString().includes(".")) {
        count = value.toString().split(".")[1].length;
    } else if (value.toString().includes(",")) {
        count = value.toString().split(",")[1].length;
    }
    return count;
}

/*function decimalsLimit(id) {
    var value = document.getElementById(id).value;
    var integerPart = value;//value.split(".")[0] || value.split(",")[0] || value;
    var decimalPart = 0;//value.split(".")[1] || value.split(",")[1] || 0;
    if (value.includes(".")) {
            integerPart = value.split(".")[0];
            decimalPart = value.split(".")[1];
        if(value.split(".").length == 2){
            integerPart = value.split(".")[0];
            decimalPart = value.split(".")[1];
        }else{
            value="";
        }                                       
    } else if (value.includes(",")) {
        if(value.split(",").length == 2){
             integerPart = value.split(",")[0];
             decimalPart = value.split(",")[1];
        }else{
            value="";
        }           
        
    }
    var numMaxDecimals = 7;
    var numDecimals = countDecimals(value);
    var decimalDotIndex = value.indexOf(".") == -1 ? value.indexOf(",") : value.indexOf(".");
    if (numDecimals > 0 && numDecimals > numMaxDecimals) {
        decimalPart = value.slice(decimalDotIndex + 1, decimalDotIndex + 1 + numMaxDecimals);
    }
    if (numDecimals > 0) {
        value = integerPart + '.' + decimalPart;
    }
    document.getElementById(id).value = value;
}*/


function decimalsLimit(id) {
    var value = document.getElementById(id).value;
    if(!value.match(/^\d+(\.\d*)?$/) && value != "") {
                value="";
                //alert("This value is not valid, the correct format is to use use a point to indicate decimals(DECIMALS)");
    }else{
        var integerPart = value.split(".")[0] || value.split(",")[0] || value;
        var decimalPart = value.split(".")[1] || value.split(",")[1] || 0;
        var numMaxDecimals = 7;
        var numDecimals = countDecimals(value);
        var decimalDotIndex = value.indexOf(".");
        if (numDecimals > 0 && numDecimals > numMaxDecimals) {
            decimalPart = value.slice(decimalDotIndex + 1, decimalDotIndex + 1 + numMaxDecimals);
        }
        if (numDecimals > 0) {
            value = integerPart + '.' + decimalPart;
        }
    }
    document.getElementById(id).value = value;
}

function decimalsNotAllowedOnPaste(id) {
    setTimeout(function () {
        if (document.getElementById(id) !== null) {
            var value = document.getElementById(id).value;
            var integerPart = value.split(".")[0] || value.split(",")[0] || value;
            document.getElementById(id).value = integerPart;
        } else { //table12 for new rows
            var valueN = document.querySelector(`[name=${CSS.escape(id)}]`).value;
            var integerPartN = valueN.split(".")[0] || valueN.split(",")[0] || valueN;
            document.querySelector(`[name=${CSS.escape(id)}]`).value = integerPartN;
        }
    }, 0);
}

function decimalsNotAllowedOnPasteV2(id) {
    setTimeout(function () {
        if (document.getElementById(id) !== null) {
            var value = document.getElementById(id).value;
            var integerPart = value;
            if (integerPart.includes(".")) {
                integerPart = value.split(".")[0];
            } else if (integerPart.includes(",")) {
                integerPart = value.split(",")[0];
            }
            integerPart = integerPart.replace(/[^0-9]/g, "");
            document.getElementById(id).value = integerPart;
        } else { //table12 for new rows
            var valueN = document.querySelector(`[name=${CSS.escape(id)}]`).value;
            //var integerPartN = valueN.split(".")[0] || valueN.split(",")[0] || valueN;
            var integerPartN = valueN;
            if (integerPartN.includes(".")) {
                integerPartN = valueN.split(".")[0];
            } else if (integerPartN.includes(",")) {
                integerPartN = valueN.split(",")[0];
            }
            integerPartN = integerPartN.replace(/[^0-9]/g, "");
            document.querySelector(`[name=${CSS.escape(id)}]`).value = integerPartN;
        }
    }, 0);
}

function avoidScientificNotation(id) {
    var value = document.getElementById(id).value;
    if (value.indexOf("e-7") !== -1) {
        var num = "";
        if (value !== null && value !== " ") {
            var charLocation = value.indexOf("e");
            if (charLocation > 0) {
                num = value.substring(0, charLocation);
            }
        }
        var quantity = "0.000000" + num;
        document.getElementById(id).value = quantity;
    }
}

function countCommas(id, evt) {
    var value = document.getElementById(id).value;
    if (value.match(/^[0-9]*\.?[0-9]*$/))  // /^[0-9]*\.{1}[0-9]{1,7}*$/
    {
        if(value.match(/^[0-9]*\./) && evt==46){
            event.preventDefault();
        }
        return true;
    }
    else{
        return false;
    }
        
}

function lettersNotAllowedOnPaste(id) {
    setTimeout(function () {
        if (document.getElementById(id) !== null) {
            var value = document.getElementById(id).value;
            //var numericValue = value;
            if(!value.match(/^\d+(\.\d+)?$/)) {
                //numericValue = value.replace(",", ".");
                value="";
                alert("This value is not valid, the correct format is to use use a point to indicate decimals");
            }
           // var numericValue = value.replace(",", ".").replace(/^\d+(\.\d+)?$/, "12");  //^\d+(\.\d+)?$
            document.getElementById(id).value = value;
        } else { //table12 for new rows
            var valueN = document.querySelector(`[name=${CSS.escape(id)}]`).value;
            var integerPartN = valueN;
            if (integerPartN.includes(".")) {
                integerPartN = valueN.split(".")[0];
            } else if (integerPartN.includes(",")) {
                integerPartN = valueN.split(",")[0];
            }
            document.querySelector(`[name=${CSS.escape(id)}]`).value = integerPartN;
        }
    }, 0);
}


