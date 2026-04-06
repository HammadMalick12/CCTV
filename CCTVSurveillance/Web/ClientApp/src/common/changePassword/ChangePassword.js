import React, { useState } from "react";
import {
    Dialog,
    DialogTitle,
    DialogContent,
    DialogActions,
    TextField,
    Button,
    Grid,
    CircularProgress
} from "@mui/material";
import { PostDataAPI } from '../../services/APIService';
import { GetUserInfo } from '../../services/GetUserInfo';
import { withSnackbar } from './../../common/alert/withSnackbar';
import { useTranslation } from "react-i18next";

const ChangePasswordDialog = ({ handleOpen, type, handleClose, handleSuccessClose, ...props }) => {
    const { t } = useTranslation(["common", "changePassword"]);
    const loginUser = JSON.parse(GetUserInfo());
    const { showMessage } = props;

    const [password, setPassword] = useState("");
    const [retypePassword, setRetypePassword] = useState("");
    const [error, setError] = useState("");
    const [isLoading, setIsLoading] = useState(false);

    const handlePasswordChange = (e) => {
        setPassword(e.target.value);
        if (retypePassword && e.target.value !== retypePassword) {
            setError(t("passwordsDoNotMatch", { ns:"changePassword"}));
        } else {
            setError("");
        }
    };

    const handleRetypePasswordChange = (e) => {
        setRetypePassword(e.target.value);
        if (password && e.target.value !== password) {
            setError(t("passwordsDoNotMatch", { ns: "changePassword" }));
        } else {
            setError("");
        }
    };

    const handleSubmit = async () => {
        if (password.length < 6) {
            setError(t("passwordMinLength", { ns: "changePassword" }));
            return;
        }
        if (password !== retypePassword) {
            setError(t("passwordsDoNotMatch", { ns: "changePassword" }));
            return;
        }

        setIsLoading(true);
        try {
            const param = { password, userId: loginUser.user.userId };
            const response = await PostDataAPI("user/updatePassword", param, true);
            setIsLoading(false);

            if (response?.success) {
                handleSuccessClose(t("messages.passwordChangedSuccessfully", { ns: "common" }));
            } else {
                setError(response?.message || t("messages.passwordChangeFailed", { ns: "common" }));
            }
        } catch (error) {
            console.error("Error changing password:", error);
            setError(t("messages.passwordChangeError", { ns: "common" }));
            setIsLoading(false);
        }
    };

    return (
        <Dialog
            open={handleOpen}
            onClose={handleClose}
            maxWidth="sm"
            fullWidth
            onKeyDown={(e) => {
                if (e.key === "Enter") {
                    e.preventDefault();
                    handleSubmit();
                }
            }}
        >
            <DialogTitle
                className={type === "staff" ? "dialog_green_button" : "dialog_blue_button"}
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
                {t("changePassword", { ns: "changePassword" })}
            </DialogTitle>

            <DialogContent>
                <Grid container spacing={2}>
                    <Grid item xs={12}>
                        <TextField
                            fullWidth
                            size="small"
                            label={t("newPassword", { ns: "changePassword" })}
                            type="password"
                            value={password}
                            onChange={handlePasswordChange}
                            error={!!error}
                            helperText={error || ""}
                            inputProps={{ maxLength: 50 }}
                        />
                    </Grid>

                    <Grid item xs={12}>
                        <TextField
                            fullWidth
                            size="small"
                            label={t("confirmPassword", { ns: "changePassword" })}
                            type="password"
                            value={retypePassword}
                            onChange={handleRetypePasswordChange}
                            error={!!error}
                            helperText={error || ""}
                            inputProps={{ maxLength: 50 }}
                        />
                    </Grid>
                </Grid>
            </DialogContent>

            <DialogActions>
                <Button
                    onClick={handleClose}
                    className={type === "staff" ? "dialog_green_outline_button" : "dialog_blue_outline_button"}
                >
                    {t("buttons.cancel", { ns: "common" })}
                </Button>
                <Button
                    onClick={handleSubmit}
                    disabled={isLoading}
                    className={type === "staff" ? "dialog_green_button" : "dialog_blue_button"}
                >
                    {isLoading ? <CircularProgress size={24} /> : t("buttons.confirm", { ns: "common" })}
                </Button>
            </DialogActions>
        </Dialog>
    );
};

export default withSnackbar(ChangePasswordDialog);
