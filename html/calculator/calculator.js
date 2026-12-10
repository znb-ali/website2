function appendValue() {
    document.getElementById("display").value += valu
}
function clearDisplay() {
    document.getElementById("display").value = "";
}
function deleteLast() {
    let display = document.getElementById("display");
    display.value = display.value.slice(0, -1);
}
function calculate() {
    let display = document.getElementById("display");
    try {
        if (!/^[0-9+\-*/.() ]+$/.test(display.value)) {
            throw new Error("Invalid input");
        }
        let result = Function(
            '"use strict"; return (' + display.value + ')'
        )();
        if (!Number.isFinite(result)) {
            display.value = "Error";
        } else {
            display.value = result;
        }
    } catch {
        display.value = "Error";
    }
}