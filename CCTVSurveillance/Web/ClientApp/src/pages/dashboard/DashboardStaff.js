import React, { useState, useEffect, useCallback, useMemo, useContext } from "react";
import { Grid, Box, Button } from "@mui/material";
import styles from "./DashboardStaff.module.css";
import { GetDataAPI } from '../../services/APIService';
import { formatNumberComma, eventType } from '../../common/Extensions';
import EventNotes from "../components/eventNotes/EventNotes";
import { DataGrid } from "@mui/x-data-grid";
import { Scrollbars } from "rc-scrollbars";
import { useNavigate } from "react-router-dom";
import EventDetails from "../../components/eventDetails/EventDetails";
import { NotificationContext } from "../../NotificationContext";

// Icons
import latest_alert from './../../assets/img/dashboard_icons/latest_alert.svg';
import events_monitored from './../../assets/img/dashboard_icons/events_monitored.svg';
import active_cameras from './../../assets/img/dashboard_icons/active_cameras.svg';
import active_staff from './../../assets/img/dashboard_icons/active_staff.svg';
import offline_cameras from './../../assets/img/dashboard_icons/offline_cameras.svg';
import { withSnackbar } from './../../common/alert/withSnackbar';
import no_event_placeholder from './../../assets/img/comon/no_event_placeholder.png';

// Images
import detect_1 from './../../assets/img/comon/detect_1.jpg';
import { LatestEvents } from '../../common/tableGrid/data';
function Dashboard({ ...props }) {
    const { showMessage } = props;

    const { refreshDashboard } = useContext(NotificationContext);

    const initialCards = useMemo(() => [
        { label: "Latest Alerts", key: "alertCount", class: "cardBlue", icon: latest_alert, link: '/staff/alert-history' },
        { label: "Events Monitored", key: "eventCount", class: "cardOrange", icon: events_monitored, link: '/staff/event-summary' },
        { label: "Active Users", key: "activeUsers", class: "cardPurple", icon: active_staff, link: '' },
        { label: "Active Cameras", key: "onlineCamerasCount", class: "cardGreen", icon: active_cameras, link: '' },
        { label: "Offline Cameras", key: "offlineCamerasCount", class: "cardRed", icon: offline_cameras, link: '' }
    ], []);
    const [eventDetails, setEventDetails] = useState(false);
    const [eventId, setEventId] = useState(0);
    const openEventDetails = (eventId) => {
        setEventId(eventId)
        setEventDetails(true)
    }

    const closeEventDetails = () => {
        setEventDetails(false)
    }


    const [cards, setCards] = useState(initialCards.map(card => ({ ...card, value: 0 })));
    const [events, setEvents] = useState([]);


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
            if (eventsResult.success && eventsResult.data) {
                const formattedEvents = eventsResult.data.map(item => ({
                    id: item.eventId,
                    eventId: item.eventId,
                    bkgUrl: item.bkgUrl || "default-image.jpg",
                    channelName: item.channelName,
                    dateTime: item.dateTime,
                    channelID: item.channelID,
                    dynChannelID: item.dynChannelID,
                    eventDescription: eventType(item.eventType),
                    eventNotes: item.eventNotes
                }));
                setEvents(formattedEvents);
            }
        } catch (error) {
            console.error("Error in loadDashboardTopEvents fetching dashboard events:", error);
        }
    }, []);


    useEffect(() => {
        loadDashboardSummary();
        loadCamerasStatusCount();
        loadDashboardTopEvents();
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
                    <Grid item lg={7} sm={12} xs={12}>
                        <div className="white_paper">
                            <EventImages events={events} showMessage={showMessage} />
                        </div>
                    </Grid>
                    <Grid item lg={5} sm={12} xs={12}>
                        <div className="white_paper">
                            <h4 className={styles.gridHeading}>Latest Events</h4>
                            <EventListGrid columns={LatestEvents} events={events} openEventDetails={openEventDetails} />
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
                        {link ? <button onClick={handleClick} className={styles.viewAllButton}>View All</button> : ''}
                    </div>
                </Grid>
            </Grid>
        </div>
    );
};
const EventImages = ({ events = [], showMessage, ...props }) => {

    const [eventId, setEventId] = useState(0);
    const [eventNotesDialog, setEventNotesDialog] = useState(false);

    const handleClose = () => setEventNotesDialog(false);
    const handleSuccessClose = (message) => {
        showMessage("Success", message, "success", 4000)
        handleClose()
    }
    const handleOpen = (image) => {
        setEventId(image?.eventId);
        setEventNotesDialog(true);
    };

    // Ensure only top 5 images are considered
    const topImages = events.slice(0, 5);

    return (
        <>
            {eventNotesDialog && (
                <EventNotes
                    handleClose={handleClose}
                    handleOpen={handleOpen}
                    eventId={eventId}
                    handleSuccessClose={handleSuccessClose}
                />
            )}

            {events?.length <= 0 ?
                <div className={'no_event_placeholder'}>
                    <img src={no_event_placeholder} />
                    <h3>No Event Found</h3>
                </div> :

                <div className={styles.cctv_detect_img}>
                    <Grid container>
                        <Grid item lg={8}>
                            {topImages.length > 0 && (
                                <div style={{ position: 'relative' }}>
                                    <img
                                        src={topImages[0]?.bkgUrl}
                                        alt={topImages[0]?.alt || "Event"}
                                        style={{ width: "100%", height: "100%", objectFit: "cover" }}
                                    />
                                    {(!topImages[0]?.eventNotes || topImages[0]?.eventNotes.trim() === '') && (
                                        <Button
                                            onClick={() => handleOpen(topImages[0])}
                                            variant="contained"
                                            sx={{ position: "absolute", top: "10px", right: "10px", bgcolor: "red", color: "#fff" }}
                                        >
                                            Stop
                                        </Button>
                                    )}
                                </div>
                            )}
                        </Grid>
                        <Grid item lg={4}>
                            {topImages.length > 1 && (
                                <div style={{ position: 'relative', height: '98%' }}>
                                    <img
                                        src={topImages[1]?.bkgUrl}
                                        alt={topImages[1]?.alt || "Event"}
                                        style={{ width: "100%", height: "100%", objectFit: "cover" }}
                                    />
                                    {(!topImages[1]?.eventNotes || topImages[1]?.eventNotes.trim() === '') && (
                                        <Button
                                            onClick={() => handleOpen(topImages[1])}
                                            variant="contained"
                                            sx={{ position: "absolute", top: "10px", right: "10px", bgcolor: "red", color: "#fff" }}
                                        >
                                            Stop
                                        </Button>
                                    )}
                                </div>
                            )}
                        </Grid>
                    </Grid>
                    <Grid container spacing={1}>
                        {topImages.slice(2, 5).map((image, index) => (
                            <Grid item lg={4} key={index}>
                                <div style={{ position: 'relative' }}>
                                    <img
                                        src={image.bkgUrl}
                                        alt={image.alt || "Event"}
                                        style={{ width: "100%", height: "100%", objectFit: "cover" }}
                                    />
                                    {(!image.eventNotes || image.eventNotes.trim() === '') && (
                                        <Button
                                            onClick={() => handleOpen(image)}
                                            variant="contained"
                                            sx={{ position: "absolute", top: "10px", right: "10px", bgcolor: "red", color: "#fff" }}
                                        >
                                            Stop
                                        </Button>
                                    )}
                                </div>
                            </Grid>
                        ))}
                    </Grid>
                </div>

                }
        </>
    );
};


const EventListGrid = ({ columns, events, openEventDetails, ...props }) => {
    //const [columnVisibilityModel, setColumnVisibilityModel] = useState({
    //    id: false,
    //});
    const paginationModel = { page: 0, pageSize: 5 };
    return (
        <Scrollbars autoHeight autoHeightMax={570}>
            <DataGrid
                rows={events}
                columns={columns(openEventDetails)}
                initialState={{ pagination: { paginationModel } }}
                checkboxSelection={false}  // Disables checkboxes
                disableRowSelectionOnClick  // Prevents row selection on click
                disableColumnFilter
                //columnVisibilityModel={columnVisibilityModel}
                pageSizeOptions={[]}
            />
        </Scrollbars>
    );
};

export default withSnackbar(Dashboard);
