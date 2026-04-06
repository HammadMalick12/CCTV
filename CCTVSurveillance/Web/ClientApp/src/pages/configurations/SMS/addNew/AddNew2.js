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
import { PostDataAPI } from "../../../../services/APIService";
import { withSnackbar } from "../../../../common/alert/withSnackbar";

const SMSConfigDialog = ({ handleOpen, handleClose, handleSuccessClose, configId, ...props }) => {
    const { showMessage } = props;

    const [formData, setFormData] = useState({
        configId: 0,
        accountSid: "",
        accountPassword: "",
        fromNo: "",
        countryCode: "",
        ipAddress: "",
        port:"",
        sendSmsEnable: false,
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

    const validateForm = () => {
        let tempErrors = {};

        if (!formData.ipAddress)
            tempErrors.ipAddress = "IP Address is required";
        else if (formData.ipAddress.length > 100)
            tempErrors.ipAddress = "Maximum 100 characters allowed";

        if (!formData.port)
            tempErrors.port = "Account Password is required";
        else if (formData.port.length > 10)
            tempErrors.port = "Maximum 10 characters allowed";

        setErrors(tempErrors);
        return Object.keys(tempErrors).length === 0;
    };

    const handleSubmit = async () => {
        if (!validateForm()) return;

        setIsLoading(true);
        try {
            const { success, message } = await PostDataAPI(
                "configurations/addUpdateSMSConfig",
                formData,
                true
            );
            setIsLoading(false);
            if (success) {
                handleSuccessClose(message);
            } else {
                showMessage("Error", message, "error", 4000);
            }
        } catch (error) {
            setIsLoading(false);
            console.error("SMS config save error:", error);
        }
    };

    const loadConfig = async () => {
        setIsLoading(true);
        try {
            const { success, message, data } = await PostDataAPI(
                "configurations/getSMSConfigById",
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
            <DialogTitle
                className="dialog_blue_button"
                style={{
                    fontSize: 18,
                    fontWeight: 600,
                    paddingTop: 20,
                    paddingBottom: 20,
                    minHeight: 50,
                    display: "flex",
                    alignItems: "center",
                }}
            >
                {configId ? "Update SMS Configuration" : "Add SMS Configuration"}
            </DialogTitle>

            <DialogContent>
                <Grid container spacing={2}>
                    {[
                        {
                            name: "ipAddress",
                            label: "IP Address",
                            placeholder: "Enter IP Address",
                        },
                        {
                            name: "port",
                            label: "Port",
                            placeholder: "Enter Port",
                        },
                    ].map(({ name, label, placeholder, type = "text" }) => (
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
                                inputProps={{ maxLength: name === "port" ? 10 : 100 }}
                            />
                        </Grid>
                    ))}

                    <Grid item xs={12}>
                        <Grid container spacing={2}>
                            <Grid item xs={12} sm={4}>
                                <FormControlLabel
                                    control={
                                        <Checkbox
                                            checked={!!formData.sendSmsEnable}
                                            name="sendSmsEnable"
                                            onChange={handleChange}
                                        />
                                    }
                                    label="Enable SMS Sending"
                                />
                            </Grid>
                            <Grid item xs={12} sm={4}>
                                <FormControlLabel
                                    control={
                                        <Checkbox
                                            checked={!!formData.isDefault}
                                            name="isDefault"
                                            onChange={handleChange}
                                        />
                                    }
                                    label="Is Default"
                                />
                            </Grid>
                            <Grid item xs={12} sm={4}>
                                <FormControlLabel
                                    control={
                                        <Checkbox
                                            checked={!!formData.isActive}
                                            name="isActive"
                                            onChange={handleChange}
                                        />
                                    }
                                    label="Is Active"
                                />
                            </Grid>
                        </Grid>
                    </Grid>
                </Grid>
            </DialogContent>

            <DialogActions>
                <Button onClick={handleClose} className="dialog_blue_outline_button">
                    Cancel
                </Button>
                <Button
                    onClick={handleSubmit}
                    disabled={isLoading}
                    className="dialog_blue_button"
                >
                    {isLoading ? <CircularProgress size={24} /> : configId ? "Update" : "Save"}
                </Button>
            </DialogActions>
        </Dialog>
    );
};

export default withSnackbar(SMSConfigDialog);
