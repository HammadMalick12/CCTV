import React, { useState, useEffect } from "react";
import {
    Button, Dialog, DialogActions, DialogContent, DialogTitle, TextField, Grid,
    Checkbox, FormControlLabel, InputLabel, CircularProgress, Box, Tooltip, Typography
} from "@mui/material";
import { PostDataAPI, GetDataAPI } from '../../../services/APIService';
import { withSnackbar } from '../../../common/alert/withSnackbar';
import { GetUserInfo } from '../../../services/GetUserInfo';
import { useTranslation } from "react-i18next";

const AddNewUser = ({ handleOpen, handleClose, handleSuccessClose, userId, ...props }) => {
    const { showMessage } = props;
    const { t } = useTranslation(["userManagement","common"]);
    let loginUser = JSON.parse(GetUserInfo());

    const [formData, setFormData] = useState({
        firstName: "",
        lastName: "",
        emailAddress: "",
        phone: "",
        cnic: "",
        serviceNumber: "",
        userType: "Administrator",
        isNotificationEnable: true,
        status: true,
        password: ""
    });

    const [roles, setRoles] = useState([]);
    const [errors, setErrors] = useState({});
    const [isLoading, setIsLoading] = useState(false);

    const handleChange = (e) => {
        const { name, type, checked, value } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: type === "checkbox" ? checked : value
        }));
    };

    const handlePhoneChange = (e) => {
        let input = e.target.value.replace(/\D/g, '');
        if (input.startsWith('92')) input = '+' + input;
        else if (input.startsWith('0')) input = '+92' + input.slice(1);
        if (input.length > 13) input = input.slice(0, 13);
        const formatted = input.replace(/(\+92)(\d{3})(\d{7})?/, (_, p1, p2, p3) => [p1, p2, p3].filter(Boolean).join('-'));
        setFormData(prev => ({ ...prev, phone: formatted }));
    };

    const handleCNICChange = (e) => {
        let input = e.target.value.replace(/\D/g, '').slice(0, 13);
        const formatted = input.replace(/(\d{5})(\d{7})?(\d{1})?/, (_, p1, p2, p3) => [p1, p2, p3].filter(Boolean).join('-'));
        setFormData(prev => ({ ...prev, cnic: formatted }));
    };

    const validateForm = () => {
        const tempErrors = {};
        if (!formData.firstName) tempErrors.firstName = t("errors.firstName", { ns:"userManagement"});
        if (!formData.lastName) tempErrors.lastName = t("errors.lastName", { ns: "userManagement" });
        if (!formData.emailAddress) tempErrors.emailAddress = t("errors.emailRequired", { ns: "userManagement" });
        else if (!/\S+@\S+\.\S+/.test(formData.emailAddress)) tempErrors.emailAddress = t("errors.emailInvalid", { ns: "userManagement" });
        if (!formData.phone) tempErrors.phone = t("errors.phone", { ns: "userManagement" });
        if (!formData.cnic) tempErrors.cnic = t("errors.cnic", { ns: "userManagement" });
        if (!formData.serviceNumber) tempErrors.serviceNumber = t("errors.serviceNumber", { ns: "userManagement" });
        if (!formData.roleId) tempErrors.roleId = t("errors.roleId", { ns: "userManagement" });

        setErrors(tempErrors);
        return Object.keys(tempErrors).length === 0;
    };

    const handleSubmit = () => {
        if (!validateForm()) return;
        saveUser();
    };

    const saveUser = async () => {
        setIsLoading(true);
        try {
            const { success, message } = await PostDataAPI("user/addUpdateUser", formData, true);
            setIsLoading(false);
            const translatedMessage = t(`messages.${message}`, { ns: "common" });

            if (success) {
                handleSuccessClose(translatedMessage);
            } else {
                showMessage(t("labels.error", { ns: "common" }), translatedMessage, "error", 4000);
            }
        } catch (error) {
            console.error("Add/update user error:", error);
            setIsLoading(false);
        }
    };

    const loadUserRecord = async () => {
        setIsLoading(true);
        try {
            const { success, data, message } = await PostDataAPI("user/getUserById", { userId }, true);
            setIsLoading(false);
            if (success && data) setFormData(data);
            else showMessage("Error", message, "error", 4000);
        } catch (error) {
            console.error("Load user error:", error);
            setIsLoading(false);
        }
    };

    const fetchRoles = async () => {
        try {
            const { success, data, message } = await GetDataAPI("role/loadAllRoles");
            if (success && data?.length > 0) setRoles(data);
            else showMessage("Error", message || "Failed to load roles", "error", 4000);
        } catch (error) {
            console.error("Failed to fetch roles:", error);
        }
    };

    useEffect(() => {
        fetchRoles();
        if (userId) loadUserRecord();
    }, [userId]);

    return (
        <Dialog open={handleOpen} onClose={handleClose} maxWidth="md" fullWidth>
            <DialogTitle className="dialog_blue_button" style={{ fontSize: 18, fontWeight: 600 }}>
                {userId ? t("dialog.updateTitle", { ns: "userManagement" }) : t("dialog.addTitle", { ns: "userManagement" })}
            </DialogTitle>

            <DialogContent>
                <Grid container spacing={2}>
                    {[
                        {
                            name: "firstName",
                            label: t("fields.firstName", { ns: "userManagement" }),
                            placeholder: t("placeholders.firstName", { ns: "userManagement" }),
                            maxLength: 30
                        },
                        {
                            name: "lastName",
                            label: t("fields.lastName", { ns: "userManagement" }),
                            placeholder: t("placeholders.lastName", { ns: "userManagement" }),
                            maxLength: 30
                        },
                        {
                            name: "emailAddress",
                            label: t("fields.emailAddress", { ns: "userManagement" }),
                            placeholder: t("placeholders.emailAddress", { ns: "userManagement" }),
                            maxLength: 50
                        },
                        {
                            name: "serviceNumber",
                            label: t("fields.serviceNumber", { ns: "userManagement" }),
                            placeholder: t("placeholders.serviceNumber", { ns: "userManagement" }),
                            maxLength: 30
                        }
                    ].map(({ name, label, placeholder, maxLength }) => (
                        <Grid item xs={12} sm={6} key={name}>
                            <TextField
                                fullWidth size="small" label={label} name={name} value={formData[name]}
                                onChange={handleChange} placeholder={placeholder} inputProps={{ maxLength }}
                                error={!!errors[name]} helperText={errors[name]}
                            />
                        </Grid>
                    ))}

                    <Grid item xs={12} sm={6}>
                        <TextField
                            fullWidth size="small"
                            label={t("fields.phone", { ns: "userManagement" })}
                            name="phone"
                            value={formData.phone} onChange={handlePhoneChange}
                            placeholder={t("placeholders.phone", { ns: "userManagement" })} inputProps={{ maxLength: 15 }}
                            error={!!errors.phone} helperText={errors.phone}
                        />
                    </Grid>

                    <Grid item xs={12} sm={6}>
                        <TextField
                            fullWidth size="small"
                            label={t("fields.cnic", { ns: "userManagement" })}
                            name="cnic"
                            value={formData.cnic}
                            onChange={handleCNICChange}
                            placeholder={t("placeholders.cnic", { ns: "userManagement" })}
                            inputProps={{ maxLength: 15 }}
                            error={!!errors.cnic}
                            helperText={errors.cnic}
                        />
                    </Grid>

                    <Grid item xs={12} sm={6}>
                        <InputLabel style={{ marginBottom: 8 }}>{t("fields.role", { ns: "userManagement" })}</InputLabel>
                        <TextField
                            select fullWidth size="small"
                            name="roleId"
                            value={formData.roleId || ""}
                            onChange={handleChange}
                            SelectProps={{ native: true }}
                            error={!!errors.roleId}
                            helperText={errors.roleId}
                        >
                            <option
                                value="">{t("placeholders.selectRole", { ns: "userManagement" })}
                            </option>
                            {roles.map(role => (
                                <option key={role.roleId} value={role.roleId}>{role.roleName}</option>
                            ))}
                        </TextField>
                    </Grid>

                    <Grid item xs={12} sm={6}>
                        <Box display="flex" alignItems="center" height="100%" mt={3} gap={3}>
                            <FormControlLabel
                                control={<Checkbox checked={!!formData.isNotificationEnable}
                                    name="isNotificationEnable" onChange={handleChange} />}
                                label={t("checkboxes.enableNotifications", { ns: "userManagement" })}
                            />
                            <FormControlLabel
                                control={<Checkbox checked={!!formData.status}
                                    name="status"
                                    onChange={handleChange}
                                    disabled={userId && loginUser.user.userId === userId} />}
                                label={t("checkboxes.isActive", { ns: "userManagement" })}
                            />
                        </Box>
                    </Grid>
                </Grid>
            </DialogContent>

            <DialogActions>
                <Button onClick={handleClose} className="dialog_blue_outline_button">{t("buttons.cancel", { ns: "common" })}</Button>
                <Button onClick={handleSubmit} className="dialog_blue_button" disabled={isLoading}>
                    {isLoading ? <CircularProgress size={24} /> : userId ? t("buttons.update", { ns: "common" }) : t("buttons.save", { ns: "common" })}
                </Button>
            </DialogActions>
        </Dialog>
    );
};

export default withSnackbar(AddNewUser);
