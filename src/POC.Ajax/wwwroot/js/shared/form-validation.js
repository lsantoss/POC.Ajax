import { notifyError } from "./notifications.js";

let currentToast = null;

$.validator.setDefaults({ normalizer: value => typeof value === "string" ? value.trim() : value });

export function prepareForm(container) {
    $.validator.unobtrusive.parse(container);
    container.find("form")
        .on("invalid-form", (event, validator) => showMessages(validator.errorList.map(error => error.message)))
        .on("change", ".input-validation-error", event => $(event.currentTarget).valid());
}

export function validateForm(container) {
    const form = container.find("form");
    const isValid = form.valid();

    if (!isValid)
        form.validate().focusInvalid();

    return isValid;
}

function showMessages(messages) {
    currentToast?.hide();
    currentToast = notifyError(messages);
}
