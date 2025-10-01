$(function () {

    let isEditing = false;
    let employmentsHistory = [];
    let isEditingSsrNumber = null;

    function reloadEmploymentHistoryTable() {

        $("#employment-history-table-content tr").remove();

        let row = "";
        let counter = 0;
        for (let i = 0; i < employmentsHistory.length; i++) {

            row += "<tr>";
            row += "<td>" + ++counter + "</td>";
            row += "<td>" + employmentsHistory[i]['nameOfEmployer'] + "</td>";
            row += "<td>" + employmentsHistory[i]['ssrNumber'] + "</td>";
            row += "<td>" + employmentsHistory[i]['employmentStartDate'] + "</td>";
            row += "<td>" + employmentsHistory[i]['employmentEndDate'] + "</td>";
            row += "<td>" + employmentsHistory[i]['lastSalary'] + "</td>";
            row += "<td>" +
                "<button type='button' data-toggle='modal' href='#addEmploymentHistoryModal' id='editEmploymentHistory' class='btn btn-sm btn-primary custom-button'>Edit</button> " +
                "<button type='button' id='deleteEmploymentHistory' class='btn btn-sm btn-danger custom-button'>Delete</button></td>";
            row += "</tr>";
        }

        $('#employment-history-table-content').append(row);

        $("#employmentHistoryTable").show();
        $("#addEmploymentHistoryButton").hide();
        $("#addEmploymentHistorySecondButton").show();

        $("#closeEmploymentHistoryModal").click();
        $("#addEmploymentHistoryModalForm")[0].reset();
    }

    $(document).on('click', '#editEmploymentHistory', function () {

        isEditing = true;

        isEditingSsrNumber = $(this).closest("tr").find("td:nth-child(3)").text();
        let employmentHistory = employmentsHistory.find(employmentHistory => employmentHistory.ssrNumber === isEditingSsrNumber);

        $("#ssrNumber").val(employmentHistory.ssrNumber);
        $("#lastSalary").val(employmentHistory.lastSalary);
        $("#nameOfEmployer").val(employmentHistory.nameOfEmployer);
        $("#employmentEndDate").val(employmentHistory.employmentEndDate);
        $("#employmentStartDate").val(employmentHistory.employmentStartDate);
    });

    $(document).on('click', '#deleteEmploymentHistory', function () {

        let ssrNumber = $(this).closest("tr").find("td:nth-child(3)").text();
        let index = employmentsHistory.indexOf(employmentHistory => employmentHistory.ssrNumber === ssrNumber);
        employmentsHistory.splice(index, 1);

        reloadEmploymentHistoryTable();
    });

    $('#employmentHistorySubmit').click(function () {

        let $inputs = $('#addEmploymentHistoryModal :input');

        let values = {};
        $inputs.each(function () {
            values[this.name] = $(this).val();
        });

        if (isEditing) {
            let index = employmentsHistory.indexOf(employmentHistory => employmentHistory.idNumber === isEditingSsrNumber);
            employmentsHistory.splice(index, 1);
            isEditing = false;
        }

        let employmentHistory = {
            "ssrNumber": values.ssrNumber,
            "lastSalary": values.lastSalary,
            "nameOfEmployer": values.nameOfEmployer,
            "employmentEndDate": values.employmentEndDate,
            "employmentStartDate": values.employmentStartDate,
        };

        employmentsHistory.push(employmentHistory);

        reloadEmploymentHistoryTable();
    });
});