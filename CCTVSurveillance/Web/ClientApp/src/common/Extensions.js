import moment from 'moment';

function formatNumberComma(number) {
    if (number) {
        number = number.toString().replace(',', '');
        return number.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
    } else {
        return '0';
    }
}

function convertToLocalDateTime(timestamp) {
    if (!timestamp) return '';

    return moment(timestamp).format('DD/MM/YYYY hh:mm A');
}


function getFormatedDate(_date, _formate) {
    if (!_date) {
        return '';
    }
    return moment(_date).format(_formate)
}

function getFormatTime(strDate) {
    if (!strDate)
        return '';
    else
        return moment(strDate).format('h:mm A');
}

function eventType (eventType) {
    const eventMap = {
        VMD: "Motion Detection",
        alarmResult: "Face Detection",
        linedetection: "Line Detection",
        fielddetection: "Intrusion Detection",
    };

    return eventMap[eventType] || "";
};

function allowedAttachmentsImages() {

    let arrMessages = [];

    arrMessages["jpg"] = "jpg";
    arrMessages["png"] = "png";
    arrMessages["PNG"] = "PNG";
    arrMessages["jpeg"] = "jpeg";
    arrMessages["JPEG"] = "JPEG";
    return arrMessages;

}

function toCamelCase(str) {
    return str
        .replace(/[^a-zA-Z0-9 ]/g, "")        // remove special chars
        .replace(/\s+(.)/g, (_, chr) => chr.toUpperCase()) // remove spaces and capitalize next letter
        .replace(/^(.)/, (_, chr) => chr.toLowerCase());   // lowercase first letter
}

function formatPhoneNumber(number) {
    if (!number) return "";

    // Extract country code if present
    const match = number.match(/^(\+?\d{1,3})?[-.\s]?(\d{3})[-.\s]?(\d{7})$/);

    if (!match) return number; // Return original if it doesn't match expected format

    const countryCode = match[1] || ""; // Include country code if present
    const part1 = match[2];  // First 3 digits (network code)
    const part2 = match[3];  // Last 7 digits

    return `${countryCode ? countryCode + "-" : ""}${part1}-${part2}`;
}

export {
    formatNumberComma,
    convertToLocalDateTime,
    eventType,
    allowedAttachmentsImages,
    getFormatedDate,
    getFormatTime,
    formatPhoneNumber,
    toCamelCase
}