$(function () {

    let currency = null;
    let bankCode = null;
    let bankName = null;
    let branchCode = null;
    let branchName = null;
    let accountName = null;
    let accountNumber = null;
    let isEditing = false;
    let isEditingAccountNumber = null;
    let beneficiaryBankingDetails = [];
    
    $('#AccountName').on('keyup paste keydown',function() {
        accountName = $(this).val();
        console.log(accountName)
    });
    
    $('#AccountNumber').on('keyup paste keydown',function() {
        accountNumber = $(this).val();
        console.log(accountNumber)
    });

    function reloadContributorsChildrenTable() {

        console.log(beneficiaryBankingDetails)
        $("#contributors-kids-table-content tr").remove();

        let row = "";
        let counter = 0;
        for (let i = 0; i < beneficiaryBankingDetails.length; i++) {

            row += "<tr>";
            row += "<td>" + beneficiaryBankingDetails[i]['BankName'] + "</td>";
            row += "<td>" + beneficiaryBankingDetails[i]['Branch'] + "</td>";
            row += "<td>" + beneficiaryBankingDetails[i]['AccountName'] + "</td>";
            row += "<td>" + beneficiaryBankingDetails[i]['AccountNumber'] + "</td>";
            row += "<td>" + beneficiaryBankingDetails[i]['Currency'] + "</td>";
            row += "<td>" +
                "<button type='button' data-toggle='modal' href='#getMemberClaimBankDetailsModal' id='editContributorsChild' class='btn btn-sm btn-primary custom-button'>Edit</button> " +
                "<button type='button' id='deleteContributorsChild' class='btn btn-sm btn-danger custom-button'>Delete</button></td>";
            row += "</tr>";
        }

        $('#contributors-kids-table-content').append(row);

        $("#contributorsChildrenTable").show();
        $("#addContributorsChildrenButton").hide();
        $("#addContributorsChildrenSecondButton").show();

        $("#closeContributorsChildModal").click();
        $("#addContributorsChildModalForm")[0].reset();
    }

    $(document).on('click', '#editContributorsChild', function () {

        isEditing = true;

        isEditingAccountNumber = $(this).closest("tr").find("td:nth-child(4)").text();

        let bankDetailsToEdit = beneficiaryBankingDetails
            .find(bankingDetails => bankingDetails.AccountNumber === isEditingAccountNumber);

        $("#Branch").val(bankDetailsToEdit.BranchCode);
        $("#BankName").val(bankDetailsToEdit.BankCode);
        $("#Currency").val(bankDetailsToEdit.Currency);
        $("#AccountName").val(bankDetailsToEdit.AccountName);
        $("#AccountNumber").val(bankDetailsToEdit.AccountNumber);

        $('#Branch').empty().append( $('<option></option>').val(branchCode).html(branchName) );
    });

    $(document).on('click', '#deleteContributorsChild', function () {

        let id = $(this).closest("tr").find("td:nth-child(5)").text();
        let index = beneficiaryBankingDetails.findIndex(spouseDetails => spouseDetails.idNumber === id);
        beneficiaryBankingDetails.splice(index, 1);

        if (beneficiaryBankingDetails.length > 0) {
            $(':input[type="submit"]').prop('disabled', false);
        } else {
            $(':input[type="submit"]').prop('disabled', true);
        }

        reloadContributorsChildrenTable();
    });

    $('#Branch').on('change', function () {

        branchCode = $(this)['context'].selectedOptions[0].value;
        branchName = $(this)['context'].selectedOptions[0].innerText;
    });

    $('#BankName').on('change', function () {

        bankCode = $(this)['context'].selectedOptions[0].value;
        bankName = $(this)['context'].selectedOptions[0].innerText;
    });

    $('#Currency').on('change', function () {

        currency = $(this)['context'].selectedOptions[0].value;
        console.log(currency);
    });

    $('#contributorsChildSubmit').click(function () {

        console.log($('#Currency').val())
        console.log($('#AccountName').val())
        console.log($('#AccountNumber').val())
        
        let $inputs = $('#getMemberClaimBankDetailsModal :input');

        let values = {};
        $inputs.each(function () {
            values[this.name] = $(this).val();
            console.log($(this).val());
        });

        if (isEditing) {
            let index = beneficiaryBankingDetails
                .findIndex(bankDetails => bankDetails.AccountNumber === isEditingAccountNumber);

            beneficiaryBankingDetails.splice(index, 1);
            isEditing = false;
        }

        let beneficiaryBankDetails = {
            "AccountNumber":  accountNumber,
            "BankName": bankName,
            "Branch": branchName,
            "AccountName": accountName,
            "Currency": currency,
            "BranchCode": branchCode,
            "BankCode": bankCode,
        };

        //console.log(beneficiaryBankDetails);

        beneficiaryBankingDetails.push(beneficiaryBankDetails);

        if (beneficiaryBankingDetails.length === 2 ) {
            $('#memsubmitButton').prop('disabled', false);
        } else {
            $('#memsubmitButton').prop('disabled', true);
        }

        reloadContributorsChildrenTable();

        $.ajax({
            type: "POST",
            url: "/ReasonForClaiming/CreateBeneficiaryBankDetails/",
            data: { beneficiaryBankDetailsRequestDtos: beneficiaryBankingDetails },
            success: function (bankBranches) {

                // console.log(bankBranches);
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    });
});