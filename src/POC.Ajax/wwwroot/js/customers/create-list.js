import { formatDateTime } from "../shared/format.js";

let customers = [];

export function resetCreateList() {
    customers = [];
}

export function getCreateList() {
    return customers;
}

export function addToCreateList(customer, genderDescription) {
    const body = $("#tbody-create-list");

    if (customers.length === 0)
        body.empty();

    customers.push(customer);

    // The name is typed by the user, so it must be written with text(), never with html().
    body.append($("<tr>").append(
        $("<td>").text(customer.name),
        $("<td>").text(formatDateTime(customer.birth)),
        $("<td>").text(genderDescription)
    ));

    $("#btn-create").prop("disabled", false);
}
