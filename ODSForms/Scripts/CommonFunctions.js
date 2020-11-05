function ReportError(error) {
    alert("An error has occurred while processing the request.");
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

function SaveAjaxFormAndGoToPrevious(targetUrl, httpMethod, serializedForm) {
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
        processData: false,
        xhrFields: {
            withCredentials: true
        },
        success: function (data) {
            if (data.startsWith("1")) {
                alert("File uploaded successfully");
            }
            else {
                alert("An error has occurred in BDR and the file is not uploaded");
            }
            $('#overlay').css("display", "none");
        },
        error: function () {
            alert("error in ajax form submission");
            $('#overlay').css("display", "none");
        }
    });

}

function fncGetXMLFile() {
    $('#overlay').css("display", "block");
    $.ajax({
        url: urlGenXML, //'@Url.Action("Index","GenerateXML", new { pid = ((ODSForms.Objects.Traveler)Session["TRAVELER"]).ReportId.ToString() })',
        type: "GET",
        dataType: "text",
        success: function (data) {
            var type = "application/xml";
            var filename = "Ozone_Depleting_Substances.xml"
            var blob = getFileFromBLOB([data], filename, type);
            fncUploadXMLToBDR(blob, filename);
        },
        error: function () {
            alert("Error getting the XML archive");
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
        success: function (data) {
            var type = "application/xml";
            var filename = "Ozone_Depleting_Substances.xml"
            var blob = getFileFromBLOB([data], filename, type);
            fncUploadXMLToBDRAndClose(blob, filename);
        },
        error: function () {
            alert("Error getting the XML archive");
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
        processData: false,
        xhrFields: {
            withCredentials: true
        },
        success: function (data) {
            if (data.startsWith("1")) {
                alert("File uploaded successfully");
                window.location.href = urlEnvelope;
            }
            else {
                alert("An error has occurred in BDR and the file is not uploaded");
            }
            $('#overlay').css("display", "none");
        },
        error: function () {
            alert("error in ajax form submission");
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
        if (e.which !== 8 && e.which !== 0 && (e.which < 48 || e.which > 57)) {
            //display error message

            return false;
        }
    });
}

$(document).ready(function () {
    //called when key is pressed in textbox
    $('input[type=number]').keypress(function (e) {
        //if the letter is not digit then display error and don't type anything
        if (e.which !== 8 && e.which !== 0 && (e.which < 48 || e.which > 57)) {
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
    SaveAjaxForm(url, 'POST', $("form").serialize(), fncGetXMLFileAndGo);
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

