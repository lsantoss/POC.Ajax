export function readCustomer() {
    const name = $("#Name").val().trim();
    const birth = $("#Birth").val();
    const gender = $("#Gender").val();

    if (name === "" || birth === "" || gender === "")
        return null;

    return { name, birth, gender: Number(gender) };
}

export function readCustomerId() {
    return Number($("#Id").val());
}

export function readGenderDescription() {
    return $("#Gender option:selected").text();
}

export function clearCustomerForm() {
    $("#Name, #Birth, #Gender").val("");
}
