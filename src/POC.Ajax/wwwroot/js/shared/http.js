const genericErrorMessage = "Sorry, an error occurred during your request.";

let runningRequests = 0;

export class RequestError extends Error {
    constructor(message, status) {
        super(message);
        this.status = status;
    }
}

export function getHtml(url) {
    return request({ url, method: "GET" });
}

export async function postJson(url, data) {
    const response = await request({
        url,
        method: "POST",
        data: JSON.stringify(data),
        dataType: "json",
        contentType: "application/json"
    });

    if (response?.success !== true)
        throw new RequestError(response?.message ?? genericErrorMessage);

    return response.message;
}

async function request(options) {
    showLoader();

    try {
        return await $.ajax(options);
    }
    catch (xhr) {
        throw new RequestError(xhr.responseJSON?.message ?? genericErrorMessage, xhr.status);
    }
    finally {
        hideLoader();
    }
}

function showLoader() {
    runningRequests++;
    $("#div-loader").show();
}

function hideLoader() {
    runningRequests--;

    if (runningRequests === 0)
        $("#div-loader").hide();
}
