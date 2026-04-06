import React, { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useUserDispatch } from "../context/UserContext";
import { signOut } from "../context/UserContext";

const SessionTimeoutHandler = ({ timeout = 15 * 60 * 1000 }) => {
    const navigate = useNavigate();
    const userDispatch = useUserDispatch();
    const [showDialog, setShowDialog] = useState(false);
    const timerRef = useRef(null);
    const events = ["mousemove", "keydown", "mousedown", "scroll", "touchstart"];

    const logoutUser = () => {
        setShowDialog(false);
        signOut(userDispatch, navigate);
    };

    const resetTimer = () => {
        const isUserLoggedIn = !!sessionStorage.getItem("user_info");
        if (!isUserLoggedIn) return;

        if (timerRef.current) clearTimeout(timerRef.current);
        timerRef.current = setTimeout(() => {
            // Double-check session still exists before showing dialog
            if (sessionStorage.getItem("user_info")) {
                setShowDialog(true);
            }
        }, timeout);
    };

    useEffect(() => {
        const isUserLoggedIn = !!sessionStorage.getItem("user_info");
        if (!isUserLoggedIn) return;

        // 🟢 Attach listeners
        for (const event of events) {
            window.addEventListener(event, resetTimer);
        }

        // 🟢 Start the countdown
        resetTimer();

        return () => {
            // 🔴 Cleanup
            for (const event of events) {
                window.removeEventListener(event, resetTimer);
            }
            if (timerRef.current) clearTimeout(timerRef.current);
        };
    }, [sessionStorage.getItem("user_info")]); // 🔁 Restart effect on login/logout

    return (
        <>
            {showDialog && (
                <div style={styles.backdrop}>
                    <div style={styles.dialog}>
                        <h3>Session Timeout</h3>
                        <p>Your session has expired due to inactivity.</p>
                        <button onClick={logoutUser} style={styles.button}>OK</button>
                    </div>
                </div>
            )}
        </>
    );
};

export default SessionTimeoutHandler;

const styles = {
    backdrop: {
        position: "fixed",
        top: 0, left: 0, right: 0, bottom: 0,
        backgroundColor: "rgba(0,0,0,0.5)",
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        zIndex: 1000,
    },
    dialog: {
        backgroundColor: "#fff",
        padding: "24px",
        borderRadius: "8px",
        width: "320px",
        textAlign: "center",
        boxShadow: "0 4px 12px rgba(0, 0, 0, 0.3)",
    },
    button: {
        marginTop: "16px",
        padding: "8px 16px",
        backgroundColor: "#007BFF",
        color: "#fff",
        border: "none",
        borderRadius: "4px",
        cursor: "pointer",
    }
};
