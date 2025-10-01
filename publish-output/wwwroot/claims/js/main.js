$(function () {

    let isEditing = false;
    let isEditingId = null;
    let spousesDetails = [];

    $("#addSpousesDetailsSecondButton").hide();

    if (spousesDetails.length === 0) {
        $("#spousesDetailsTable").hide();
        $("#addSpousesDetailsButton").show();
    } else {
        $("#spousesDetailsTable").show();
        $("#addSpousesDetailsButton").hide();
    }

    $("#maritaStatusSection").hide();

    $("#wizard").steps({
        headerTag: "h4",
        bodyTag: "section",
        transitionEffect: "fade",
        enableAllSteps: true,
        transitionEffectSpeed: 500,
        onStepChanging: function (event, currentIndex, newIndex) {

            if (newIndex === 1) {
                $('.steps ul').addClass('step-2');
            } else {
                $('.steps ul').removeClass('step-2');
            }
            if (newIndex === 2) {
                $('.steps ul').addClass('step-3');
            } else {
                $('.steps ul').removeClass('step-3');
            }

            if (newIndex === 3) {
                $('.steps ul').addClass('step-4');
            } else {
                $('.steps ul').removeClass('step-4');
            }

            if (newIndex === 4) {
                $('.steps ul').addClass('step-5');
                $('.actions ul').addClass('step-last');
            } else {
                $('.steps ul').removeClass('step-5');
                $('.actions ul').removeClass('step-last');
            }
            return true;
        },
        labels: {
            finish: "Submit",
            next: "Next",
            previous: "Previous"
        }
    });

    $('.wizard > .steps li a').click(function () {
        $(this).parent().addClass('checked');
        $(this).parent().prevAll().addClass('checked');
        $(this).parent().nextAll().removeClass('checked');
    });

    $('.forward').click(function () {
        $("#wizard").steps('next');
    })
    $('.backward').click(function () {
        $("#wizard").steps('previous');
    })

    $('.checkbox-circle label').click(function () {
        $('.checkbox-circle label').removeClass('active');
        $(this).addClass('active');
    })

    $('input[name=maritalStatus]').change(function () {

        let maritalStatus = $('input[name=maritalStatus]:checked').val();

        if (maritalStatus === 'Married' || maritalStatus === 'Widowed') {
            $("#maritaStatusSection").show();
        }
        if (maritalStatus === 'Single' || maritalStatus === 'Divorced' || maritalStatus === 'Separated') {
            $("#maritaStatusSection").hide();
        }
    });

    function reloadSpouseDetailsTable() {

        $("#table-content tr").remove();

        let counter = 0;
        let row = "";
        for (let i = 0; i < spousesDetails.length; i++) {

            row += "<tr>";
            row += "<td>" + ++counter + "</td>";
            row += "<td>" + spousesDetails[i]['Surname'] + "</td>";
            row += "<td>" + spousesDetails[i]['Forenames'] + "</td>";
            row += "<td>" + spousesDetails[i]['ssnNumber'] + "</td>";
            row += "<td>" + spousesDetails[i]['idNumber'] + "</td>";
            row += "<td>" + spousesDetails[i]['dateOfBirth'] + "</td>";
            row += "<td>" + spousesDetails[i]['dateOfMarriage'] + "</td>";
            row += "<td>" +
                "<button type='button' data-toggle='modal' href='#addSpouseDetailsModal' id='editSpouseDetails' class='btn btn-sm btn-primary custom-button'>Edit</button> " +
                "<button type='button' id='deleteSpouseDetails' class=\"btn btn-sm btn-danger custom-button\">Delete</button></td>";
            row += "</tr>";
        }

        $('#table-content').append(row);

        $("#spousesDetailsTable").show();
        $("#addSpousesDetailsButton").hide();
        $("#addSpousesDetailsSecondButton").show();

        $("#closeSpouseDetailsModal").click();
        $("#addSpouseDetailsModalForm")[0].reset();
    }

    $(document).on('click', '#editSpouseDetails', function () {

        isEditing = true;

        isEditingId = $(this).closest("tr").find("td:nth-child(5)").text();
        let spouseDetails = spousesDetails.find(spouseDetails => spouseDetails.idNumber === isEditingId);

        $("#surname").val(spouseDetails.Surname);
        $("#ssnNumber").val(spouseDetails.ssnNumber);
        $("#idNumber").val(spouseDetails.idNumber);
        $("#dateOfMarriage").val(spouseDetails.dateOfMarriage);
        $("#dateOfBirth").val(spouseDetails.dateOfBirth);
        $("#forenames").val(spouseDetails.Forenames);
    });

    $(document).on('click', '#deleteSpouseDetails', function () {

        let id = $(this).closest("tr").find("td:nth-child(5)").text();
        let index = spousesDetails.indexOf(spouseDetails => spouseDetails.idNumber === id);
        spousesDetails.splice(index, 1);

        reloadSpouseDetailsTable();
    });

    $('#spouseDetailsSubmit').click(function () {

        let $inputs = $('#addSpouseDetailsModal :input');

        let values = {};
        $inputs.each(function () {
            values[this.name] = $(this).val();
        });

        if (isEditing) {
            let index = spousesDetails.indexOf(spouseDetails => spouseDetails.idNumber === isEditingId);
            spousesDetails.splice(index, 1);
            isEditing = false;
        }

        let spouseDetails = {
            "ssnNumber": values.ssnNumber,
            "idNumber": values.idNumber,
            "dateOfMarriage": values.dateOfMarriage,
            "dateOfBirth": values.dateOfBirth,
            "Surname": values.Surname,
            "Forenames": values.Forenames,
        };

        spousesDetails.push(spouseDetails);

        reloadSpouseDetailsTable();
    });
})
