import React, { useContext, useState, useEffect } from 'react';
import { HashRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { UserProvider, useUserState } from "./context/UserContext";
import { useMediaQuery } from 'react-responsive';
import { NotificationContext } from './NotificationContext';
import SessionTimeoutHandler from './common/SessionTimeoutHandler';
import ScrollToTop from './common/ScrollToTop';

// Pages
import ExecutiveLogin from "./pages/login/Login";
import VerifyToken from "./pages/resetPassword/VerifyToken";
import ResetPasswordForm from "./pages/resetPassword/ResetPasswordForm";

// Layout
import SurveillanceLayout from "./layout/SurveillanceLayout";

// Surveillance Pages
import SurveillanceDashboard from "./pages/dashboard/Dashboard";
import AlertHistory from "./pages/alertHistory/AlertHistory";
import EventSummary from "./pages/eventSummary/EventSummary";
import Channels from "./pages/channels/Channels";
import UserManagement from "./pages/userManagement/UserManagement";
import RolesManagement from "./pages/role/RolesConfiguration";
import ActivityHistory from "./pages/activityHistory/ActivityHistory";
import EmailConfiguration from "./pages/configurations/Email/EmailConfiguration";
import SMSConfiguration from "./pages/configurations/SMS/SMSConfiguration2";
import BrandingConfiguration from "./pages/configurations/Branding/BrandingConfiguration";
import EventNotes from "./pages/components/eventNotes/EventNotes";
import { useTranslation } from "react-i18next";

// Private Route Component
function PrivateRoute({ children }) {
    const userInfo = JSON.parse(sessionStorage.getItem("user_info"));
    const userType = userInfo?.user?.userType;

    if (!userType) {
        return <Navigate to="/executive-login" replace />;
    }

    return children;
}

function App({ showMessage }) {
    const { i18n } = useTranslation();
    localStorage.setItem('server_api_url', process.env.REACT_APP_API_URL);
    window.isMobile = useMediaQuery({ maxWidth: 767 });

    const { eventnotifications, resetRefreshDashboard } = useContext(NotificationContext);
    const [openDialogs, setOpenDialogs] = useState([]);

    // Close a specific dialog
    const handleCloseEventNotes = (eventId) => {
        setOpenDialogs((prevDialogs) =>
            prevDialogs.filter(event => event.eventId !== eventId)
        );
    };

    const handleSuccessClose = (eventId) => {
        showMessage("Success", "Event notes added successfully.", "success", 4000)
        handleCloseEventNotes(eventId);
        resetRefreshDashboard()
    }

    useEffect(() => {
        const userInfo = JSON.parse(sessionStorage.getItem("user_info"));

        if (!userInfo || eventnotifications.length === 0) return;

        const latestEvent = eventnotifications[eventnotifications.length - 1];

        const isAlreadyOpen = openDialogs.some(dialog => dialog.eventId === latestEvent.eventId);

        if (!isAlreadyOpen) {
            setOpenDialogs((prevDialogs) => {
                const newDialogs = [...prevDialogs, { eventId: latestEvent.eventId, isOpen: true, eventNumber: openDialogs.length + 1 }];

                // Keep the first event at the top and maintain insertion order
                return newDialogs.sort(o => o.eventNumber);
            });
        }
    }, [eventnotifications]);

    useEffect(() => {

        // Check if language is Arabic or Urdu
        //if (i18n.language === "ar" || i18n.language === "ur") {
        //    document.body.setAttribute("dir", "rtl");
        //    document.body.setAttribute("lang", i18n.language);
        //} else {
        //    document.body.setAttribute("dir", "ltr");
        //    document.body.setAttribute("lang", i18n.language);
        //}

    }, [i18n.language]);
    return (
        <UserProvider>
            <Router>
                <ScrollToTop />

                {/* 👇 Add this for session timeout handling */}
                <SessionTimeoutHandler timeout={15 * 1000 * 1000} /> {/* 15 seconds */}

                {openDialogs.map((event, index) => (
                    event.isOpen && (
                        <EventNotes
                            key={event.eventId}
                            handleOpen={event.isOpen}
                            handleClose={() => handleCloseEventNotes(event.eventId)}
                            handleSuccessClose={() => handleSuccessClose(event.eventId)}
                            eventId={event.eventId}
                            eventNumber={event.eventNumber}
                            openDialogs={openDialogs}
                            index={index}
                        />
                    )
                ))}
                <Routes>
                    {/* Redirect root to login */}
                    <Route path="/" element={<Navigate to="/executive-login" />} />

                    {/* Public routes */}
                    <Route path="/executive-login" element={<ExecutiveLogin />} />
                    <Route path="/reset-password" element={<VerifyToken />} />
                    <Route path="/reset-password-form" element={<ResetPasswordForm />} />

                    {/* Protected routes with layout */}
                    <Route
                        path="/surveillance"
                        element={
                            <PrivateRoute>
                                <SurveillanceLayout />
                            </PrivateRoute>
                        }
                    >
                        <Route
                            path="dashboard"
                            element={
                                <PrivateRoute>
                                    <SurveillanceDashboard />
                                </PrivateRoute>
                            }
                        />
                        <Route
                            path="alert-history"
                            element={
                                <PrivateRoute>
                                    <AlertHistory />
                                </PrivateRoute>
                            }
                        />
                        <Route
                            path="event-summary"
                            element={
                                <PrivateRoute>
                                    <EventSummary />
                                </PrivateRoute>
                            }
                        />
                        <Route
                            path="channels"
                            element={
                                <PrivateRoute>
                                    <Channels />
                                </PrivateRoute>
                            }
                        />
                        <Route
                            path="user-management"
                            element={
                                <PrivateRoute>
                                    <UserManagement />
                                </PrivateRoute>
                            }
                        />
                        <Route
                            path="role-management"
                            element={
                                <PrivateRoute>
                                    <RolesManagement />
                                </PrivateRoute>
                            }
                        />
                        <Route
                            path="activity-history"
                            element={
                                <PrivateRoute>
                                    <ActivityHistory />
                                </PrivateRoute>
                            }
                        />
                        <Route
                            path="configuration-email"
                            element={
                                <PrivateRoute>
                                    <EmailConfiguration />
                                </PrivateRoute>
                            }
                        />
                        <Route
                            path="configuration-sms"
                            element={
                                <PrivateRoute>
                                    <SMSConfiguration />
                                </PrivateRoute>
                            }
                        />
                        <Route
                            path="configuration-branding"
                            element={
                                <PrivateRoute>
                                    <BrandingConfiguration />
                                </PrivateRoute>
                            }
                        />
                    </Route>

                    {/* Fallback route */}
                    <Route
                        path="*"
                        element={
                            window.location.pathname === "/reset-password" || window.location.pathname === "/reset-password-form" ? (
                                <Navigate to={window.location.pathname} replace />
                            ) : sessionStorage.getItem("user_info") ? (
                                <Navigate to="/surveillance/dashboard" replace />
                            ) : (
                                <Navigate to="/executive-login" replace />
                            )
                        }
                    />
                </Routes>
            </Router>
            
        </UserProvider>
    );
}

export default App;
