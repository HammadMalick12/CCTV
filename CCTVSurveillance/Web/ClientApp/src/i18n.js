import i18n from "i18next";
import { initReactI18next } from "react-i18next";

const savedLang = localStorage.getItem("appLanguage") || "en";

i18n.use(initReactI18next).init({
    lng: savedLang, // ✅ Use saved language
    fallbackLng: "en",
    debug: false,
    interpolation: {
        escapeValue: false,
    },
    ns: ["common",
        "login",
        "dashboard",
        "activityHistory",
        "alertHistory",
        "eventHistory",
        "eventHistory",
        "channels",
        "roles",
        "userManagement",
        "emailConfiguration",
        "smsConfiguration",
        "brandConfiguration",
        "changePassword",
        "eventDetails"
    ], // ✅ Declare namespaces
    defaultNS: "login", // ✅ Default namespace
    resources: {
        en: {
            common: require("./locales/en/common.json"),
            login: require("./locales/en/login.json"),
            dashboard: require("./locales/en/dashboard.json"),
            alertHistory: require("./locales/en/alertHistory.json"),
            eventHistory: require("./locales/en/eventHistory.json"),
            activityHistory: require("./locales/en/activityHistory.json"),
            channels: require("./locales/en/channels.json"),
            roles: require("./locales/en/roles.json"),
            userManagement: require("./locales/en/userManagement.json"),
            emailConfiguration: require("./locales/en/emailConfiguration.json"),
            smsConfiguration: require("./locales/en/smsConfiguration.json"),
            brandConfiguration: require("./locales/en/brandConfiguration.json"),
            changePassword: require("./locales/en/changePassword.json"),
            eventDetails: require("./locales/en/eventDetails.json"),
        },
        ur: {
            common: require("./locales/ur/common.json"),
            login: require("./locales/ur/login.json"),
            dashboard: require("./locales/ur/dashboard.json"),
            alertHistory: require("./locales/ur/alertHistory.json"),
            eventHistory: require("./locales/ur/eventHistory.json"),
            activityHistory: require("./locales/ur/activityHistory.json"),
            channels: require("./locales/ur/channels.json"),
            roles: require("./locales/ur/roles.json"),
            userManagement: require("./locales/ur/userManagement.json"),
            emailConfiguration: require("./locales/ur/emailConfiguration.json"),
            smsConfiguration: require("./locales/ur/smsConfiguration.json"),
            brandConfiguration: require("./locales/ur/brandConfiguration.json"),
            changePassword: require("./locales/ur/changePassword.json"),
            eventDetails: require("./locales/ur/eventDetails.json"),
        },
        ar: {
            common: require("./locales/ar/common.json"),
            login: require("./locales/ar/login.json"),
            dashboard: require("./locales/ar/dashboard.json"),
            alertHistory: require("./locales/ar/alertHistory.json"),
            eventHistory: require("./locales/ar/eventHistory.json"),
            activityHistory: require("./locales/ar/activityHistory.json"),
            channels: require("./locales/ar/channels.json"),
            roles: require("./locales/ar/roles.json"),
            userManagement: require("./locales/ar/userManagement.json"),
            emailConfiguration: require("./locales/ar/emailConfiguration.json"),
            smsConfiguration: require("./locales/ar/smsConfiguration.json"),
            brandConfiguration: require("./locales/ar/brandConfiguration.json"),
            changePassword: require("./locales/ar/changePassword.json"),
            eventDetails: require("./locales/ar/eventDetails.json"),
        },
        es: {
            common: require("./locales/es/common.json"),
            login: require("./locales/es/login.json"),
            dashboard: require("./locales/es/dashboard.json"),
            alertHistory: require("./locales/es/alertHistory.json"),
            eventHistory: require("./locales/es/eventHistory.json"),
            activityHistory: require("./locales/es/activityHistory.json"),
            channels: require("./locales/es/channels.json"),
            roles: require("./locales/es/roles.json"),
            userManagement: require("./locales/es/userManagement.json"),
            emailConfiguration: require("./locales/es/emailConfiguration.json"),
            smsConfiguration: require("./locales/es/smsConfiguration.json"),
            brandConfiguration: require("./locales/es/brandConfiguration.json"),
            changePassword: require("./locales/es/changePassword.json"),
            eventDetails: require("./locales/es/eventDetails.json"),
        },
    },
});

export default i18n;
