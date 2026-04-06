import React, { useState, useContext } from "react";
import {
    AppBar,
    Toolbar,
    Typography,
    CssBaseline,
    Drawer,
    List,
    ListItem,
    ListItemText,
    Grid,
    Box,
    Divider,
} from "@mui/material";
import { Outlet, Link, useLocation, useNavigate } from "react-router-dom";
import DefaultLogo from './../assets/img/comon/logo.svg'
import DashboardIcon from '@mui/icons-material/Dashboard';
import WarningIcon from '@mui/icons-material/Warning';
import WarningAmberIcon from '@mui/icons-material/WarningAmber';
import TextSnippetIcon from '@mui/icons-material/TextSnippet';
import PowerSettingsNewIcon from '@mui/icons-material/PowerSettingsNew';
import { useUserDispatch, signOut } from "../context/UserContext";
import { GetUserInfo } from '../services/GetUserInfo';
import ActionDialog from './../common/actionDialog/ActionDialog';
import NotificationsActiveIcon from '@mui/icons-material/NotificationsActive';
import { BrandingContext } from "../context/BrandingContext";

function Sidebar({ isExpanded, ...props }) {
    const location = useLocation(); // Get the current URL path
    const { branding } = useContext(BrandingContext); 
    var userDispatch = useUserDispatch();
    const navigate = useNavigate(); // Get the navigate function
    let user_info = JSON.parse(GetUserInfo());
    const Navigation = [
        {
            label: 'Dashboard',
            link: '/staff/dashboard',
            icon: <DashboardIcon />,
        },
        {
            label: 'Alert History',
            link: '/staff/alert-history',
            icon: <WarningAmberIcon />
        },
        {
            label: 'Event Summary',
            link: '/staff/event-summary',
            icon: <TextSnippetIcon />
        },

        //{
        //    label: 'Live Streaming',
        //    link: '/staff/live-streaming',
        //    icon: <OndemandVideoIcon />
        //},
        {
            label: 'Notifications',
            link: '/staff/notification-alert',
            icon: <NotificationsActiveIcon />
        }
    ]

    const [actiondialogState, setActionDialogState] = useState({
        showHide: false, type: "confirm", message: "",
    });

    const showActionDialog = (message, type, OnOkCallback, OnCancellCallback) => {
        setActionDialogState(prevState => ({
            ...prevState,
            type: type,
            showHide: true,
            message: message,
            onClickOk: OnOkCallback,
            OnClickCancel: OnCancellCallback
        }));
    }

    const SignOut = () => {
        showActionDialog("Are you sure you want to logout?", "confirm", function () {
            signOut(userDispatch, navigate)
        });
    }

    return (
        <>
            <div className="side_bar">
                <div
                    className="side_bar_container"
                    style={{ backgroundColor: branding?.brandColor || '#095899' }}
                >
                    <Link to="/">
                        <img src={branding?.logoUrl ? `.${branding.logoUrl}` : DefaultLogo} width={isExpanded ? '80px' : '45px'} />
                    </Link>

                    <Divider />
                    <div className="sidebar_logout">
                        <div className={isExpanded ? "" : "collapse"}>
                            <div className='username'> {isExpanded && `${user_info?.user?.firstName} ${user_info?.user?.lastName}`}</div>
                            <span>
                                <PowerSettingsNewIcon onClick={SignOut} />
                            </span>
                        </div>
                    </div>

                    <Divider />
                    <List>
                        {Navigation.map((item, index) => (
                            <Link to={item.link}>
                                <ListItem button key={index} className={location.pathname === item.link ? "active" : ""}>
                                    {item.icon} {isExpanded ? item.label : ''}
                                </ListItem>
                            </Link>
                        ))}
                    </List>
                </div>

            </div>

            <ActionDialog
                type={actiondialogState.type}
                message={actiondialogState.message}
                actiondialogOpenClose={actiondialogState.showHide}
                onSubmit={actiondialogState.onClickOk}
                dialogType={'staff'}
                logoutDialog={true}
                onCancel={() =>
                    setActionDialogState(prevState => ({
                        ...prevState, showHide: false
                    }))
                }
                onClose={() => setActionDialogState(prevState => ({
                    ...prevState, showHide: false
                }))

                }
            />
        </>
    );
}

export default Sidebar;



