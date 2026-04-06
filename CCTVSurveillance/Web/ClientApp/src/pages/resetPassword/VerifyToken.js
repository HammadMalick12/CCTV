// src/components/ResetPassword/VerifyToken.js
import React, { useEffect, useState, useContext } from "react";
import { useNavigate, useLocation } from "react-router-dom";
import { Grid, Box, Typography, Button } from "@mui/material";
import DefaultLogo from "../../assets/img/comon/logo_dark_1.svg";
import small_icon from "../../assets/img/comon/small_icon.png";
import { BrandingContext } from "../../context/BrandingContext";
import { PostDataAPI } from "../../services/APIService";

const VerifyToken = () => {
    const navigate = useNavigate();
    const location = useLocation();
    const { branding } = useContext(BrandingContext);

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    // Extract token from query parameters
    const queryParams = new URLSearchParams(location.search);
    const token = queryParams.get("token");

    const verifyResetToken = async () => {
        if (!token) {
            setError("Invalid or missing token.");
            setLoading(false);
            return;
        }

        try {
            const { success, message } = await PostDataAPI(
                "user-verification/verifyResetToken",
                { token },
                false, // no userInfo
                "json",
                true   // public API
            );

            if (success) {
                navigate(`/reset-password-form?token=${token}`);
            } else {
                setError(message || "Invalid or expired token.");
            }
        } catch (err) {
            console.error("Token verification failed:", err);
            setError("An error occurred while verifying the token.");
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        verifyResetToken();
    }, []);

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
                        {branding?.tagLine || "Verifying your request..."}
                    </Typography>
                </Box>

                <Box width="100%" maxWidth="400px" textAlign="center">
                    {loading && <Typography>Verifying token, please wait...</Typography>}
                    {error && <Typography color="error">{error}</Typography>}

                    {error && (
                        <Button
                            variant="contained"
                            color="primary"
                            onClick={() => navigate("/forgot-password")}
                            style={{ marginTop: "1rem" }}
                        >
                            Try Again
                        </Button>
                    )}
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

export default VerifyToken;
