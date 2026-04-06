import React, { useState,useEffect } from "react";
import { Box, Button, TextField, Typography, Grid, InputLabel } from "@mui/material";
import { useNavigate, useLocation } from "react-router-dom";
import { useUserDispatch, loginUser } from "../../context/UserContext";
import executive_logo from '../../assets/img/comon/executive_logo.png';
import { useTranslation } from "react-i18next";

const ExecutiveLoginPage = ({...props}) => {
    const { t } = useTranslation();
    const location = useLocation();
    const queryParams = new URLSearchParams(location.search);
    const loginType = queryParams.get("UserType");
    // State for form input
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState(false);
    const [returnMessage, setReturnMessage] = useState("");
    var dispatch = useUserDispatch(); // Get dispatch function
    const [errors, setErrors] = useState({});

    const navigate = useNavigate();

    const validateForm = () => {
        let newErrors = {};

        if (!email) {
            newErrors.email = "Email is required.";
        } else if (!/^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}$/i.test(email)) {
            newErrors.email = "Invalid email format.";
        }

        if (!password) {
            newErrors.password = "Password is required.";
        } else if (password.length < 6) {
            newErrors.password = "Password must be at least 6 characters.";
        }

        setErrors(newErrors);
        return Object.keys(newErrors).length === 0;
    };

    const handleKeyDown = (event) => {
        if (event.key === "Enter") {
            event.preventDefault(); // Prevent form submission (if inside a form)
            handleLogin(); // Trigger the button click
        }
    };

    const handleLogin = async () => {
        if (validateForm()) {
            await loginUser(dispatch, email, password, loginType, navigate, setIsLoading, setError, setReturnMessage);
        }
    };
    useEffect(() => {
        const userInfo = JSON.parse(sessionStorage.getItem("user_info"));
        if (userInfo) {
            navigate("/surveillance/dashboard");
        }
    }, []);

    return (
        <Grid container style={{ height: "100vh" }}>
            {/* Left Section */}
            <Grid item xs={12} md={6} className="exe_login_left">
                <img src={executive_logo} className="logo" />
            </Grid>
            {/* Roght Section */}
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
                    backgroundColor: "#3D3D3D",
                }}
            >
                <div className="exective_login_form">

                    <h4>Login</h4>

                    <p>Access your surveillance system securely</p>

                    {/* Login Form */}
                    <Box width="100%" maxWidth="500px">
                        <div className="login_form">
                            <InputLabel required>Email:</InputLabel>
                            <TextField
                                variant="outlined"
                                fullWidth
                                margin="normal"
                                value={email}
                                placeholder="Email"
                                error={!!errors.email}
                                helperText={errors.email}
                                onChange={(e) => setEmail(e.target.value)}
                            />
                            <InputLabel required>Password:</InputLabel>
                            <TextField
                                variant="outlined"
                                fullWidth
                                margin="normal"
                                type="password"
                                value={password}
                                placeholder="Password"
                                error={!!errors.password}
                                helperText={errors.password}
                                onChange={(e) => setPassword(e.target.value)}
                            />
                            {error && <Typography color="error">{returnMessage}</Typography>}
                            <Button
                                variant="contained"
                                fullWidth
                                style={{ marginTop: "1rem" }}
                                onClick={handleLogin}
                                disabled={isLoading}
                                onKeyDown={handleKeyDown}
                            >
                                {isLoading ? "Signing in..." : "Sign In"}
                            </Button>
                        </div>
                    </Box>
                </div>


            </Grid>


        </Grid>
    );
};

export default ExecutiveLoginPage;
