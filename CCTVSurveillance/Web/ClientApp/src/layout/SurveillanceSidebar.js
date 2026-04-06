import React, { useState } from "react";
import {
    List,
    ListItem,
    Divider,
    Collapse,
} from "@mui/material";
import { Link, useNavigate, useLocation } from "react-router-dom";
import Logo from './../assets/img/comon/logo.svg';
import DashboardIcon from '@mui/icons-material/Dashboard';
import WarningAmberIcon from '@mui/icons-material/WarningAmber';
import TextSnippetIcon from '@mui/icons-material/TextSnippet';
import EmailIcon from '@mui/icons-material/Email';
import SmsIcon from '@mui/icons-material/Sms';
import BrandingWatermarkIcon from '@mui/icons-material/BrandingWatermark';
import PowerSettingsNewIcon from '@mui/icons-material/PowerSettingsNew';
import Person2Icon from '@mui/icons-material/Person2';
import AdminPanelSettingsIcon from '@mui/icons-material/AdminPanelSettings';
import CameraIcon from '@mui/icons-material/Videocam';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import ExpandLessIcon from '@mui/icons-material/ExpandLess';
import HistoryIcon from '@mui/icons-material/History';
import { useUserDispatch, signOut } from "../context/UserContext";
import { GetUserInfo, GetUserRightPermissions } from '../services/GetUserInfo';
import ActionDialog from './../common/actionDialog/ActionDialog';

import { useTranslation } from "react-i18next";


function Sidebar({ isExpanded }) {

    const { t } = useTranslation("common");
    const location = useLocation();
    const userDispatch = useUserDispatch();
    const navigate = useNavigate();
    const user_info = JSON.parse(GetUserInfo() || '{}');
    const [openMenus, setOpenMenus] = useState({});
    const [actiondialogState, setActionDialogState] = useState({
        showHide: false,
        type: "confirm",
        message: "",
    });

    const toggleSubMenu = (label) => {
        setOpenMenus(prev => ({
            ...prev,
            [label]: !prev[label]
        }));
    };

    // Null-safe permissions extraction
    let rightPermissions = [];
    try {
        const permissions = JSON.parse(GetUserRightPermissions() || '{}');
        rightPermissions = Array.isArray(permissions?.roleRights) ? permissions.roleRights : [];
    } catch (error) {
        console.error("Failed to parse permissions", error);
    }

    const allowedLabels = rightPermissions.map(r => r.rightLabel);

    const Navigation = [
        {
            label: 'Dashboard',
            titleKey: t("titles.dashboard"),
            link: '/surveillance/dashboard',
            icon: <DashboardIcon />,
        },
        {
            label: 'Alert History',
            titleKey: t("titles.alertHistory"),
            link: '/surveillance/alert-history',
            icon: <WarningAmberIcon />
        },
        {
            label: 'Event Summary',
            titleKey: t("titles.eventSummary"),
            link: '/surveillance/event-summary',
            icon: <TextSnippetIcon />
        },
        {
            label: 'Camera',
            titleKey: t("titles.camera"),
            link: '/surveillance/channels',
            icon: <CameraIcon />
        },
        {
            label: 'User Management',
            titleKey: t("titles.userManagement"),
            link: '/surveillance/user-management',
            icon: <Person2Icon />
        },
        {
            label: 'Role Management',
            titleKey: t("titles.roleManagement"),
            link: '/surveillance/role-management',
            icon: <AdminPanelSettingsIcon />
        },
        {
            label: 'User Activity History',
            titleKey: t("titles.userActivityHistory"),
            link: '/surveillance/activity-history',
            icon: <HistoryIcon />
        },
        {
            label: 'Configurations',
            titleKey: t("titles.configurations"),
            icon: <BrandingWatermarkIcon />,
            isExpandable: true,
            subMenu: [
                {
                    label: 'Email Configuration',
                    titleKey: t("titles.emailConfiguration"),
                    link: '/surveillance/configuration-email',
                    icon: <EmailIcon />
                },
                {
                    label: 'SMS Configuration',
                    titleKey: t("titles.sMSConfiguration"),
                    link: '/surveillance/configuration-sms',
                    icon: <SmsIcon />
                },
                {
                    label: 'Branding Configuration',
                    titleKey: t("titles.brandingConfiguration"),
                    link: '/surveillance/configuration-branding',
                    icon: <BrandingWatermarkIcon />
                }
            ]
        }
    ];

    const filteredNavigation = Navigation.reduce((acc, item) => {
        if (item.subMenu && Array.isArray(item.subMenu)) {
            const filteredSubMenu = item.subMenu.filter(sub => allowedLabels.includes(sub.label));
            if (filteredSubMenu.length > 0) {
                acc.push({ ...item, subMenu: filteredSubMenu });
            }
        } else if (allowedLabels.includes(item.label)) {
            acc.push(item);
        }
        return acc;
    }, []);

    const showActionDialog = (message, type, OnOkCallback, OnCancellCallback) => {
        setActionDialogState(prevState => ({
            ...prevState,
            type: type,
            showHide: true,
            message: message,
            onClickOk: OnOkCallback,
            OnClickCancel: OnCancellCallback
        }));
    };

    const SignOut = () => {
        showActionDialog(t("logoutConfirm"), "confirm", function () {
            signOut(userDispatch, navigate);
        });
    };

    return (
        <>
            <div className="side_bar">
                <div className="side_bar_container blueTheme">
                    <Link to="/">
                        <img src={Logo} width={isExpanded ? 'unset' : '45px'} />
                    </Link>

                    <Divider />
                    <div className="sidebar_logout">
                        <div className={isExpanded ? "" : "collapse"}>
                            {isExpanded && `${user_info?.user?.firstName} ${user_info?.user?.lastName}`}
                            <span>
                                <PowerSettingsNewIcon onClick={SignOut} />
                            </span>
                        </div>
                    </div>

                    <Divider />
                    <List>
                        {filteredNavigation.map((item, index) => (
                            <React.Fragment key={index}>
                                {item.subMenu ? (
                                    <>
                                        <ListItem
                                            button
                                            className={`sidebar-main-item ${openMenus[item.titleKey] ? 'expanded' : ''}`}
                                            onClick={() => toggleSubMenu(item.titleKey)}
                                        >
                                            <span style={{ color: '#ffffff', display: 'flex', alignItems: 'center', width: '100%' }}>
                                                {React.cloneElement(item.icon, { style: { color: '#ffffff' } })}
                                                {isExpanded && (
                                                    <>
                                                        <span style={{ marginLeft: '8px', flexGrow: 1 }}>
                                                            {item.titleKey}
                                                        </span>
                                                        {openMenus[item.titleKey]
                                                            ? <ExpandLessIcon style={{ color: '#ffffff' }} />
                                                            : <ExpandMoreIcon style={{ color: '#ffffff' }} />}
                                                    </>
                                                )}
                                            </span>
                                        </ListItem>

                                        <Collapse in={openMenus[item.titleKey]} timeout="auto" unmountOnExit>
                                            {item.subMenu.map((subItem, subIndex) => (
                                                <Link to={subItem.link} key={`${index}-${subIndex}`}>
                                                    <ListItem
                                                        button
                                                        className={`sidebar-sub-item ${location.pathname === subItem.link ? "active" : ""}`}
                                                        style={{ paddingLeft: isExpanded ? '32px' : '16px' }}
                                                    >
                                                        {isExpanded ? subItem.titleKey : '•'}
                                                    </ListItem>
                                                </Link>
                                            ))}
                                        </Collapse>
                                    </>
                                ) : (
                                    <Link to={item.link} key={index}>
                                        <ListItem
                                            button
                                            className={location.pathname === item.link ? "active" : ""}
                                        >
                                                {item.icon} {isExpanded ? item.titleKey : ''}
                                        </ListItem>
                                    </Link>
                                )}
                            </React.Fragment>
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
                }))}
            />
        </>
    );
}

export default Sidebar;
