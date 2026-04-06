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
    InputLabel,
    CircularProgress,
    Box
} from "@mui/material";
import { PostDataAPI } from '../../../../services/APIService';
import { withSnackbar } from '../../../../common/alert/withSnackbar';

const BrandingConfigDialog = ({ handleOpen, handleClose, handleSuccessClose, configId, ...props }) => {
    const { showMessage } = props;

    const [formData, setFormData] = useState({
        configId: 0,
        appName: "",
        tagLine: "",
        brandColor: "",
        logoUrl: "",
        logo: null,
        faviconUrl: "",
        favicon: null,
        footerText: "",
        isDefault: false,
        isActive: true
    });

    const [imagePreview, setImagePreview] = useState({
        logo: "",
        favicon: ""
    });

    const [errors, setErrors] = useState({});
    const [isLoading, setIsLoading] = useState(false);

    const defaultLogo = "https://cdn-icons-png.flaticon.com/512/565/565547.png";
    const defaultFavicon = "https://cdn-icons-png.flaticon.com/512/1828/1828778.png";

    const logoSrc = imagePreview.logo || (formData.logoUrl ? '.' + formData.logoUrl : '') || defaultLogo;
    const faviconSrc = imagePreview.favicon || (formData.faviconUrl ? '.' + formData.faviconUrl : '') || defaultFavicon;

    const handleChange = (e) => {
        const { name, type, value, files, checked } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: type === "checkbox" ? checked : (type === "file" ? files[0] : value)
        }));

        if (type === "file" && files[0] && (name === "logo" || name === "favicon")) {
            setImagePreview(prev => ({
                ...prev,
                [name]: URL.createObjectURL(files[0]),
            }));
        }
    };

    const validateForm = () => {
        let tempErrors = {};

        if (!formData.appName) tempErrors.appName = "Application name is required";
        if (!formData.tagLine) tempErrors.tagLine = "Tag line is required";
        if (formData.tagLine.length > 150) tempErrors.tagLine = "Max 150 characters allowed";
        if (!formData.brandColor) tempErrors.brandColor = "Brand color is required";
        if (formData.brandColor.length > 20) tempErrors.brandColor = "Max 20 characters allowed";
        if (formData.footerText.length > 150) tempErrors.footerText = "Max 150 characters allowed";

        setErrors(tempErrors);
        return Object.keys(tempErrors).length === 0;
    };

    const handleSubmit = async () => {
        if (!validateForm()) return;

        const data = new FormData();
        for (const key in formData) {
            if (formData[key] !== null && formData[key] !== undefined) {
                if ((key === "logo" || key === "favicon") && formData[key] instanceof File) {
                    data.append(key, formData[key]);
                } else {
                    data.append(key, formData[key]);
                }
            }
        }

        setIsLoading(true);
        try {
            const { success, message } = await PostDataAPI("configurations/addUpdateBrandingConfig", data, true, "formData");
            setIsLoading(false);
            if (success) handleSuccessClose(message);
            else showMessage("Error", message, "error", 4000);
        } catch (err) {
            console.error("Save error:", err);
            setIsLoading(false);
        }
    };

    const loadConfig = async () => {
        setIsLoading(true);
        try {
            const { success, data, message } = await PostDataAPI("configurations/getBrandingConfigById", { configId });
            setIsLoading(false);
            if (success && data) {
                setFormData(prev => ({ ...prev, ...data }));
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
                    alignItems: "center"
                }}
            >
                {configId ? "Update Branding Configuration" : "Add Branding Configuration"}
            </DialogTitle>

            <DialogContent>
                <Grid container spacing={2}>
                    {/* Application Name */}
                    <Grid item xs={12} sm={6}>
                        <TextField
                            fullWidth
                            size="small"
                            name="appName"
                            label="Application Name"
                            value={formData.appName}
                            onChange={handleChange}
                            error={!!errors.appName}
                            helperText={errors.appName}
                        />
                    </Grid>

                    {/* Brand Color */}
                    <Grid item xs={12} sm={6}>
                        <InputLabel required sx={{ mb: 1 }}>Brand Color</InputLabel>
                        <Box display="flex" alignItems="center" gap={2}>
                            <input
                                type="color"
                                name="brandColor"
                                value={formData.brandColor}
                                onChange={handleChange}
                                style={{
                                    width: 40,
                                    height: 40,
                                    border: "1px solid #ccc",
                                    borderRadius: 4
                                }}
                            />
                            <TextField
                                fullWidth
                                size="small"
                                name="brandColor"
                                value={formData.brandColor}
                                onChange={handleChange}
                                error={!!errors.brandColor}
                                helperText={errors.brandColor}
                                placeholder="#123456"
                            />
                        </Box>
                    </Grid>

                    {/* Tagline */}
                    <Grid item xs={12}>
                        <TextField
                            fullWidth
                            size="small"
                            name="tagLine"
                            label="Tagline"
                            value={formData.tagLine}
                            onChange={handleChange}
                            error={!!errors.tagLine}
                            helperText={errors.tagLine}
                            placeholder="e.g., Your Trusted Partner in Intelligent Security Solutions"
                        />
                    </Grid>

                    {/* Logo */}
                    <Grid item xs={12} sm={6}>
                        <InputLabel sx={{ mb: 1 }}>Application Logo</InputLabel>
                        <Box display="flex" alignItems="center" gap={2}>
                            <input type="file" name="logo" accept="image/*" onChange={handleChange} />
                            <Box
                                width={60}
                                height={60}
                                border="1px solid #ccc"
                                borderRadius={2}
                                display="flex"
                                alignItems="center"
                                justifyContent="center"
                            >
                                <img
                                    src={logoSrc}
                                    alt="Logo Preview"
                                    style={{ width: "100%", height: "100%", objectFit: "contain" }}
                                />
                            </Box>
                        </Box>
                    </Grid>

                    {/* Favicon */}
                    {/*<Grid item xs={12} sm={6}>*/}
                    {/*    <InputLabel sx={{ mb: 1 }}>Favicon</InputLabel>*/}
                    {/*    <Box display="flex" alignItems="center" gap={2}>*/}
                    {/*        <input type="file" name="favicon" accept="image/*" onChange={handleChange} />*/}
                    {/*        <Box*/}
                    {/*            width={40}*/}
                    {/*            height={40}*/}
                    {/*            border="1px solid #ccc"*/}
                    {/*            borderRadius={2}*/}
                    {/*            display="flex"*/}
                    {/*            alignItems="center"*/}
                    {/*            justifyContent="center"*/}
                    {/*        >*/}
                    {/*            <img*/}
                    {/*                src={faviconSrc}*/}
                    {/*                alt="Favicon Preview"*/}
                    {/*                style={{ width: "100%", height: "100%", objectFit: "contain" }}*/}
                    {/*            />*/}
                    {/*        </Box>*/}
                    {/*    </Box>*/}
                    {/*</Grid>*/}

                    {/* Footer Text */}
                    <Grid item xs={12}>
                        <TextField
                            fullWidth
                            size="small"
                            name="footerText"
                            label="Footer Text"
                            value={formData.footerText}
                            onChange={handleChange}
                            error={!!errors.footerText}
                            helperText={errors.footerText}
                            placeholder="e.g., Powered by Figgers"
                        />
                    </Grid>

                    {/* Checkboxes */}
                    <Grid item xs={12}>
                        <Box display="flex" gap={4}>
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
                        </Box>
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

export default withSnackbar(BrandingConfigDialog);
