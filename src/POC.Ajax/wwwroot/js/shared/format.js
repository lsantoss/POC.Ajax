export function formatDateTime(value) {
    const date = new Date(value);

    if (Number.isNaN(date.getTime()))
        return "";

    const day = pad(date.getDate(), 2);
    const month = pad(date.getMonth() + 1, 2);
    const year = pad(date.getFullYear(), 4);
    const hours = pad(date.getHours(), 2);
    const minutes = pad(date.getMinutes(), 2);

    return `${day}/${month}/${year} ${hours}:${minutes}`;
}

function pad(number, length) {
    return String(number).padStart(length, "0");
}
