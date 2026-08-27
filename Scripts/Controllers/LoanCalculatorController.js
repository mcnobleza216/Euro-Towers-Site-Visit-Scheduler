const loanTypeDropdown = document.getElementById("loanType");
const yearsDropdown = document.getElementById("years");

function populateYears(loanType) {
    yearsDropdown.innerHTML = "";

    const placeholder = document.createElement("option");
    placeholder.textContent = "-- Select Years of Amortization --";
    placeholder.disabled = true;
    placeholder.selected = true;
    placeholder.hidden = true;
    placeholder.value = "";
    yearsDropdown.appendChild(placeholder);

    if (!loanType) return;

    const type = loanType.toLowerCase();
    const maxYears = type === "bank" ? 15 : 7;

    for (let i = 1; i <= maxYears; i++) {
        const option = document.createElement("option");
        option.value = i;
        option.textContent = `${i} ${i === 1 ? "year" : "years"}`;
        yearsDropdown.appendChild(option);
    }
}

// Page Load
populateYears(null);

// When user selects loan type
loanTypeDropdown.addEventListener("change", function () {
    populateYears(this.value);
});

//RESET BUTTON
document.getElementById("btn_reset").addEventListener("click", function () {
    document.getElementById("project").selectedIndex = 0;
    document.getElementById("unitStyle").selectedIndex = 0;
    document.getElementById("loanType").selectedIndex = 0;
    populateYears(null);

    document.getElementById("downpayment").value = 1;

    document.getElementById("loanAmount").value = "Php 850,000.00";
    document.getElementById("monthlyAmort").value = "Php 25,000.00";
    document.getElementById("monthlyIncome").value = "Php 40,000.00";
});

function showModal(message) {
    document.getElementById("validationMessage").innerText = message;
    document.getElementById("validationModal").style.display = "flex";
}

//COMPUTE BUTTON
document.getElementById("btn_compute").addEventListener("click", function () {
    let missingFields = [];

    if (!document.getElementById("project").value) {
        missingFields.push("Preferred Project");
    }
    if (!document.getElementById("unitStyle").value) {
        missingFields.push("Preferred Unit Style");
    }
    if (!document.getElementById("loanType").value) {
        missingFields.push("Loan Type");
    }
    if (!document.getElementById("years").value) {
        missingFields.push("Years of Amortization");
    }

    if (missingFields.length > 0) {
        const message = "Please fill in the following required field(s):<br><ul style='padding-left: 20px; text-align: left;'>" +
            missingFields.map(field => `<li><strong>${field}</strong></li>`).join("") +
            "</ul>";
        document.getElementById("validationMessage").innerHTML = message;
        document.getElementById("validationModal").style.display = "flex";
    } else {

        alert("COMPUTE");
    }
});

function closeModal() {
    document.getElementById("validationModal").style.display = "none";
}

if ("serviceWorker" in navigator) {
    window.addEventListener("load", function () {
        navigator.serviceWorker.register("/Root/service-worker.js")
            .then(function (registration) {
                console.log("ServiceWorker registration successful with scope: ", registration.scope);
            }, function (err) {
                console.log("ServiceWorker registration failed: ", err);
            });
    });
}