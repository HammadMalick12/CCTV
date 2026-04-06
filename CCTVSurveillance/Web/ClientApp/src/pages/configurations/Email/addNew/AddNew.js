import React, { useState, useEffect } from "react";
import {
    Button,
    Dialog,
    DialogActions,
    DialogContent,
    DialogTitle,
    TextField,
    Grid,
    Checkbox,
    FormControlLabel,
    CircularProgress,
} from "@mui/material";
import { useTranslation } from "react-i18next"; // ✅ Import i18n
import { PostDataAPI } from "../../../../services/APIService";
import { withSnackbar } from "../../../../common/alert/withSnackbar";

const EmailConfigDialog = ({
    handleOpen,
    handleClose,
    handleSuccessClose,
    configId,
    ...props
}) => {
    const { showMessage } = props;
    const { t } = useTranslation(["common", "emailConfiguration"]);

    const [formData, setFormData] = useState({
        configId: 0,
        emailFrom: "",
        smtpHost: "",
        smtpPort: 587,
        smtpUser: "",
        smtpPass: "",
        sendEmailEnable: false,
        adminEmail: "",
        configEmail: "",
        isDefault: false,
        isActive: true,
    });

    const [errors, setErrors] = useState({});
    const [isLoading, setIsLoading] = useState(false);

    const handleChange = (e) => {
        const { name, type, checked, value } = e.target;
        setFormData((prev) => ({
            ...prev,
            [name]: type === "checkbox" ? checked : value,
        }));
    };

    const validateEmail = (email) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);

    const validateForm = () => {
        let tempErrors = {};

        if (!formData.emailFrom)
            tempErrors.emailFrom = t("errors.emailRequired", { ns:"emailConfiguration"});
        else if (!validateEmail(formData.emailFrom))
            tempErrors.emailFrom = t("errors.invalidEmail", { ns: "emailConfiguration" });
        else if (formData.emailFrom.length > 100)
            tempErrors.emailFrom = t("errors.maxChars", { ns: "emailConfiguration" });

        if (!formData.smtpHost)
            tempErrors.smtpHost = t("errors.smtpHostRequired", { ns: "emailConfiguration" });
        else if (formData.smtpHost.length > 100)
            tempErrors.smtpHost = t("errors.maxChars");

        if (!formData.smtpPort)
            tempErrors.smtpPort = t("errors.smtpPortRequired", { ns: "emailConfiguration" });

        if (!formData.smtpUser)
            tempErrors.smtpUser = t("errors.smtpUserRequired", { ns: "emailConfiguration" });
        else if (formData.smtpUser.length > 100)
            tempErrors.smtpUser = t("errors.maxChars", { ns: "emailConfiguration" });

        if (!formData.smtpPass)
            tempErrors.smtpPass = t("errors.smtpPassRequired", { ns: "emailConfiguration" });
        else if (formData.smtpPass.length > 100)
            tempErrors.smtpPass = t("errors.maxChars", { ns: "emailConfiguration" });

        if (formData.adminEmail) {
            if (!validateEmail(formData.adminEmail))
                tempErrors.adminEmail = t("errors.invalidEmail", { ns: "emailConfiguration" });
            else if (formData.adminEmail.length > 100)
                tempErrors.adminEmail = t("errors.maxChars", { ns: "emailConfiguration" });
        }

        if (formData.configEmail) {
            if (!validateEmail(formData.configEmail))
                tempErrors.configEmail = t("errors.invalidEmail", { ns: "emailConfiguration" });
            else if (formData.configEmail.length > 100)
                tempErrors.configEmail = t("errors.maxChars", { ns: "emailConfiguration" });
        }

        setErrors(tempErrors);
        return Object.keys(tempErrors).length === 0;
    };

    const handleSubmit = async () => {
        if (!validateForm()) return;

        setIsLoading(true);
        try {
            const { success, message } = await PostDataAPI(
                "configurations/addUpdateEmailConfig",
                formData,
                true
            );
            setIsLoading(false);

            if (success) {
                handleSuccessClose(
                    configId
                        ? t("messages.recordUpdated", { ns: "common" })
                        : t("messages.recordAdded", { ns: "common" })
                );
            } else {
                showMessage(t("labels.error", { ns: "common" }), t("messages.unexpectedError", { ns: "common" }), "error", 4000);
            }
        } catch (error) {
            setIsLoading(false);
            console.error("Email config save error:", error);
            showMessage(t("labels.error", { ns: "common" }), t("messages.unexpectedError", { ns: "common" }), "error", 4000);
        }
    };

    const loadConfig = async () => {
        setIsLoading(true);
        try {
            const { success, message, data } = await PostDataAPI(
                "configurations/getEmailConfigById",
                { configId },
                true
            );
            setIsLoading(false);
            if (success && data) {
                setFormData(data);
            } else {
                showMessage("Error", message, "error", 4000);
            }
        } catch (err) {
            setIsLoading(false);
            console.error("Load config error:", err);
        }
    };

    useEffect(() => {
        if (configId) loadConfig();
    }, [configId]);

    return (
        <Dialog open={handleOpen} onClose={handleClose} maxWidth="md" fullWidth>
            <DialogTitle className="dialog_blue_button" style={{ fontSize: 18, fontWeight: 600, paddingTop: 20, paddingBottom: 20, display: "flex", alignItems: "center" }}>
                {configId ? t("titles.updateEmailConfig", { ns: "emailConfiguration" }) : t("titles.addEmailConfig", { ns: "emailConfiguration" })}
            </DialogTitle>

            <DialogContent>
                <Grid container spacing={2}>
                    {[
                        {
                            name: "emailFrom",
                            label: t("labels.emailFrom", { ns: "emailConfiguration" }),
                            type: "email",
                            placeholder: t("placeholders.emailFrom", { ns: "emailConfiguration" })
                        },
                        {
                            name: "smtpHost",
                            label: t("labels.smtpHost", { ns: "emailConfiguration" }),
                            placeholder: t("placeholders.smtpHost", { ns: "emailConfiguration" })
                        },
                        {
                            name: "smtpPort",
                            label: t("labels.smtpPort", { ns: "emailConfiguration" }),
                            type: "number",
                            placeholder: t("placeholders.smtpPort")
                        },
                        {
                            name: "smtpUser",
                            label: t("labels.smtpUser", { ns: "emailConfiguration" }),
                            type: "email",
                            placeholder: t("placeholders.smtpUser")
                        },
                        {
                            name: "smtpPass",
                            label: t("labels.smtpPass", { ns: "emailConfiguration" }),
                            type: "password",
                            placeholder: t("placeholders.smtpPass", { ns: "emailConfiguration" })
                        },
                        {
                            name: "adminEmail",
                            label: t("labels.adminEmail", { ns: "emailConfiguration" }),
                            type: "email",
                            placeholder: t("placeholders.adminEmail", { ns: "emailConfiguration" })
                        },
                        {
                            name: "configEmail",
                            label: t("labels.configEmail", { ns: "emailConfiguration" }),
                            type: "email",
                            placeholder: t("placeholders.configEmail", { ns: "emailConfiguration" })
                        },
                    ].map(({ name, label, type = "text", placeholder }) => (
                        <Grid item xs={12} sm={6} key={name}>
                            <TextField
                                label={label}
                                fullWidth
                                variant="outlined"
                                size="small"
                                name={name}
                                type={type}
                                value={formData[name]}
                                onChange={handleChange}
                                error={!!errors[name]}
                                helperText={errors[name]}
                                placeholder={placeholder}
                                inputProps={{ maxLength: 100 }}
                            />
                        </Grid>
                    ))}

                    <Grid item xs={12}>
                        <Grid container spacing={2}>
                            <Grid item xs={12} sm={4}>
                                <FormControlLabel
                                    control={<Checkbox checked={!!formData.sendEmailEnable} name="sendEmailEnable" onChange={handleChange} />}
                                    label={t("labels.enableEmailSending", { ns: "emailConfiguration" })}
                                />
                            </Grid>
                            <Grid item xs={12} sm={4}>
                                <FormControlLabel
                                    control={<Checkbox checked={!!formData.isDefault} name="isDefault" onChange={handleChange} />}
                                    label={t("labels.isDefault", { ns: "emailConfiguration" })}
                                />
                            </Grid>
                            <Grid item xs={12} sm={4}>
                                <FormControlLabel
                                    control={<Checkbox checked={!!formData.isActive} name="isActive" onChange={handleChange} />}
                                    label={t("labels.isActive", { ns: "emailConfiguration" })}
                                />
                            </Grid>
                        </Grid>
                    </Grid>
                </Grid>
            </DialogContent>

            <DialogActions>
                <Button onClick={handleClose} className="dialog_blue_outline_button">
                    {t("buttons.cancel", { ns: "common" })}
                </Button>
                <Button onClick={handleSubmit} disabled={isLoading} className="dialog_blue_button">
                    {isLoading ? <CircularProgress size={24} /> : configId ? t("buttons.update", { ns: "common" }) : t("buttons.save", { ns: "common" })}
                </Button>
            </DialogActions>
        </Dialog>
    );
};

export default withSnackbar(EmailConfigDialog);
