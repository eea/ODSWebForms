function updateQuantitiesTable(table) {
    var totals = [];
    var rows = $("#dataTable tbody tr");
    //check if there are use-type rows without quantities
    for (var rowIndex = 0; rowIndex < rows.length; rowIndex++) {
        var inputs = $(rows[rowIndex]).find("input[type='number']");        

        for (j = 0; j < inputs.length; j++) {
            if (!inputs[j].disabled && inputs[j].value !== "") {
                if (rowIndex == 0) {
                    totals.append(parseFloat(inputs[j].value));
                }
                else {
                    totals[rowIndex] += parseFloat(inputs[j].value);
                }                
            }
        }


    }
}


$(document).ready(function () {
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
        if (allZeros) {
            $("#UseTypes option[value=" + useType_id + "]").removeAttr('disabled');
            $(this).closest('tr').remove();
        }
        else {
            alert("Before deleting the row you must delete the values already reported");
        }


    });


});