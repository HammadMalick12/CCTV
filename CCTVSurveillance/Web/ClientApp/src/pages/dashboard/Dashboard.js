import React, { useState, useEffect, useCallback, useMemo, useContext } from "react";
import { Grid } from "@mui/material";
import styles from "./Dashboard.module.css";
import { GetDataAPI, PostDataAPI } from '../../services/APIService';
import { GetUserInfo } from '../../services/GetUserInfo';
import { formatNumberComma, eventType, convertToLocalDateTime } from '../../common/Extensions';
import { DataGrid } from "@mui/x-data-grid";
import AlertHistoryChart from './alertHistoryChart/AlertHistoryChart';
import EventSummaryChart from "./eventSummaryChart/EventSummaryChart";
import { useNavigate } from "react-router-dom";
import EventDetails from "../../pages/components/eventDetails/EventDetails";
import { NotificationContext } from "../../NotificationContext";

// Icons
import latest_alert from './../../assets/img/dashboard_icons/latest_alert.svg';
import events_monitored from './../../assets/img/dashboard_icons/events_monitored.svg';
import active_cameras from './../../assets/img/dashboard_icons/active_cameras.svg';
import active_staff from './../../assets/img/dashboard_icons/active_staff.svg';
import offline_cameras from './../../assets/img/dashboard_icons/offline_cameras.svg';

//Language
import { useTranslation } from "react-i18next";

import { LatestEventsDashboard, ActiveSurvillanceStaff, LoginLogoutHistoryData, LatestAlertsDashboard } from '../../common/tableGrid/data';
const Dashboard = () => {
    const { t } = useTranslation(["common","dashboard"]);
    let loginUser = JSON.parse(GetUserInfo());
    const { refreshDashboard, cameraStatusChanged } = useContext(NotificationContext);

    const initialCards = useMemo(
        () => [
            { label: t("todayAlerts", { ns:"dashboard"}), key: "alertCount", class: "cardBlue", icon: latest_alert, link: "/surveillance/alert-history", value: 0 },
            { label: t("todayEvents", { ns: "dashboard" }), key: "eventCount", class: "cardOrange", icon: events_monitored, link: "/surveillance/event-summary", value: 0 },
            { label: t("activeUsers", { ns: "dashboard" }), key: "activeUsers", class: "cardPurple", icon: active_staff, link: "/surveillance/user-management", value: 0 },
            { label: t("activeCameras", { ns: "dashboard" }), key: "onlineCamerasCount", class: "cardGreen", icon: active_cameras, link: "/surveillance/channels", value: 0 },
            { label: t("offlineCameras", { ns: "dashboard" }), key: "offlineCamerasCount", class: "cardRed", icon: offline_cameras, link: "/surveillance/channels", value: 0 },
        ],
        [t]
    );

    const [cards, setCards] = useState(initialCards.map(card => ({ ...card, value: 0 })));
    const [events, setEvents] = useState([]);
    const [alerts, setAlerts] = useState([]);
    const [userSessionLogs, setUserSessionLogs] = useState([]);
    const [activeSurveillanceUsers, setActiveSurveillanceUsers] = useState([]);

    const [eventDetails, setEventDetails] = useState(false);
    const [eventId, setEventId] = useState(0);
    const openEventDetails = (eventId) => {
        setEventId(eventId)
        setEventDetails(true)
    }

    const closeEventDetails = () => {
        setEventDetails(false)
    }

    const loadDashboardSummary = useCallback(async () => {
        try {
            const summaryResult = await GetDataAPI("dashboard/getDashboardSummary", '');
            if (summaryResult.success && summaryResult.data) {
                setCards(prevCards =>
                    prevCards.map(card => ({
                        ...card,
                        value: summaryResult.data[card.key] || card.value // Retain previous values if key not found
                    }))
                );
            }
        } catch (error) {
            console.error("Error in loadDashboardSummary fetching dashboard summary:", error);
        }
    }, []);

    const loadCamerasStatusCount = useCallback(async () => {
        try {
            const camerasStatusResult = await GetDataAPI("dashboard/getNVRCamerasStatusesCount", '');
            if (camerasStatusResult.success && camerasStatusResult.data) {
                setCards(prevCards =>
                    prevCards.map(card => ({
                        ...card,
                        value: camerasStatusResult.data[card.key] || card.value // Merge instead of overwrite
                    }))
                );
            }
        } catch (error) {
            console.error("Error in loadCamerasStatusCount fetching camera status:", error);
        }
    }, []);

    const loadDashboardTopEvents = useCallback(async () => {
        try {
            const eventsResult = await GetDataAPI("dashboard/getDashboardTopEvents", '');
            console.log(eventsResult);
            if (eventsResult.success && eventsResult.data) {
                const formattedEvents = eventsResult.data.map(item => ({
                    id: item.eventId,
                    eventId: item.eventId,
                    bkgUrl: item.bkgUrl || "default-image.jpg",
                    channelName: item.channelName,
                    channelID: item.channelID,
                    dateTime: item.dateTime,
                    eventDescription: item.eventDescription || item.alertType || item.eventType || "No Description",
                }));
                setEvents(formattedEvents);
            }
        } catch (error) {
            console.error("Error: loadDashboardTopEvents fetching dashboard events:", error);
        }
    }, []);

    const loadDashboardTopAlerts = useCallback(async () => {
        try {
            const alertsResult = await GetDataAPI("dashboard/getDashboardTopAlerts", '');
            if (alertsResult.success && alertsResult.data) {
                const formattedAlerts = alertsResult.data.map(item => ({
                    id: item.eventId,
                    eventId: item.eventId,
                    bkgUrl: item.bkgUrl || "default-image.jpg",
                    channelName: item.channelName,
                    channelID: item.channelID,
                    dateTime: item.dateTime,
                    alertType: item.alertType,
                    eventDescription: eventType(item.eventType),
                }));
                setAlerts(formattedAlerts);
            }
        } catch (error) {
            console.error("Error: loadDashboardTopAlerts fetching dashboard alerts:", error);
        }
    }, []);

    const loadUserSessionLogs = useCallback(async () => {
        try {
            const param = { userId: loginUser.user.userId };
            const userSessionResult = await PostDataAPI("user/getUserSessionLogs", param);
            if (userSessionResult.success && userSessionResult.data) {
                const formattedUserLogs = userSessionResult.data.map((item, index) => ({
                    id: item.sessionId || `${item.firstName}-${item.lastName}-${index}`,
                    userName: `${item.firstName} ${item.lastName}`,
                    loginTime: convertToLocalDateTime(item.loginTime),
                    logoutTime: convertToLocalDateTime(item.logoutTime),
                    ipAddress: item.ipAddress,
                    isActive: item.isActive ? 'Online' : 'Offline',
                }));
                setUserSessionLogs(formattedUserLogs);
            }
        } catch (error) {
            console.error("Error:loadUserSessionLogs fetching user session logs:", error);
        }
    }, []);

    const loadActiveUsers = useCallback(async () => {
        try {
            const param = { userId: loginUser.user.userId };
            const activeUsersResult = await PostDataAPI("dashboard/getActiveSurviellanceStaff", param);
            if (activeUsersResult.success && activeUsersResult.data) {
                const activeUsers = activeUsersResult.data.map((item, index) => ({
                    id: `${item.firstName}-${item.lastName}-${index}`,
                    userName: `${item.firstName} ${item.lastName}`,
                    userRole: item.userType,
                    emailAddress: item.emailAddress,
                    isActive: item.isActive ? 'Online' : 'Offline',
                }));
                setActiveSurveillanceUsers(activeUsers);
            }
        } catch (error) {
            console.error("Error:loadActiveSurveillanceUsers fetching active surveillance users:", error);
        }
    }, []);

    useEffect(() => {
        loadCamerasStatusCount();
    }, [cameraStatusChanged]);


    useEffect(() => {
        loadDashboardSummary();
        loadCamerasStatusCount();
        loadDashboardTopEvents();
        loadDashboardTopAlerts();
        loadUserSessionLogs();
        loadActiveUsers();
    }, [refreshDashboard]);

    return (
        <>
            <div className={styles.cardBoxes}>
                {cards.map((card, index) => (
                    <CardComponent key={index} {...card} />
                ))}
            </div>

            <div className={styles.detectContainer}>
                <Grid container spacing={1}>
                    <Grid item lg={5} sm={12} xs={12}>
                        <div className="white_paper">
                            <h4 className={styles.whitePaperHeading}>{t("alertsHistoryChart", { ns: "dashboard" })}</h4>
                            <AlertHistoryChart></AlertHistoryChart>
                        </div>
                    </Grid>

                    <Grid item lg={3} sm={12} xs={12}>
                        <div className="white_paper">
                            <EventSummaryChart></EventSummaryChart>
                        </div>
                    </Grid>

                    <Grid item lg={4} sm={12} xs={12}>
                        <div className="white_paper">
                            <h4 className={styles.gridHeading}>{t("latestEvents", { ns: "dashboard" })}</h4>
                            <EventListGrid columns={LatestEventsDashboard} openEventDetails={openEventDetails} events={events} />
                        </div>
                    </Grid>
                </Grid>

                <Grid container spacing={1} style={{paddingTop:'10px'}}>
                    <Grid item lg={4} sm={12} xs={12}>
                        <div className="white_paper c_blue_grid">
                            <h4 className={styles.whitePaperHeading}>{t("latestAlerts", { ns: "dashboard" })}</h4>
                            <AlertsListGrid columns={LatestAlertsDashboard} record={alerts} />
                        </div>
                    </Grid>

                    <Grid item lg={4} sm={12} xs={12}>
                        <div className="white_paper">
                            <h4 className={styles.whitePaperHeading} style={{ color: '#1E88E5' }}>{t("activeStaff", { ns: "dashboard" })}</h4>
                            <ActiveSurvillanceStaffGrid columns={ActiveSurvillanceStaff} record={activeSurveillanceUsers} />
                        </div>
                    </Grid>

                    <Grid item lg={4} sm={12} xs={12}>
                        <div className="white_paper c_green_grid">
                            <h4 className={styles.whitePaperHeading}>{t("sessionHistory", { ns: "dashboard" })}</h4>
                            <LoginLogoutHistory columns={LoginLogoutHistoryData} record={userSessionLogs} />
                        </div>
                    </Grid>
                </Grid>
            </div>

            {eventDetails ?
                <EventDetails
                    handleOpen={openEventDetails}
                    handleClose={closeEventDetails}
                    eventId={eventId}
                >
                </EventDetails> : ''
            }

        </>
    );
};

const CardComponent = ({ label, icon, value, link, class: className }) => {
    const { t } = useTranslation(["common","dashboard"]);
    const navigate = useNavigate();  // Initialize the navigate function

    const handleClick = () => {
        if (link) {
            navigate(link);  // Navigate to the link when clicked
        }
    };

    return (
        <div className={`${styles.card} ${styles[className]}`}>
            <Grid container>
                <Grid item md={3} sm={3} xs={12}>
                    <img src={icon} alt={label} />
                </Grid>
                <Grid item md={9} sm={9} xs={12}>
                    <div className={styles.cardContent}>
                        <div className={styles.cardHeader}>{label}</div>
                        <h2>{formatNumberComma(value)}</h2>
                        {link ? <button onClick={handleClick} className={styles.viewAllButton}>{t("viewAll", { ns:"dashboard"})}</button> : ''}
                    </div>
                </Grid>
            </Grid>
        </div>
    );
};

const EventListGrid = ({ columns, events, openEventDetails, ...props }) => {
    const paginationModel = { page: 0, pageSize: 4 };
    const { t } = useTranslation(["common", "eventHistory"]);
    return (
        <div style={{ height: '580', width: "100%" }}>
            <DataGrid
                disableColumnFilter
                rows={events}
                columns={columns(openEventDetails, t)}
                initialState={{ pagination: { paginationModel } }}
                checkboxSelection={false}  // Disables checkboxes
                disableRowSelectionOnClick  // Prevents row selection on click
                pageSizeOptions={[]}
                localeText={{
                    noRowsLabel: t("messages.noRecords", { ns: "common" })
                }}
            />
        </div>
    );
};

const ActiveSurvillanceStaffGrid = ({ columns, record, ...props }) => {
    const { t } = useTranslation(["common", "dashboard"]);
    return (
        <div style={{ height: '580', width: "100%" }}>
            <DataGrid
                rows={record}
                columns={columns(t)}
                pageSize={5}
                pageSizeOptions={[]}
                autoPageSize
                checkboxSelection={false}  // Disables checkboxes
                disableRowSelectionOnClick  // Prevents row selection on click
                localeText={{
                    noRowsLabel: t("messages.noRecords", { ns: "common" })
                }}
            />
        </div>
    );
};
const LoginLogoutHistory = ({ columns, record, ...props }) => {
    const { t } = useTranslation(["common", "dashboard"]);
    const paginationModel = { page: 0, pageSize: 4 }
    return (
        <div style={{ height: '580', width: "100%" }}>
            <DataGrid
                disableColumnFilter
                rows={record}
                columns={columns(t)}
                pageSize={5}
                pageSizeOptions={[]}
                initialState={{ pagination: { paginationModel } }}
                checkboxSelection={false}  // Disables checkboxes
                disableRowSelectionOnClick  // Prevents row selection on click
                localeText={{
                    noRowsLabel: t("messages.noRecords", { ns: "common" })
                }}
            />
        </div>
    );
};

const AlertsListGrid = ({ columns, record, ...props }) => {
    const { t } = useTranslation(["common", "dashboard"]);
    const paginationModel = { page: 0, pageSize: 4 }
    return (
        <div style={{ height: '580', width: "100%" }}>
            <DataGrid
                disableColumnFilter
                rows={record}
                columns={columns(t)}
                pageSize={5}
                pageSizeOptions={[]}
                initialState={{ pagination: { paginationModel } }}
                checkboxSelection={false}  // Disables checkboxes
                disableRowSelectionOnClick  // Prevents row selection on click
                localeText={{
                    noRowsLabel: t("messages.noRecords", { ns: "common" })
                }}
            />
        </div>
    );
};



export default Dashboard;
