import React, { useState, useEffect, useContext } from "react";
import {
    Box,
    Button,
    TextField,
    Typography,
    Grid,
    InputLabel,
    Paper,
    Fade,
    MenuItem,
    Select
} from "@mui/material";
import { useNavigate, useLocation } from "react-router-dom";
import { useUserDispatch, loginUser } from "../../context/UserContext";
import { BrandingContext } from "../../context/BrandingContext";
import DefaultLogo from "../../assets/img/comon/logo_dark_1.svg";
import loginBg from "../../assets/img/comon/login_image.jpg";
import { useTranslation } from "react-i18next";
import { getLoginTranslatedErrorKey } from "../../common/ErrorMessageMapper";

const LoginPage = () => {
    const { t, i18n } = useTranslation("login");
    const location = useLocation();
    const { branding } = useContext(BrandingContext);
    const queryParams = new URLSearchParams(location.search);
    const loginType = queryParams.get("UserType");

    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState(false);
    const [returnMessage, setReturnMessage] = useState("");
    const [errors, setErrors] = useState({});
    const [language, setLanguage] = useState("en");

    const dispatch = useUserDispatch();
    const navigate = useNavigate();

    useEffect(() => {
        const savedLang = localStorage.getItem("appLanguage") || "en";
        setLanguage(savedLang);
        i18n.changeLanguage(savedLang);
    }, [i18n]);

    const handleLanguageChange = (e) => {
        const selectedLang = e.target.value;
        setLanguage(selectedLang);
        i18n.changeLanguage(selectedLang);
        localStorage.setItem("appLanguage", selectedLang);
    };

    const validateForm = () => {
        const newErrors = {};

        if (!email) {
            newErrors.email = t("emailRequired");
        } else if (!/^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}$/i.test(email)) {
            newErrors.email = t("invalidEmail");
        }

        if (!password) {
            newErrors.password = t("passwordRequired");
        } else if (password.length < 6) {
            newErrors.password = t("passwordMinLength");
        }

        setErrors(newErrors);
        return Object.keys(newErrors).length === 0;
    };

    const handleLogin = async () => {
        if (validateForm()) {
            await loginUser(
                dispatch,
                email,
                password,
                loginType,
                navigate,
                setIsLoading,
                setError,
                setReturnMessage
            );
        }
    };

    return (
        <Grid container sx={{ height: "100vh", overflow: "hidden" }}>
            <Grid
                item
                xs={12}
                md={6}
                component={Paper}
                elevation={8}
                square
                sx={{
                    display: "flex",
                    flexDirection: "column",
                    justifyContent: "center",
                    alignItems: "center",
                    px: 6,
                    py: 8,
                    backgroundColor: "#fafafa",
                    borderTopRightRadius: { md: "20px" },
                    borderBottomRightRadius: { md: "20px" },
                }}
            >
                <Fade in timeout={1000}>
                    <Box textAlign="center" mb={4}>
                        <img
                            src={branding?.logoUrl ? `.${branding.logoUrl}` : DefaultLogo}
                            alt="Logo"
                            style={{ width: 100, marginBottom: 16 }}
                        />
                        <Typography variant="h4" fontWeight="600" color="primary" gutterBottom>
                            {branding?.appName || "SecureView"}
                        </Typography>
                    </Box>
                </Fade>

                <Box width="100%" maxWidth="400px">
                    <InputLabel>{t("select_language")}</InputLabel>
                    <Select
                        fullWidth
                        value={language}
                        onChange={handleLanguageChange}
                        sx={{ mb: 3 }}
                    >
                        <MenuItem value="en">English</MenuItem>
                        <MenuItem value="ur">اردو</MenuItem>
                        <MenuItem value="ar">العربية</MenuItem>
                        <MenuItem value="es">Español</MenuItem>
                    </Select>

                    <InputLabel required>{t("email")}</InputLabel>
                    <TextField
                        fullWidth
                        margin="dense"
                        variant="outlined"
                        value={email}
                        placeholder={t("enterYourEmail")}
                        error={!!errors.email}
                        helperText={errors.email}
                        onChange={(e) => setEmail(e.target.value)}
                    />

                    <InputLabel required sx={{ mt: 2 }}>{t("password")}</InputLabel>
                    <TextField
                        fullWidth
                        margin="dense"
                        type="password"
                        variant="outlined"
                        value={password}
                        placeholder={t("enterYourPassword")}
                        error={!!errors.password}
                        helperText={errors.password}
                        onChange={(e) => setPassword(e.target.value)}
                    />

                    {error && (
                        <Typography color="error" mt={1}>
                            {t(getLoginTranslatedErrorKey(returnMessage))}
                        </Typography>
                    )}

                    <Button
                        variant="contained"
                        fullWidth
                        sx={{ mt: 4, py: 1.3, fontWeight: "bold" }}
                        onClick={handleLogin}
                        disabled={isLoading}
                    >
                        {isLoading ? t("loading") : t("login")}
                    </Button>
                </Box>
            </Grid>

            {/* Right Side Image */}
            <Grid
                item
                xs={false}
                md={6}
                sx={{
                    backgroundImage: `url(${loginBg})`,
                    backgroundSize: "cover",
                    backgroundPosition: "center",
                }}
            />
        </Grid>
    );
};

export default LoginPage;
