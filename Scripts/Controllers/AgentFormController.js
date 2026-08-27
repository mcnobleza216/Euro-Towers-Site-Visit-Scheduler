$(document).ready(function () {
    
    updateButtonState();
    $('#chkAgree').change(updateButtonState);
    $('#txtMobileNo').mask('+639999999999');

});

function updateButtonState() {
    var $myCheckbox = $('#chkAgree');
    var $myButton = $('#btn_submit');

    if ($myCheckbox.is(':checked')) {
        $myButton.removeAttr('disabled'); // Enable the button
        $myButton.css('background-color', '#5d85d5');
    } else {
        $myButton.attr('disabled', 'disabled'); // Disable the button
        $myButton.css('background-color', 'gray');
    }
}

function SelectPosition(ddlObject) {

    var selectedValue = ddlObject.value;
    var selectedText = ddlObject.options[ddlObject.selectedIndex].innerHTML;

    $('#positionId').val(selectedValue);
    $("#positionName").val(selectedText);

    if (selectedText == "BROKER")
        $("#BrookerContainer").show();
    else
        $("#BrookerContainer").hide();

}

function SelectNatureOrg(ddlObject) {
    $('#natureId').val(ddlObject.value);
    $('#natureName').val(ddlObject.options[ddlObject.selectedIndex].innerHTML);
}

function SelectGender(ddlObject) {
    $('#genderId').val(ddlObject.value);
    $('#genderName').val(ddlObject.options[ddlObject.selectedIndex].innerHTML);
}

function SelectCivilStatus(ddlObject) {
    $('#civiStatusId').val(ddlObject.value);
    $('#townCityName').val(ddlObject.options[ddlObject.selectedIndex].innerHTML);
}

function SelectTownCity(ddlObject) {
    var selectedValue = ddlObject.value;
    var selectedText = ddlObject.options[ddlObject.selectedIndex].innerHTML;

    $('#positionId').val(selectedValue);
    $('#positionName').val(selectedText);

    $.ajax({
        url: "/AgentForm/LoadArealist",
        type: "GET",
        data: { townId: selectedValue },
        success: function (data) {
            $('#AreaContainer').html(data);
        },
        error: function (xhr, status, error) {
            console.error("Error fetching child dropdown data:", error);
        }
    });
}

function IsEmail(email) {
    const regex =
        /^([a-zA-Z0-9_\.\-\+])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    if (!regex.test(email)) {
        return false;
    }
    else {
        return true;
    }
}

function IsContact(contact) {
    const regex =
        /^((\+[1-9]{1,4}[ \-]*)|(\([0-9]{2,3}\)[ \-]*)|([0-9]{2,4})[ \-]*)*?[0-9]{3,4}?[ \-]*[0-9]{3,4}?$/;
    if (!regex.test(contact)) {
        return false;
    }
    else {
        return true;
    }
}

function setCursorToStart(x) {
    setTimeout(function () {
        x.setSelectionRange(3, 3);
    }, 0);
}


$('#btn_submit').click(function () {
    let missingFields = [];
    const email = $('#txtEmailAddress').val();
    const contactnumber = $('#txtMobileNo').val();

    if (!$('#dlist_position').val()) {
        missingFields.push("Position");
    }
    if (!$('#dlist_orgnature').val()) {
        missingFields.push("Nature of Organization");
    }
    if (!$('#txtLastName').val()) {
        missingFields.push("Last Name");
    }
    if (!$('#txtFirstName').val()) {
        missingFields.push("First Name");
    }
    if (!$('#dlist_gender').val()) {
        missingFields.push("Gender");
    }
    if (!$('#dlist_civilstatus').val()) {
        missingFields.push("Civil Status");
    }
    if (!$('#txtBirthDate').val()) {
        missingFields.push("Date of Birth");
    }
    if (!$('#txtTinNo').val()) {
        missingFields.push("TIN");
    }

    if (!contactnumber) {
        missingFields.push("Mobile No.");
    }
    else {
        if (IsContact(contactnumber) === false) {
            missingFields.push("Mobile No. : " + contactnumber);
        }
    }

    if (!email) {
        missingFields.push("Email Address");
    }
    else {
        if (IsEmail(email) === false) {
            missingFields.push("Invalid Email Address : " + email);
        }
    }

    if (!$('#txtHomeNo').val()) {
        missingFields.push("Home Building No.");
    }
    if (!$('#txtStreet').val()) {
        missingFields.push("Street");
    }
    if (!$('#dlist_towncity').val()) {
        missingFields.push("Town - (Province)");
    }
    if (!$('#dlist_area').val()) {
        missingFields.push("Area");
    }

    if ($('#positionId').val() == "B") {
        if (!$('#txtPRCLicenseNo').val()) {
            missingFields.push("PRC License No.");
        }
        if (!$('#txtPRCDateIssue').val()) {
            missingFields.push("PRC Date Issue");
        }
        if (!$('#txtPRCDateExpiration').val()) {
            missingFields.push("PRC Date Expiration.");
        }
    }

    if (missingFields.length > 0) {
        const message = "Please fill in the following required field(s):<br><ul style='padding-left: 20px; text-align: left;'>" +
            missingFields.map(field => `<li><strong>${field}</strong></li>`).join("") +
            "</ul>";
        $("#validationMessage").html(message);
        $("#validationModal").css("display", "flex");
    } else {
        $("#submitModal").css("display", "flex");
    }
})

$('#btn_ok').click(function () {
    let formValues = {};

    $('.form-section').find('input, checkbox, textarea').each(function () {
        formValues[$(this).attr('name')] = $(this).val();
    });

    //console.log('Data model:', formValues);

    fetch('/AgentForm/Submit', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(formValues)
        // body: new URLSearchParams(data) // For URL-encoded form data
    }).then(response => response.json())
        .then(result => {
            alert("Error")
        })
        .catch(error => {
            console.error('Error:', error);
        });
})

$('#btn_close_val').click(function () {
    $("#validationModal").hide();
})

$('#btn_close_submit').click(function () {
    $("#submitModal").hide();
})

$('#btn_success').click(function () {
    $("#successModal").hide();
})