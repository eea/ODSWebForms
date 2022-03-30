function updateQuantitiesTable(table) {
    var totals = [];
    var rows = $("#dataTable tbody tr");
    //check if there are use-type rows without quantities
    for (var rowIndex = 0; rowIndex < rows.length; rowIndex++) {
        var inputs = $(rows[rowIndex]).find("input[type='number']");        

        for (j = 0; j < inputs.length; j++) {
            if (rowIndex === 0) {
                totals.push(0);
            }
            if (!inputs[j].disabled && inputs[j].value !== "") {
                totals[j] += parseFloat(inputs[j].value);
            }
        }
    }

    var ths = $("#dataTable tfoot th");
    for (var i = 0; i < ths.length; i++) {
        if (totals[i] !== undefined) {
            $(ths[i]).html((Math.round(totals[i] * 10000000) / 10000000).toFixed(7));
        } else {
            $(ths[i]).html(0);
        }
    }   
}

function updateQuantitiesTableTypeText(table) {
    var totals = [];
    var rows = $("#dataTable tbody tr");
    //check if there are use-type rows without quantities
    for (var rowIndex = 0; rowIndex < rows.length; rowIndex++) {
        var inputs = $(rows[rowIndex]).find("input.quantity[type='text']");

        for (j = 0; j < inputs.length; j++) {
            if (rowIndex === 0) {
                totals.push(0);
            }
            if (!inputs[j].disabled && inputs[j].value !== "") {
                totals[j] += parseFloat(inputs[j].value);
            }
        }
    }

    var ths = $("#dataTable tfoot th");
    for (var i = 0; i < ths.length; i++) {
        if (totals[i] !== undefined) {
            $(ths[i]).html((Math.round(totals[i] * 10000000) / 10000000).toFixed(7));
        } else {
            $(ths[i]).html(0);
        }
    }
}

function updateQuantitiesTableWithoutDecimals(table) {
    var totals = [];
    var rows = $("#dataTable tbody tr");
    //check if there are use-type rows without quantities
    for (var rowIndex = 0; rowIndex < rows.length; rowIndex++) {
        var inputs = $(rows[rowIndex]).find("input[type='number']");

        for (j = 0; j < inputs.length; j++) {
            if (rowIndex === 0) {
                totals.push(0);
            }
            if (!inputs[j].disabled && inputs[j].value !== "") {
                totals[j] += parseFloat(inputs[j].value);
            }
        }
    }

    var ths = $("#dataTable tfoot th");
    for (var i = 0; i < ths.length; i++) {
        $(ths[i]).html(totals[i]);
    }
}

function updateQuantitiesTableWithoutDecimalsTypeText(table) {
    var totals = [];
    var rows = $("#dataTable tbody tr");
    //check if there are use-type rows without quantities
    for (var rowIndex = 0; rowIndex < rows.length; rowIndex++) {
        var inputs = $(rows[rowIndex]).find("input.quantity[type='text']");

        for (j = 0; j < inputs.length; j++) {
            if (rowIndex === 0) {
                totals.push(0);
            }
            if (!inputs[j].disabled && inputs[j].value !== "") {
                totals[j] += parseFloat(inputs[j].value);
            }
        }
    }

    var ths = $("#dataTable tfoot th");
    for (var i = 0; i < ths.length; i++) {
        $(ths[i]).html(totals[i]);
    }
}

$(document).ready(function () {
    $(document).on('blur', "#dataTable input[type='number']", function (e) {
        //updateQuantitiesTable($("#dataTable"));
        var url = window.location.href;
        if (url.indexOf("Table5") > -1 || url.indexOf("Table9") > -1 || url.indexOf("Table14") > -1) {
            updateQuantitiesTableWithoutDecimals($("#dataTable"));
        } else {
            updateQuantitiesTable($("#dataTable"));
        }
        e.preventDefault();
    });

    var OPTUT_15_OTHER = "other";
    var OPTUT_15_OTHER_CHANGED = "other (specify)";

    if ($("#optUT_15").text() === OPTUT_15_OTHER) {
        $("#optUT_15").text(OPTUT_15_OTHER_CHANGED);
    }
});

$(document).ready(function () {
    $(document).on('blur', "#dataTable input.quantity[type='text']", function (e) {
        //updateQuantitiesTable($("#dataTable"));
        var url = window.location.href;
        if (url.indexOf("Table5") > -1 || url.indexOf("Table9") > -1 || url.indexOf("Table14") > -1) {
            updateQuantitiesTableWithoutDecimalsTypeText($("#dataTable"));
        } else {
            updateQuantitiesTableTypeText($("#dataTable"));
        }
        e.preventDefault();
    });

    var OPTUT_15_OTHER = "other";
    var OPTUT_15_OTHER_CHANGED = "other (specify)";

    if ($("#optUT_15").text() === OPTUT_15_OTHER) {
        $("#optUT_15").text(OPTUT_15_OTHER_CHANGED);
    }
});

    /*
    $(document).on('click', ".glyphicon-remove", function (e) {
        //function removeTR(useType_id) {
        //check if there is any value in the current row
        var useType_id = e.toElement.getAttribute('"data-usertype"');
        var currentRow = $(this).closest('tr');
        var inputs = $(currentRow).find($(':input[type="number"]'));
        var allZeros = true;
        for (var i = 0; i < inputs.length; i++) {
            if (inputs[i].value != "") {
                allZeros = false;
                break;
            }
        }
        if (allZeros) {
            $("option[value=" + useType_id + "]").removeAttr('disabled');
            $(this).closest('tr').remove();
            updateQuantitiesTable($("dataTable"));
        }
        else {
            alert("Before deleting the row you must delete the values already reported");
        }


    });
    */
    $(document).on('click', ".glyphicon-removewithouttype", function (e) {
        //function removeTR(useType_id) {
        //check if there is any value in the current row
        var useType_id = $(this).data("id");
        var currentRow = $(this).closest('tr');
        var inputs = $(currentRow).find($(':input[type="number"]'));
        var allZeros = true;
        for (var i = 0; i < inputs.length; i++) {
            if (inputs[i].value !== "") {
                allZeros = false;
                break;
            }
        }
        if (allZeros) {
            $("option[value=" + useType_id + "]").removeAttr('disabled');
            $(this).closest('tr').remove();
            //updateQuantitiesTable($("dataTable"));
            var url = window.location.href;
            if (url.indexOf("Table5") > -1 || url.indexOf("Table9") > -1 || url.indexOf("Table14") > -1) {
                updateQuantitiesTableWithoutDecimals($("#dataTable"));
            } else {
                updateQuantitiesTable($("#dataTable"));
            }
        }
        else {
            alert("Before deleting the row you must delete the values already reported");
        }


    });

$(document).on('click', ".glyphicon-removewithouttype", function (e) {
    //function removeTR(useType_id) {
    //check if there is any value in the current row
    var useType_id = $(this).data("id");
    var currentRow = $(this).closest('tr');
    var inputs = $(currentRow).find($(':input.quantity[type="text"]'));
    var allZeros = true;
    for (var i = 0; i < inputs.length; i++) {
        if (inputs[i].value !== "") {
            allZeros = false;
            break;
        }
    }
    if (allZeros) {
        $("option[value=" + useType_id + "]").removeAttr('disabled');
        $(this).closest('tr').remove();
        var url = window.location.href;
        if (url.indexOf("Table5") > -1 || url.indexOf("Table9") > -1 || url.indexOf("Table14") > -1) {
            updateQuantitiesTableWithoutDecimalsTypeText($("#dataTable"));
        } else {
            updateQuantitiesTableTypeText($("#dataTable"));
        }
    }
    else {
        alert("Before deleting the row you must delete the values already reported");
    }


});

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


