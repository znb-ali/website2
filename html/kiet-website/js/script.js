document.getElementById("welcomeBtn").addEventListener("click", function () {
  document.getElementById("welcomeMsg").textContent =
    "Welcome to Karachi Institute of Economics and Technology!";
});

document.getElementById("inquiryForm").addEventListener("submit", function (e) {
  e.preventDefault();
  var name = document.getElementById("name").value;
  document.getElementById("formMsg").textContent =
    "Thank you, " + name + ". Your inquiry has been received.";
  this.reset();
});
