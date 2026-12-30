export function readCustomer() {
    return {
        name: $("#Name").val().trim(),
        birth: $("#Birth").val(),
        gender: Number($("#Gender").val())
    };
}

export function readCustomerId() {
    return Number($("#Id").val());
}

export function readGenderDescription() {
    return $("#Gender option:selected").text();
}

export function clearCustomerForm() {
    $("#Name").closest("form")[0].reset();
}
