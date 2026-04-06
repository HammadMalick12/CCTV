export const getLoginTranslatedErrorKey = (message) => {
    const lowerMsg = message.toLowerCase();

    if (lowerMsg.includes("incorrect")) return "invalidCredentials";
    if (lowerMsg.includes("not confirmed")) return "emailNotConfirmed";
    if (lowerMsg.includes("not active")) return "accountNotActive";
    if (lowerMsg.includes("locked")) return "accountLocked";

    return "defaultError";
};