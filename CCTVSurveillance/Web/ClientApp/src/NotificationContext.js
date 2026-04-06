import React, { createContext, useState, useEffect } from "react";
import * as signalR from "@microsoft/signalr"; // Import SignalR client

// Create the NotificationContext
export const NotificationContext = createContext();

// Create the NotificationProvider component
export const NotificationProvider = ({ children }) => {
    const [eventnotifications, setEventNotifications] = useState([]);
    const [cameraNotifications, setCameraNotifications] = useState([]);
    const [refreshDashboard, setRefreshDashboard] = useState(false);
    const [cameraStatusChanged, setCameraStatusChanged] = useState(false);
    const [serviceStatus, setServiceStatus] = useState("Service is not started yet");
    const MAX_STACK_SIZE = 1000; // Define max size to prevent memory issues

    const resetRefreshDashboard = () => {
        setRefreshDashboard(prev => !prev); // Toggle state to trigger re-render
    };

    useEffect(() => {
        // Establish a SignalR connection
        const hubConnection = new signalR.HubConnectionBuilder()
            .withUrl(process.env.REACT_APP_SIGNAL_URL, {
                withCredentials: true, // Allow credentials
            })
            .withAutomaticReconnect()
            .build();

        // ✅ Remove old listeners before adding new ones
        hubConnection.off("EventNotification");
        hubConnection.off("ServiceStatus");
        hubConnection.off("CameraStatus");

        hubConnection.onclose(error => {
            console.error("Connection closed:", error);
        });

        hubConnection.onreconnecting(error => {
            console.log("Reconnecting:", error);
        });

        hubConnection.onreconnected(() => {
            console.log("Reconnected");
        });

        hubConnection.start()
            .then(() => console.log("SignalR connection established"))
            .catch(err => console.error("Error establishing SignalR connection:", err));

        hubConnection.on("EventNotification", (eventData) => {
            if (eventData?.eventId) {
                setEventNotifications((prev) => {
                    const updated = [...prev, eventData];
                    return updated.slice(-MAX_STACK_SIZE); // ✅ Keep last 100 notifications
                });
                resetRefreshDashboard();
            }
        });
        // Listen to 'ServiceStatus' message from the server
        hubConnection.on("ServiceStatus", (serviceStatus) => {
            setServiceStatus(serviceStatus); // Update the state with the status message
        });

        hubConnection.on("CameraStatus", (cameraData) => {
            if (!cameraData?.cameraId) return;

            setCameraNotifications((prev) => {
                const isOffline = cameraData.status === "Offline";

                if (isOffline) {
                    // Add if not already in the list
                    const alreadyExists = prev.some(n => n.cameraId === cameraData.cameraId);
                    if (alreadyExists) return prev;

                    const updated = [...prev, cameraData];
                    return updated.slice(-MAX_STACK_SIZE); // Limit size if needed
                } else {
                    // Remove the camera if it exists in list
                    return prev.filter(n => n.cameraId !== cameraData.cameraId);
                }
            });

            setCameraStatusChanged(prev => !prev);
        });

        // Cleanup on unmount
        return () => {
            hubConnection.stop();
        };
    }, []);

    return (
        <NotificationContext.Provider value={{
            eventnotifications,
            setEventNotifications,
            refreshDashboard,
            resetRefreshDashboard,
            cameraNotifications,
            setCameraNotifications,
            cameraStatusChanged, setCameraStatusChanged
        }}>
            {children}
        </NotificationContext.Provider>
    );
};