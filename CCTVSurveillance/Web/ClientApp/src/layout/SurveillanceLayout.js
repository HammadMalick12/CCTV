import React, { useState, useEffect, useContext } from "react";
import {
    AppBar,
    Toolbar,
    Typography,
    CssBaseline,
    Drawer,
    IconButton,
    Box,
    Tooltip,
    Button,
    Badge,
    Popover,
    List,
    ListItem,
    ListItemText,
    Chip
} from "@mui/material";
import MenuIcon from "@mui/icons-material/Menu";
import Sidebar from "./Sidebar";
import SurveillanceSidebar from './SurveillanceSidebar';
import { Outlet, Link, useLocation } from "react-router-dom";
import ChangePasswordDialog from "../common/changePassword/ChangePassword";
import SyncLockIcon from '@mui/icons-material/SyncLock';
import { withSnackbar } from '../common/alert/withSnackbar';
import PersonIcon from '@mui/icons-material/Person';
import NotificationsActiveIcon from "@mui/icons-material/NotificationsActive";
import { GetDataAPI } from '../services/APIService';
import UpdateProfileDialog from "../pages/userManagement/editProfile/EditProfile";
import { GetUserInfo } from '../services/GetUserInfo';
import { useTranslation } from "react-i18next";
import { NotificationContext } from "../NotificationContext";

const expandedWidth = 240;
const collapsedWidth = 100;

function SurveillanceLayout({ ...props }) {
    const { t } = useTranslation("common");
    const { cameraStatusChanged, cameraNotifications } = useContext(NotificationContext);
    const { showMessage } = props;

    let loginUser = JSON.parse(GetUserInfo());
    const [isDriveFull, setIsDriveFull] = useState(false);
    const [isExpanded, setIsExpanded] = useState(window.isMobile ? false : true);
    const [changePasswordDialog, setChangePasswordDialog] = useState(false);
    const [updateProfileDialog, setUpdatePorfileDialog] = useState(false);
    const [userId, setUserId] = useState(0);
    const [anchorEl, setAnchorEl] = useState(null);

    const isNotificationOpen = Boolean(anchorEl);

    const openChangePassword = () => setChangePasswordDialog(true);
    const closeChangePassword = () => setChangePasswordDialog(false);
    const openUpdateProfile = () => {
        setUserId(loginUser.user.userId);
        setUpdatePorfileDialog(true);
    };
    const closeUpdatePorfile = () => setUpdatePorfileDialog(false);

    const handleSuccessClose = (message) => {
        showMessage(t("labels.success"), message, "success", 4000);
        closeChangePassword();
        closeUpdatePorfile();
    };

    const toggleSidebar = () => setIsExpanded(!isExpanded);
    const handleNotificationClick = (event) => setAnchorEl(event.currentTarget);
    const handleNotificationClose = () => setAnchorEl(null);

    const location = useLocation();
    const titles = {
        "/surveillance/dashboard": t("titles.dashboard"),
        "/surveillance/alert-history": t("titles.alertHistory"),
        "/surveillance/event-summary": t("titles.eventSummary"),
        "/surveillance/channels": t("titles.camera"),
        "/surveillance/user-management": t("titles.userManagement"),
        "/surveillance/role-management": t("titles.roleManagement"),
        "/surveillance/configuration-email": t("titles.emailConfiguration"),
        "/surveillance/configuration-sms": t("titles.sMSConfiguration"),
        "/surveillance/configuration-branding": t("titles.brandingConfiguration"),
        "/surveillance/activity-history": t("titles.userActivityHistory")
    };
    const pageTitle = titles[location.pathname] || t("titles.default");

    const checkDriveCapacity = async () => {
        try {
            const { success } = await GetDataAPI('dashboard/checkDriveCapacity');
            if (success) {
                setIsDriveFull(success);
            }
            
        } catch (error) { }
    };

    useEffect(() => {
        checkDriveCapacity();
    }, [cameraStatusChanged]);

    return (
        <>
            {changePasswordDialog && (
                <ChangePasswordDialog
                    type='surveillance'
                    handleOpen={openChangePassword}
                    handleClose={closeChangePassword}
                    handleSuccessClose={handleSuccessClose}
                />
            )}

            {updateProfileDialog && (
                <UpdateProfileDialog
                    handleOpen={openUpdateProfile}
                    handleClose={closeUpdatePorfile}
                    handleSuccessClose={handleSuccessClose}
                    userId={userId}
                />
            )}

            <Box sx={{ display: "flex" }} className='surveillance_layout'>
                <CssBaseline />

                {/* Header */}
                <AppBar
                    className="top_header"
                    position="fixed"
                    sx={{
                        width: `calc(100% - ${isExpanded ? expandedWidth : collapsedWidth}px)`,
                        ml: `${isExpanded ? expandedWidth : collapsedWidth}px`
                    }}
                >
                    <Toolbar>
                        <IconButton color="inherit" edge="start" onClick={toggleSidebar} sx={{ mr: 2 }}>
                            <MenuIcon />
                        </IconButton>
                        <Typography variant="h6" noWrap>
                            {pageTitle}
                        </Typography>

                        <div className="top_right_nav" style={{ marginLeft: "auto" }}>
                            <Box display="flex" alignItems="center" gap={2}>
                                {/* Notification Icon */}
                                <Tooltip title={t("tooltips.notifications")} arrow>
                                    <IconButton color="inherit" onClick={handleNotificationClick}>
                                        <Badge badgeContent={cameraNotifications.length} color="error">
                                            <NotificationsActiveIcon />
                                        </Badge>
                                    </IconButton>
                                </Tooltip>

                                {/* Popover for Notifications */}
                                <Popover
                                    open={isNotificationOpen}
                                    anchorEl={anchorEl}
                                    onClose={handleNotificationClose}
                                    anchorOrigin={{
                                        vertical: 'bottom',
                                        horizontal: 'right',
                                    }}
                                    transformOrigin={{
                                        vertical: 'top',
                                        horizontal: 'right',
                                    }}
                                >
                                    <Box sx={{ width: 300, maxHeight: 400, overflowY: 'auto', p: 1 }}>
                                        {/*<Typography variant="subtitle1" sx={{ px: 2, py: 1 }}>*/}
                                        {/*    {t("labels.notifications")}*/}
                                        {/*</Typography>*/}
                                        <List dense>
                                            {cameraNotifications?.length > 0 ? (
                                                cameraNotifications.map((notification) => (
                                                    <ListItem key={`${notification.cameraId}-${notification.timestamp}`} divider>
                                                        <ListItemText
                                                            primary={
                                                                <>
                                                                    {notification.cameraName}{" "}
                                                                    <Chip
                                                                        label={notification.status}
                                                                        color={notification.status === "Online" ? "success" : "error"}
                                                                        size="small"
                                                                        sx={{ ml: 1 }}
                                                                    />
                                                                </>
                                                            }
                                                            secondary={new Date(notification.timestamp).toLocaleString()}
                                                        />
                                                    </ListItem>
                                                ))
                                            ) : (
                                                <ListItem>
                                                        <ListItemText primary={t("tooltips.noNotifications")} />
                                                </ListItem>
                                            )}
                                        </List>
                                    </Box>
                                </Popover>

                                {/* Profile and Password Buttons */}
                                <Button
                                    variant="outlined"
                                    color="primary"
                                    onClick={openUpdateProfile}
                                    startIcon={<PersonIcon />}
                                    size="small"
                                >
                                    {t("buttons.updateProfile")}
                                </Button>
                                <Button
                                    variant="outlined"
                                    color="primary"
                                    onClick={openChangePassword}
                                    startIcon={<SyncLockIcon />}
                                    size="small"
                                >
                                    {t("buttons.changePassword")}
                                </Button>
                            </Box>
                        </div>
                    </Toolbar>
                </AppBar>

                {/* Sidebar */}
                <Drawer
                    variant="permanent"
                    sx={{
                        width: isExpanded ? expandedWidth : collapsedWidth,
                        transition: "width 0.3s",
                        "& .MuiDrawer-paper": {
                            width: isExpanded ? expandedWidth : collapsedWidth,
                            transition: "width 0.3s"
                        },
                    }}
                    open
                >
                    <SurveillanceSidebar isExpanded={isExpanded} />
                </Drawer>

                {/* Main Content */}
                <Box
                    className="main_container"
                    component="main"
                    sx={{
                        flexGrow: 1,
                        p: 3,
                        width: `calc(100% - ${isExpanded ? expandedWidth : collapsedWidth}px)`,
                        transition: "width 0.3s"
                    }}
                >
                    <Outlet />
                </Box>
            </Box>
        </>
    );
};

export default withSnackbar(SurveillanceLayout);
