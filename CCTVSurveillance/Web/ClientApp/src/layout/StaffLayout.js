import React, { useState, useEffect } from "react";
import {
    AppBar,
    Toolbar,
    Typography,
    CssBaseline,
    Drawer,
    IconButton,
    Box,
    Tooltip,
    Button
} from "@mui/material";
import MenuIcon from "@mui/icons-material/Menu";
import Sidebar from "./Sidebar";
import { Outlet, Link, useLocation } from "react-router-dom";
import ChangePasswordDialog from "../common/changePassword/ChangePassword";
import UpdateProfileDialog from "../surveillance/userManagement/editProfile/EditProfile";
import SyncLockIcon from '@mui/icons-material/SyncLock';
import PersonIcon from '@mui/icons-material/Person';
import NotificationsActiveIcon from "@mui/icons-material/NotificationsActive";
import { withSnackbar } from '../common/alert/withSnackbar';
import { GetDataAPI } from '../services/APIService';
import { GetUserInfo } from '../services/GetUserInfo';
const expandedWidth = 240;
const collapsedWidth = 100;

function Dashboard({ ...props }) {

    let loginUser = JSON.parse(GetUserInfo());
    const [isDriveFull, setIsDriveFull] = useState(false);
    const { showMessage } = props;
    const [isExpanded, setIsExpanded] = useState(window.isMobile ? false : true);

    const [changePasswordDialog, setChangePasswordDialog] = useState(false);
    const [updateProfileDialog, setUpdatePorfileDialog] = useState(false);
    const [userId, setUserId] = useState(0);

    const openChangePassword = () => {
        setChangePasswordDialog(true)
    }

    const closeChangePassword = () => {
        setChangePasswordDialog(false)
    }

    const openUpdateProfile = () => {
        setUserId(loginUser.user.userId)
        setUpdatePorfileDialog(true)
    }

    const closeUpdatePorfile = () => {
        setUpdatePorfileDialog(false)
    }

    const handleSuccessClose = (message) => {
        showMessage("Success", message, "success", 4000)
        closeChangePassword()
        closeUpdatePorfile()
    }

    const toggleSidebar = () => {
        setIsExpanded(!isExpanded);
    };

    const titles = {
        "/staff/dashboard": "Dashboard",
        "/staff/alert-history": "Alert History",
        "/staff/event-summary": "Event Summary",
        "/staff/live-streaming": "Live Streaming",
        "/staff/notification-alert": "Notification Alert"
    };

    const location = useLocation();
    const pageTitle = titles[location.pathname] || "Default Title";

    const checkDriveCapacity = async () => {
        try {
            const { success } = await GetDataAPI('dashboard/checkDriveCapacity');
            setIsDriveFull(success)
        } catch (error) {
        }
    };

    useEffect(() => {
        checkDriveCapacity();
    }, []);

    return (
        <>
            {changePasswordDialog ?
                <ChangePasswordDialog
                    type="staff"
                    handleOpen={openChangePassword}
                    handleClose={closeChangePassword}
                    handleSuccessClose={handleSuccessClose}
                >
                </ChangePasswordDialog> : ''}

            {updateProfileDialog ?
                <UpdateProfileDialog
                    handleOpen={openUpdateProfile}
                    handleClose={closeUpdatePorfile}
                    handleSuccessClose={handleSuccessClose}
                    userId={userId}
                >
                </UpdateProfileDialog> : ''}


            <Box sx={{ display: "flex" }} className='staff_layout'>
                <CssBaseline />

                {/* Header Area */}
                <AppBar className="top_header" position="fixed"
                    sx={{ width: `calc(100% - ${isExpanded ? expandedWidth : collapsedWidth}px)`, ml: `${isExpanded ? expandedWidth : collapsedWidth}px` }}>
                    <Toolbar>
                        <IconButton color="inherit" edge="start" onClick={toggleSidebar} sx={{ mr: 2 }}>
                            <MenuIcon />
                        </IconButton>
                        <Typography variant="h6" noWrap>
                            {pageTitle}
                        </Typography>
                        <div className="top_right_nav">

                            <Box display="flex" alignItems="center" gap={2}>
                                {isDriveFull && (
                                    <Tooltip title="Drive is full! Please clean your drive." arrow>
                                        <NotificationsActiveIcon color="error" className="blinkNotification" />
                                    </Tooltip>
                                )}

                                <Button
                                    variant="outlined"
                                    color="primary"
                                    onClick={openUpdateProfile}
                                    startIcon={<PersonIcon />}
                                    size="small"
                                >
                                    Update Profile
                                </Button>

                                <Button
                                    variant="outlined"
                                    color="primary"
                                    onClick={openChangePassword}
                                    startIcon={<SyncLockIcon />}
                                    size="small"
                                >
                                    Change Password
                                </Button>
                            </Box>

                        </div>
                    </Toolbar>
                </AppBar>
                {/* Header Area */}


                {/* Side navigation Area */}
                <Drawer
                    variant="permanent"
                    sx={{
                        width: isExpanded ? expandedWidth : collapsedWidth,
                        transition: "width 0.3s",
                        "& .MuiDrawer-paper": { width: isExpanded ? expandedWidth : collapsedWidth, transition: "width 0.3s" },
                    }}
                    open
                >
                    <Sidebar isExpanded={isExpanded} />
                </Drawer>
                {/* Side navigation Area */}


                {/* Main Content */}
                <Box className="main_container" component="main" sx={{ flexGrow: 1, p: 3, width: `calc(100% - ${isExpanded ? expandedWidth : collapsedWidth}px)`, transition: "width 0.3s" }}>
                    <Outlet />
                </Box>
                {/* Main Content */}
            </Box>
        </>
    );
};

export default withSnackbar(Dashboard);
