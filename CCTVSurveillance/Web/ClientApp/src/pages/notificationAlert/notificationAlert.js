import React from "react";
import {
    Dialog,
    DialogActions,
    DialogTitle,
    DialogContent,
    DialogContentText,
    Button,
    Typography,
    Box,
    Divider
} from "@mui/material";

// Icons
import ErrorOutlineIcon from "@mui/icons-material/ErrorOutline";
import CheckCircleOutlineIcon from "@mui/icons-material/CheckCircleOutline";
import HelpOutlineIcon from "@mui/icons-material/HelpOutline";
import BlockIcon from "@mui/icons-material/Block";
import { useTranslation } from "react-i18next";
import { IsRTL } from '../Extensions';

// Image
import LogoutShow from './../../assets/img/comon/logout_sure.gif';

const ActionDialog = ({
    title = "confirmation",
    message = "",
    type = "confirm",
    actiondialogOpenClose,
    onClose,
    onSubmit,
    onCancel,
    logoutDialog = false,
    dialogType,
    ...props
}) => {
    const { t } = useTranslation("common");
    const isRTL = IsRTL();
    const handleSubmit = () => {
        onSubmit?.();
        onCancel?.(false);
    };

    const handleClose = () => {
        onCancel?.(false);
    };

    const getIcon = () => {
        const iconProps = { fontSize: "large", sx: { mr: 1 } };
        switch (type) {
            case "warning":
                return <BlockIcon color="warning" {...iconProps} />;
            case "success":
                return <CheckCircleOutlineIcon color="success" {...iconProps} />;
            case "update":
                return <ErrorOutlineIcon color="error" {...iconProps} />;
            case "confirm":
            default:
                return <HelpOutlineIcon color="info" {...iconProps} />;
        }
    };

    return (
        <Dialog
            open={actiondialogOpenClose}
            onClose={(event, reason) => {
                if (reason !== "backdropClick") handleClose();
            }}
            maxWidth="xs"
            fullWidth
            {...props}
        >
            <Box className={dialogType === 'staff' ? 'staffActionDialog' : ''} px={2} py={2}>
                {logoutDialog ? (
                    <Box textAlign="center">
                        <img src={LogoutShow} alt="Logout" width="120" />
                        <Typography variant="h6" mt={2}>{t("messages.comeBackSoon", { ns: "common" })}</Typography>
                        <Typography variant="body2" color="text.secondary">{t("messages.logoutConfirm", { ns: "common" })}</Typography>
                    </Box>
                ) : (
                    <>
                        <Box display="flex" alignItems="center" mb={1}>
                            {getIcon()}
                            <Typography variant="h6" component="h2">
                                {t(`labels.${title}`, { ns: "common" })}
                            </Typography>
                        </Box>
                        <Divider sx={{ mb: 2 }} />
                        <DialogContent sx={{ pt: 0 }}>
                            <DialogContentText>
                                <Box className="actionDialog_content">
                                    {message?.split("<br>").map((item, key) => (
                                        <Typography variant="body2" color="text.secondary" key={key} gutterBottom>
                                            {item}
                                        </Typography>
                                    ))}
                                </Box>
                            </DialogContentText>
                        </DialogContent>
                    </>
                )}

                <DialogActions
                    sx={{
                        justifyContent: "flex-end",
                        mt: 2,
                        gap: isRTL ? 1 : 0
                    }}
                >
                    <Button variant="outlined" onClick={handleClose}>
                        {t("buttons.cancel", { ns: "common" })}
                    </Button>
                    {(type === "update" || type === "confirm") && (
                        <Button variant="contained" color="primary" onClick={handleSubmit}>
                            {logoutDialog ? t("buttons.logOut", { ns: "common" }) : t("buttons.ok", { ns: "common" })}
                        </Button>
                    )}
                </DialogActions>
            </Box>
        </Dialog>
    );
};

export default ActionDialog;
