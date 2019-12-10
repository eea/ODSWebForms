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

    function updateQuantitiesTable(table, substances) {

    }

});