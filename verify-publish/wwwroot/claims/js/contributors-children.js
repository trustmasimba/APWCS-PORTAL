$(function () {

    let bankCode = null;
    let bankName = null;
    let branchCode = null;
    let branchName = null;
    let isEditing = false;
    let isEditingAccountNumber = null;
    let beneficiaryBankingDetails = [];

    function reloadContributorsChildrenTable() {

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
                "<button type='button' data-toggle='modal' href='#addContributorsChildModal' id='editContributorsChild' class='btn btn-sm btn-primary custom-button'>Edit</button> " +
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

    $('#contributorsChildSubmit').click(function () {

        let $inputs = $('#addContributorsChildModal :input');
        
        let values = {};
        $inputs.each(function () {
            values[this.name] = $(this).val();
        });
        
        if (isEditing) {
            let index = beneficiaryBankingDetails
                .findIndex(bankDetails => bankDetails.AccountNumber === isEditingAccountNumber);
            
            beneficiaryBankingDetails.splice(index, 1);
            isEditing = false;
        }

        let contributorsChild = {
            "AccountNumber": values.AccountNumber,
            "BankName": bankName,
            "Branch": branchName,
            "AccountName": values.AccountName,
            "Currency": values.Currency,
            "BranchCode": branchCode,
            "BankCode": bankCode,
        };

        beneficiaryBankingDetails.push(contributorsChild);
        
        if (beneficiaryBankingDetails.length === 2) {
            console.log('if contributors-children');
            $('#nonMemberClaimSubmit').prop('disabled', false);
        } else {
            console.log('else contributors-children');
            $('#nonMemberClaimSubmit').prop('disabled', true);
        }
        
        reloadContributorsChildrenTable();

        $.ajax({
            type: "POST",
            url: "/NonMemberClaimRegistration/CreateBeneficiaryBankDetails/",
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