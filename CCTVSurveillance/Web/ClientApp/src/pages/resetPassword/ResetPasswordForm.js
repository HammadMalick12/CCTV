import React, { useState, useContext } from "react";
import { Box, Button, TextField, Typography, Grid, InputLabel } from "@mui/material";
import { useNavigate, useLocation } from "react-router-dom";
import DefaultLogo from "../../assets/img/comon/logo_dark_1.svg";
import small_icon from "../../assets/img/comon/small_icon.png";
import { BrandingContext } from "../../context/BrandingContext";
import { PostDataAPI } from "../../services/APIService";

const ResetPassword = () => {
    const location = useLocation();
    const navigate = useNavigate();
    const { branding } = useContext(BrandingContext);

    const queryParams = new URLSearchParams(location.search);
    const token = queryParams.get("token");

    const [newPassword, setNewPassword] = useState("");
    const [confirmPassword, setConfirmPassword] = useState("");
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [isLoading, setIsLoading] = useState(false);
    const [errors, setErrors] = useState({});

    const validateForm = () => {
        debugger
        let newErrors = {};

        if (!newPassword) {
            newErrors.newPassword = "New password is required.";
        } else if (newPassword.length < 6) {
            newErrors.newPassword = "Password must be at least 6 characters.";
        }

        if (!confirmPassword) {
            newErrors.confirmPassword = "Please confirm your password.";
        } else if (newPassword !== confirmPassword) {
            newErrors.confirmPassword = "Passwords do not match.";
        }

        setErrors(newErrors);
        return Object.keys(newErrors).length === 0;
    };

    const handleReset = async () => {
        setError("");
        setSuccess("");

        if (!token) {
            setError("Invalid or missing token.");
            return;
        }

        if (!validateForm()) return;

        setIsLoading(true);

        try {
            debugger

            const response = await PostDataAPI(
                "user-verification/resetPasswordWithToken",
                { token, newPassword },
                false,        // no userInfo
                "json",
                true          // public API (no token)
            );
            if (response.success) {
                setSuccess("Password has been reset successfully. Redirecting to login...");
                setTimeout(() => {
                    navigate("/")
                }, 3000);
            } else {
                setError(response.message || "Something went wrong.");
            }
        } catch (err) {
            setError(err);
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <Grid container style={{ height: "100vh" }}>
            {/* Left Section */}
            <Grid
                item
                xs={12}
                md={6}
                style={{
                    display: "flex",
                    flexDirection: "column",
                    justifyContent: "center",
                    alignItems: "center",
                    padding: "2rem",
                    backgroundColor: "#fff",
                }}
            >
                <Box textAlign="center" mb={2}>
                    <img src={branding?.logoUrl ? `.${branding.logoUrl}` : DefaultLogo} alt="Logo" style={{ width: "100px", marginBottom: "1rem" }} />
                    <Typography variant="h4" component="h1" gutterBottom className="logo_text">
                        {branding?.appName || "SecureView"}
                    </Typography>
                    <Typography variant="subtitle1">
                        {branding?.tagLine || "Reset your password securely"}
                    </Typography>
                </Box>

                <Box width="100%" maxWidth="400px">
                    <div className="login_form">
                        <InputLabel required>New Password:</InputLabel>
                        <TextField
                            variant="outlined"
                            fullWidth
                            margin="normal"
                            type="password"
                            value={newPassword}
                            error={!!errors.newPassword}
                            helperText={errors.newPassword}
                            onChange={(e) => setNewPassword(e.target.value)}
                        />

                        <InputLabel required>Confirm Password:</InputLabel>
                        <TextField
                            variant="outlined"
                            fullWidth
                            margin="normal"
                            type="password"
                            value={confirmPassword}
                            error={!!errors.confirmPassword}
                            helperText={errors.confirmPassword}
                            onChange={(e) => setConfirmPassword(e.target.value)}
                        />

                        {error && <Typography color="error">{error}</Typography>}
                        {success && <Typography color="green">{success}</Typography>}

                        <Button
                            variant="contained"
                            color="primary"
                            fullWidth
                            style={{ marginTop: "1rem" }}
                            onClick={handleReset}
                            disabled={isLoading}
                        >
                            {isLoading ? "Resetting..." : "Reset Password"}
                        </Button>
                    </div>
                </Box>

                <Typography variant="caption" style={{ marginTop: "2rem" }}>
                    Design & Developed by:
                </Typography>
                <img src={small_icon} alt="small-icon" />
            </Grid>

            {/* Right Section */}
            <Grid item xs={12} md={6} className="login-right" />
        </Grid>
    );
};

export default ResetPassword;
