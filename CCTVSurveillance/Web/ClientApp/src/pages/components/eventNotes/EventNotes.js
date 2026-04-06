import React, { useState, useEffect, useContext, useCallback } from "react";
import {
    Dialog,
    Grid,
    TextareaAutosize,
    Button,
    Checkbox,
    FormControlLabel,
    Typography,
    Box,
    Divider,
    Card,
    Avatar
} from "@mui/material";
import { NotificationContext } from '../../../NotificationContext';
import detect_1 from "./../../../assets/img/comon/detect_1.jpg";
import { PostDataAPI } from "../../../services/APIService";
import { convertToLocalDateTime } from "../../../common/Extensions";
import { withSnackbar } from "./../../../common/alert/withSnackbar";
import { useTranslation } from "react-i18next";

// Build safe image URLs - FIXED VERSION
const getImageUrl = (path) => {
    if (!path || path === "" || path === null || path === undefined) {
        return detect_1;
    }

    // If it's already a full URL, return as is
    if (path.startsWith("http://") || path.startsWith("https://")) {
        return path;
    }

    // Base API URL
    const baseUrl = "https://localhost:44353";

    // Clean path by replacing backslashes with forward slashes
    const cleanPath = path.replace(/\\/g, "/");

    // Check what type of path we have
    if (cleanPath.startsWith("images/") || cleanPath.startsWith("Images/")) {
        return `${baseUrl}/${cleanPath}`;
    }

    if (cleanPath.startsWith("Documents/") || cleanPath.startsWith("documents/")) {
        return `${baseUrl}/api/AlertImage/getImage/${cleanPath}`;
    }

    // If path contains slashes but doesn't start with Documents/
    if (cleanPath.includes("/")) {
        return `${baseUrl}/api/AlertImage/getImage/Documents/${cleanPath}`;
    }

    // Default fallback
    return `${baseUrl}/images/${cleanPath}`;
};

function EventNotes({
    handleOpen,
    handleClose,
    handleSuccessClose,
    eventId,
    ...props
}) {
    const { t } = useTranslation(["common", "eventDetails"]);
    const { showMessage } = props;
    const [eventData, setEventData] = useState({});
    const [state, setState] = useState({
        eventId: eventId,
        eventNotes: "",
        isNotificationEnable: false
    });

    const handleChange = (e) => {
        const { name, value, type, checked } = e.target;
        setState((prev) => ({
            ...prev,
            [name]: type === "checkbox" ? checked : value
        }));
    };

    const handleSubmit = async () => {
        if (!state.eventNotes) {
            showMessage("Error", t("pleaseEnterNotes", { ns: "eventDetails" }), "error", 4000);
            return;
        }
        try {
            const updatedState = { ...state, eventLocation: eventData.channelName };
            const { success, message } = await PostDataAPI(
                "events/addEventNote",
                updatedState,
                true
            );
            if (success) {
                handleSuccessClose(t("alertNotesSubmitted", { ns: "eventDetails" }));
            } else {
                showMessage("Error", message, "error", 4000);
            }
        } catch (error) {
            showMessage("Error", t("submitError", { ns: "eventDetails" }), "error", 4000);
        }
    };

    const loadEventDetails = useCallback(async () => {
        if (eventId) {
            try {
                const { success, data } = await PostDataAPI("events/getEventById", { eventId });
                if (success && data) setEventData(data);
            } catch (error) {
                console.error("Error fetching event data:", error);
            }
        }
    }, [eventId]);

    useEffect(() => {
        loadEventDetails();
    }, [loadEventDetails]);

    const renderDetail = (label, value) => (
        <Box display="flex" justifyContent="space-between" py={0.5}>
            <Typography variant="body2" color="textSecondary">
                {label}:
            </Typography>
            <Typography variant="body2" fontWeight={600}>
                {value}
            </Typography>
        </Box>
    );

    return (
        <Dialog
            open={handleOpen}
            onClose={handleClose}
            maxWidth="md"
            fullWidth
            PaperProps={{
                sx: {
                    borderRadius: 3,
                    p: 2,
                    maxHeight: '90vh', // Limits dialog height to 90% of viewport
                    overflow: 'auto' // Enables scrolling when content exceeds height
                }
            }}
        >
            <Grid container spacing={3}>
                {/* Top Row - Image + Details */}
                <Grid item xs={12} md={6}>
                    <Card sx={{ borderRadius: 2, mb: 2 }}>
                        <img
                            src={getImageUrl(eventData?.alertImgPath || eventData?.bkgUrl)}
                            alt="Event"
                            style={{
                                width: "100%",
                                height: "300px",
                                objectFit: "cover",
                                borderRadius: "8px"
                            }}
                            onError={(e) => {
                                console.error("Image failed to load:", e.target.src);
                                e.target.src = detect_1;
                            }}
                        />
                    </Card>
                </Grid>

                <Grid item xs={12} md={6}>
                    <Typography variant="h6" mb={1}>
                        {t("alertAt", { ns: "eventDetails" })} {eventData.channelName || t("labels.unknown", { ns: "common" })}
                    </Typography>

                    <Box sx={{ mb: 2, p: 2, bgcolor: "#f9f9f9", borderRadius: 2 }}>
                        {renderDetail(t("description", { ns: "eventDetails" }), eventData.eventDescription || t("labels.notAvailable", { ns: "common" }))}
                        {renderDetail(t("labels.location", { ns: "common" }), eventData.channelName || t("labels.unknownLocation", { ns: "common" }))}
                        {renderDetail(t("labels.dateTime", { ns: "common" }), convertToLocalDateTime(eventData.dateTime) || t("labels.notAvailable", { ns: "common" }))}
                    </Box>
                </Grid>

                {/* Faces Section */}
                {eventData?.alarmResult?.[0]?.faces?.length > 0 && (
                    <Grid item xs={12}>
                        <Box mt={3}>
                            <Typography variant="h6" mb={1}>
                                {t("detectedFaces", { ns: "eventDetails", defaultValue: "Detected Faces & Behaviors" })}
                            </Typography>
                            <Divider sx={{ mb: 2 }} />

                            <Grid container spacing={2}>
                                {eventData.alarmResult[0].faces.map((face, idx) => (
                                    <Grid item xs={12} sm={6} md={4} key={idx}>
                                        <Card sx={{ borderRadius: 2, p: 1 }}>
                                            <Avatar
                                                src={getImageUrl(face?.url)}
                                                alt={`Face ${idx + 1}`}
                                                variant="rounded"
                                                sx={{ width: "100%", height: 80, mb: 1 }}
                                                onError={(e) => {
                                                    e.target.src = detect_1;
                                                }}
                                            />
                                            {face.gender?.value && (
                                                <Typography variant="body2">
                                                    <strong>{t("gender", { ns: "eventDetails", defaultValue: "Gender" })}:</strong> {face.gender.value}
                                                </Typography>
                                            )}
                                            {face.age?.ageGroup && (
                                                <Typography variant="body2">
                                                    <strong>{t("ageGroup", { ns: "eventDetails", defaultValue: "Age" })}:</strong> {face.age.ageGroup}
                                                </Typography>
                                            )}
                                            {face.faceExpression?.value && (
                                                <Typography variant="body2">
                                                    <strong>{t("expression", { ns: "eventDetails", defaultValue: "Expression" })}:</strong> {face.faceExpression.value}
                                                </Typography>
                                            )}
                                        </Card>
                                    </Grid>
                                ))}
                            </Grid>
                        </Box>
                    </Grid>
                )}

                {/* Notes + Checkbox + Buttons in One Row */}
                <Grid item xs={12}>
                    <Typography variant="h6" mb={1}>
                        {t("notes", { ns: "eventDetails" })}
                    </Typography>

                    <TextareaAutosize
                        minRows={3}
                        name="eventNotes"
                        maxLength={1000}
                        placeholder={t("enterNotesPlaceholder", { ns: "eventDetails" })}
                        onChange={handleChange}
                        style={{
                            width: "100%",
                            padding: 12,
                            borderRadius: 6,
                            border: "1px solid #ccc",
                            fontSize: "14px"
                        }}
                    />

                    {/* Checkbox and Buttons Side by Side */}
                    <Box
                        mt={2}
                        display="flex"
                        justifyContent="space-between"
                        alignItems="center"
                        flexWrap="wrap"
                    >
                        <FormControlLabel
                            control={
                                <Checkbox
                                    checked={state.isNotificationEnable}
                                    onChange={handleChange}
                                    name="isNotificationEnable"
                                    color="primary"
                                />
                            }
                            label={t("sendNotifications", { ns: "eventDetails" })}
                        />

                        <Box display="flex" gap={2}>
                            <Button onClick={handleClose} variant="outlined" color="secondary">
                                {t("buttons.cancel", { ns: "common", defaultValue: "Cancel" })}
                            </Button>
                            <Button onClick={handleSubmit} variant="contained" color="primary">
                                {t("buttons.submit", { ns: "common", defaultValue: "Submit" })}
                            </Button>
                        </Box>
                    </Box>
                </Grid>
            </Grid>
        </Dialog>
    );
}

export default withSnackbar(EventNotes);