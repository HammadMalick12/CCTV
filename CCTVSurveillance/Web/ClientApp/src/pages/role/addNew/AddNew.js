import React, { useState, useEffect } from "react";
import {
    Button, Dialog, DialogActions, DialogContent, DialogTitle,
    TextField, Grid, Checkbox, FormControlLabel, CircularProgress,
    Typography, FormControl, FormHelperText, InputLabel, Select, MenuItem,
    Paper, Tabs, Tab, Accordion, AccordionSummary, AccordionDetails
} from "@mui/material";
import ExpandMoreIcon from "@mui/icons-material/ExpandMore";
import { PostDataAPI, GetDataAPI } from "../../../services/APIService";
import { withSnackbar } from "../../../common/alert/withSnackbar";
import { toCamelCase } from "../../../common/Extensions";
import { useTranslation } from "react-i18next";

const AddRoleDialog = ({ handleOpen, handleClose, handleSuccessClose, roleId, ...props }) => {
    const { showMessage } = props;
    const { t } = useTranslation(["roles", "common"]);

    const [tabIndex, setTabIndex] = useState(0);
    const [formData, setFormData] = useState({
        roleId: 0,
        roleName: "",
        roleDescription: "",
        landingPage: "",
        isActive: true,
        roleRights: []
    });

    const [allRights, setAllRights] = useState([]);
    const [pageOptions, setPageOptions] = useState([]);
    const [isLoading, setIsLoading] = useState(false);
    const [errors, setErrors] = useState({});

    const handleChange = (e) => {
        const { name, value, checked, type } = e.target;
        setFormData((prev) => ({ ...prev, [name]: type === "checkbox" ? checked : value }));
    };

    const handlePermissionToggle = (perm) => {
        setFormData((prev) => {
            let updatedRights = [...prev.roleRights];
            const index = updatedRights.findIndex((r) => r.rightId === perm.rightId);
            const isChecked = index >= 0;

            if (isChecked) updatedRights.splice(index, 1);
            else updatedRights.push(perm);

            // Parent toggle logic
            if (perm.parentRightId === 0) {
                const children = allRights.filter((c) => c.parentRightId === perm.rightId);

                if (!isChecked) {
                    const anyChildChecked = children.some((child) =>
                        updatedRights.some((r) => r.rightId === child.rightId)
                    );

                    if (!anyChildChecked) {
                        children.forEach((child) => {
                            if (!updatedRights.some((r) => r.rightId === child.rightId)) {
                                updatedRights.push(child);
                            }
                        });
                    }
                } else {
                    updatedRights = updatedRights.filter((r) => r.parentRightId !== perm.rightId);
                }
            }

            // Child toggle logic
            if (perm.parentRightId !== 0) {
                if (!isChecked) {
                    if (!updatedRights.some((r) => r.rightId === perm.parentRightId)) {
                        const parent = allRights.find((p) => p.rightId === perm.parentRightId);
                        if (parent) updatedRights.push(parent);
                    }
                } else {
                    const siblings = allRights.filter((c) => c.parentRightId === perm.parentRightId);
                    const anySiblingChecked = siblings.some((sib) =>
                        updatedRights.some((r) => r.rightId === sib.rightId)
                    );

                    if (!anySiblingChecked) {
                        updatedRights = updatedRights.filter(
                            (r) => r.rightId !== perm.parentRightId
                        );
                    }
                }
            }

            return { ...prev, roleRights: updatedRights };
        });
    };

    const validateForm = () => {
        let tempErrors = {};
        if (!formData.roleName) tempErrors.roleName = t("errors.roleNameRequired", { ns: "roles" });
        if (!formData.landingPage) tempErrors.landingPage = t("errors.landingPageRequired", { ns: "roles" });
        else if (!formData.roleRights.some((r) => r.rightId == formData.landingPage))
            tempErrors.landingPage = t("errors.landingPageMustBeIncluded", { ns: "roles" });

        setErrors(tempErrors);
        return Object.keys(tempErrors).length === 0;
    };

    const handleSubmit = async () => {
        if (!validateForm()) return;
        setIsLoading(true);
        const payload = { ...formData, landingPage: formData.landingPage ? parseInt(formData.landingPage) : null };

        try {
            const { success, message } = await PostDataAPI("role/addUpdateRole", payload, true);
            setIsLoading(false);
            if (success) handleSuccessClose(t(`messages.${message}`, { ns: "common", defaultValue: message }));
            else showMessage("Error", t(`messages.${message}`, { ns: "common", defaultValue: message }), "error", 4000);
        } catch (err) {
            console.error("Save error:", err);
            setIsLoading(false);
        }
    };

    const loadRole = async () => {
        setIsLoading(true);
        try {
            const { success, data } = await PostDataAPI("role/getRoleById", { roleId });
            if (success && data) setFormData({ ...data, landingPage: data.landingPage?.toString() ?? "" });
        } catch (err) {
            console.error("Load role error:", err);
        }
        setIsLoading(false);
    };

    const loadAllRights = async () => {
        try {
            const { success, data } = await GetDataAPI("role/loadAllRights");
            if (success) {
                setAllRights(data);
                const pageOptions = data
                    .filter((item) => !item.isDeleted && item.parentRightId === 0)
                    .map((item) => ({ value: item.rightId, label: item.rightLabel || item.rightDescription }));
                setPageOptions(pageOptions);
            }
        } catch (err) {
            console.error("Load permissions error:", err);
        }
    };

    useEffect(() => {
        loadAllRights();
        if (roleId) loadRole();
    }, [roleId]);

    const renderPermissions = () => {
        const parents = allRights.filter((item) => item.parentRightId === 0);

        return parents.map((parent) => {
            const children = allRights.filter((c) => c.parentRightId === parent.rightId);

            return (
                <Accordion key={parent.rightId} sx={{ mb: 1 }}>
                    <AccordionSummary expandIcon={<ExpandMoreIcon />}>
                        <FormControlLabel
                            control={
                                <Checkbox
                                    checked={formData.roleRights.some((r) => r.rightId === parent.rightId)}
                                    onChange={() => handlePermissionToggle(parent)}
                                />
                            }
                            label={t("titles." + toCamelCase(parent.rightLabel), { ns: "common" })}
                        />
                    </AccordionSummary>

                    {children.length > 0 && (
                        <AccordionDetails>
                            <Grid container spacing={1}>
                                {children.map((child) => (
                                    <Grid item xs={12} sm={4} key={child.rightId}>
                                        <FormControlLabel
                                            control={
                                                <Checkbox
                                                    checked={formData.roleRights.some((r) => r.rightId === child.rightId)}
                                                    onChange={() => handlePermissionToggle(child)}
                                                />
                                            }
                                            label={t("titles." + toCamelCase(child.rightLabel), { ns: "common" })}
                                        />
                                    </Grid>
                                ))}
                            </Grid>
                        </AccordionDetails>
                    )}
                </Accordion>
            );
        });
    };

    return (
        <Dialog open={handleOpen} onClose={handleClose} maxWidth="md" fullWidth>
            <DialogTitle sx={{ fontWeight: "bold", fontSize: 20 }}>
                {roleId ? t("titles.updateRole", { ns: "roles" }) : t("titles.addRole", { ns: "roles" })}
            </DialogTitle>

            <Tabs value={tabIndex} onChange={(e, v) => setTabIndex(v)} variant="fullWidth">
                <Tab label="Basic Info" />
                <Tab label="Permissions" />
            </Tabs>

            <DialogContent sx={{ p: 2, minHeight: 400 }}>
                {tabIndex === 0 && (
                    <Paper variant="outlined" sx={{ p: 2 }}>
                        <Grid container spacing={2}>
                            <Grid item xs={12} sm={6}>
                                <TextField
                                    name="roleName"
                                    label={t("labels.roleName", { ns: "roles" })}
                                    fullWidth
                                    size="small"
                                    value={formData.roleName}
                                    onChange={handleChange}
                                    error={!!errors.roleName}
                                    helperText={errors.roleName}
                                />
                            </Grid>

                            <Grid item xs={12} sm={6}>
                                <FormControl fullWidth size="small" error={!!errors.landingPage}>
                                    <InputLabel>{t("labels.landingPage", { ns: "roles" })}</InputLabel>
                                    <Select name="landingPage" value={formData.landingPage} onChange={handleChange}>
                                        {pageOptions.map((option) => (
                                            <MenuItem key={option.value} value={option.value}>
                                                {option.label}
                                            </MenuItem>
                                        ))}
                                    </Select>
                                    <FormHelperText>{errors.landingPage}</FormHelperText>
                                </FormControl>
                            </Grid>

                            <Grid item xs={12}>
                                <TextField
                                    name="roleDescription"
                                    label={t("labels.description", { ns: "roles" })}
                                    fullWidth
                                    size="small"
                                    value={formData.roleDescription}
                                    onChange={handleChange}
                                    multiline
                                    rows={3} // You can change rows to 2, 3, 4 as per requirement
                                />
                            </Grid>

                            
                        </Grid>
                    </Paper>
                )}

                {tabIndex === 1 && <div>{renderPermissions()}</div>}
            </DialogContent>

            <DialogActions sx={{ p: 2 }}>
                <Button variant="outlined" onClick={handleClose}>
                    {t("buttons.cancel", { ns: "common" })}
                </Button>
                <Button variant="contained" onClick={handleSubmit} disabled={isLoading}>
                    {isLoading ? <CircularProgress size={24} /> : roleId ? t("buttons.update", { ns: "common" }) : t("buttons.save", { ns: "common" })}
                </Button>
            </DialogActions>
        </Dialog>
    );
};

export default withSnackbar(AddRoleDialog);
