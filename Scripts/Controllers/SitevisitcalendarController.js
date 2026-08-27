//Date Picker Jquery UI
$("#datepicker").datepicker({
    inline: true,
    dateFormat: "yy-mm-dd",
    //changeMonth: true,
    //changeYear: true,
    showOtherMonths: true,
    minDate: "+2d",
    maxDate: "+2m",
    showWeek: true,
    //showButtonPanel: true,
    //autoSize: true,
    beforeShowDay: function (date) {
        var day = date.getDay();
        return [(day != 0)];
    },
    onSelect: function () {
        document.getElementById("selectedDate").value = $("#datepicker").val();
    }
});

function LoadPreferredTime(selectedDate) {
    $.ajax({
        url: "/SiteVisitCalendar/LoadPreferredTime",
        type: "GET",
        data: { selectedDate: selectedDate },
        success: function (data) {
            $('#dataContainer').html(data);
        },
        error: function (xhr, status, error) {
            console.error("Error fetching child dropdown data:", error);
        }
    });
}

function SelectedValueTime(ddlObject) {
    //Selected value of dropdownlist
    var selectedValue = ddlObject.value;
    //Selected text of dropdownlist
    var selectedText = ddlObject.options[ddlObject.selectedIndex].innerHTML;

    document.getElementById("preftimeId").value = selectedValue;
    document.getElementById("PreferredTimeText").value = selectedText;
}

function SelectedValueSiteProject(ddlObject) {
    var selectedValue = ddlObject.value;
    document.getElementById("projectid").value = selectedValue;
}

document.getElementById("btn_submit").addEventListener("click", function (e) {
    e.preventDefault();

    let missingFields = [];
    const email = $('#txtEmailAddress').val();
    const contactnumber = $('#txtContactNumber').val();

    if (!document.getElementById("dlist_pftime").value) {
        missingFields.push("Preferred Time");
    }
    if (!document.getElementById("dlist_site_project").value) {
        missingFields.push("Preferred Project");
    }
    if (!document.getElementById("txtFullName").value) {
        missingFields.push("Full Name");
    }
    if (!email) {
        missingFields.push("Email Address");
    }
    else {
        if (IsEmail(email) === false) {
            missingFields.push("Invalid Email Address : " + email);
        }
    }
    
    if (!contactnumber) {
        missingFields.push("Contact Number");
    }
    else {
        if (IsContact(contactnumber) === false) {
            missingFields.push("Invalid Contact Number : " + contactnumber);
        }
    }

    if (document.getElementById("chkAgree").checked == false) {
        missingFields.push("Terms and conditions");
    }

    if (missingFields.length > 0) {
        const message = "Please fill in the following required field(s):<br><ul style='padding-left: 20px; text-align: left;'>" +
            missingFields.map(field => `<li><strong>${field}</strong></li>`).join("") +
            "</ul>";
        document.getElementById("validationMessage").innerHTML = message;
        document.getElementById("validationModal").style.display = "flex";
    } else {
        document.getElementById("submitModal").style.display = "flex";
    }
});

function closeModal() {
    document.getElementById("validationModal").style.display = "none";
}

function closeSubmitModal() {
    document.getElementById("submitModal").style.display = "none";
}

document.getElementById("btn_ok").addEventListener("click", function (e) {
    e.preventDefault();

    var dataModel = {
        Id: 0,
        PreferredTimeId: document.getElementById("dlist_pftime").value,
        ProjectCode: document.getElementById("dlist_site_project").value,
        FullName: document.getElementById("txtFullName").value,
        ContactNumber: document.getElementById("txtContactNumber").value,
        DateScheduled: document.getElementById("selectedDate").value,
        EmailAddress: document.getElementById("txtEmailAddress").value,
        IsAgree: document.getElementById("chkAgree").checked,
        PreferredTimeText: document.getElementById("PreferredTimeText").value
    };
    
    fetch('/SiteVisitCalendar/Submit', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json' // Or 'application/x-www-form-urlencoded'
        },
        body: JSON.stringify(dataModel) // For JSON data
        // body: new URLSearchParams(data) // For URL-encoded form data
    })
        .then(response => response.json()) // Or response.text() depending on expected response
        .then(result => {
            //window.location.replace("/SiteVisitCalendar/SuccessPage");
            document.getElementById("successModal").style.display = "flex";
        })
        .catch(error => {
            console.error('Error:', error);
        });

    closeSubmitModal();
});

$(document).ready(function () {
    var $myCheckbox = $('#chkAgree');
    var $myButton = $('#btn_submit');

    // Function to update button state based on checkbox
    function updateButtonState() {
        if ($myCheckbox.is(':checked')) {
            $myButton.removeAttr('disabled'); // Enable the button
            $myButton.css('background-color','#5d85d5');
        } else {
            $myButton.attr('disabled', 'disabled'); // Disable the button
            $myButton.css('background-color', 'gray');
        }
    }

    // Call the function on page load to set initial state
    updateButtonState();

    // Attach an event listener to the checkbox's change event
    $myCheckbox.on('change', function () {
        updateButtonState();
    });
});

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