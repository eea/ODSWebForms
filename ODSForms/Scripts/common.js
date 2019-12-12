function updateQuantitiesTable(table) {
    var totals = [];
    var rows = $("#dataTable tbody tr");
    //check if there are use-type rows without quantities
    for (var rowIndex = 0; rowIndex < rows.length; rowIndex++) {
        var inputs = $(rows[rowIndex]).find("input[type='number']");        

        for (j = 0; j < inputs.length; j++) {
            if (rowIndex == 0) {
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
        updateQuantitiesTable($("#dataTable"));
        e.preventDefault();
    });


    $(document).on('click', ".glyphicon-remove", function (e) {
        //function removeTR(useType_id) {
        //check if there is any value in the current row
        var useType_id = $(this).data("usertype");
        var currentRow = $(this).closest('tr');
        var inputs = $(currentRow).find($(':input[type="number"]'));
        var allZeros = true;
        for (var i = 0; i < inputs.length; i++) {
            if (inputs[i].value != "") {
                allZeros = false;
                break;
            }
        }
        alert("67665");
        if (allZeros) {
            debugger;
            $("#UseTypes option[value=" + useType_id + "]").removeAttr('disabled');
            $(this).closest('tr').remove();
            updateQuantitiesTable($("dataTable"));
        }
        else {
            alert("Before deleting the row you must delete the values already reported");
        }


    });


});