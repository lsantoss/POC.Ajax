import { getHtml, postJson, RequestError } from "../shared/http.js";
import { notifyError, notifyInfo, notifySuccess } from "../shared/notifications.js";
import { addToCreateList, getCreateList, resetCreateList } from "./create-list.js";
import { clearCustomerForm, readCustomer, readCustomerId, readGenderDescription } from "./customer-form.js";

const container = $("#div-container-crud");

const actions = {
    "show-list": showList,
    "show-create": showCreate,
    "show-edit": button => showCustomer("Edit", button.dataset.id),
    "show-details": button => showCustomer("Details", button.dataset.id),
    "show-delete": button => showCustomer("Delete", button.dataset.id),
    "add-to-create-list": addCustomerToCreateList,
    "create": createCustomers,
    "edit": editCustomer,
    "delete": deleteCustomer
};

let isRunning = false;

container.on("click", "[data-action]", event => run(event.currentTarget));

async function run(button) {
    if (isRunning)
        return;

    isRunning = true;

    try {
        await actions[button.dataset.action](button);
    }
    catch (error) {
        if (!(error instanceof RequestError))
            throw error;

        notifyError(error.message);
    }
    finally {
        isRunning = false;
    }
}

async function showView(url) {
    container.html(await getHtml(url));
}

async function showCustomer(view, id) {
    try {
        await showView(`/Customer/${view}/${id}`);
    }
    catch (error) {
        if (error.status !== 404)
            throw error;

        notifyError(error.message);
        await showList();
    }
}

function showList() {
    return showView("/Customer/List");
}

async function showCreate() {
    await showView("/Customer/Create");
    resetCreateList();
}

function addCustomerToCreateList() {
    const customer = readCustomer();

    if (customer === null) {
        notifyRequiredFields();
        return;
    }

    addToCreateList(customer, readGenderDescription());
    clearCustomerForm();
}

async function createCustomers() {
    notifySuccess(await postJson("/Customer/Create", getCreateList()));
    await showList();
}

async function editCustomer() {
    const customer = readCustomer();

    if (customer === null) {
        notifyRequiredFields();
        return;
    }

    notifySuccess(await postJson("/Customer/Edit", { id: readCustomerId(), ...customer }));
    await showList();
}

async function deleteCustomer() {
    notifySuccess(await postJson("/Customer/Delete", { id: readCustomerId() }));
    await showList();
}

function notifyRequiredFields() {
    notifyInfo("All fields are mandatory!");
}
