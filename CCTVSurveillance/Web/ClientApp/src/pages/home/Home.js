import React, { useState, useEffect, useContext } from "react";
import { Box, Button, TextField, Typography, Grid } from "@mui/material";
import { Link, useNavigate } from "react-router-dom";
import { useUserDispatch, loginUser } from "../context/UserContext";
import styles from './Home.module.css'


import Logo_dark from "./../assets/img/comon/logo_dark_1.svg";

import staff_logo from './../assets/img/comon/staff_logo.svg';
import surveillance_logo from './../assets/img/comon/surveillance_logo.svg';
import management_logo from './../assets/img/comon/management_logo.svg';
import { BrandingContext } from "../context/BrandingContext"; 


const HomePage = () => {
    const navigate = useNavigate();
    const { branding } = useContext(BrandingContext); 


    useEffect(() => {
        const userInfo = JSON.parse(sessionStorage.getItem("user_info"));
        if (userInfo && userInfo.user.userType) {
            switch (userInfo.user.userType) {
                case "Staff":
                    navigate("/staff/dashboard");
                    break;
                case "Administrator":
                    navigate("/surveillance/dashboard");
                    break;
                case "Executive":
                    navigate("/surveillance/dashboard");
                    break;
                default:
                    navigate("/"); // Default dashboard
                    break;
            }
        }
    }, [navigate]);
    return (
        <div className={styles.homepage_container}>
            <div>
                <Grid container>
                    <Grid item xs={12} md={12}>
                        <Box textAlign="center" mb={2}>
                            <img src={Logo_dark} alt="Logo" style={{ width: "80px", marginBottom: "1rem" }} />
                            <Typography variant="h4" component="h1" gutterBottom className="logo_text">
                                {branding?.appName || "SecureView"}
                            </Typography>
                            <Typography variant="subtitle1">
                                {branding?.tagLine || " Your Trusted Partner in Intelligent Security Solutions"}
                            </Typography>
                        </Box>
                    </Grid>
                </Grid>
            </div>

            <div>
                <Grid container spacing={2}>
                    <Grid item xs={12} sm={12} md={4} lg={4}>
                        <div className={styles.login_boxes}>
                            <div className={styles.logo}>
                                <img src={management_logo} />
                            </div>
                            <Link to='/login?UserType=Staff'>
                                <Button>Staff Login</Button>
                            </Link>
                        </div>
                    </Grid>
                    <Grid item xs={12} sm={12} md={4} lg={4}>
                        <div className={styles.login_boxes}>
                            <div className={styles.logo}>
                                <img src={surveillance_logo} />
                            </div>
                            <Link to='/login?UserType=Administrator'>
                                <Button>Surveillance Login</Button>
                            </Link>
                        </div>
                    </Grid>
                    <Grid item xs={12} sm={12} md={4} lg={4}>
                        <div className={styles.login_boxes}>
                            <div className={styles.logo}>
                                <img src={staff_logo} />
                            </div>
                            <Link to='/executive-login?UserType=Executive'>
                                <Button>Executive Login</Button>
                            </Link>
                        </div>
                    </Grid>
                </Grid>
            </div>

        </div>
    )
}

export default HomePage;
