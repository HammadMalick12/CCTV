import React, { useState, useEffect, useCallback } from "react";
import {
    Dialog,
    Grid,
    Typography,
    Divider,
    Card,
    CardContent,
    Avatar,
    Box,
    IconButton
} from "@mui/material";
import CloseIcon from "@mui/icons-material/Close";
import detect_1 from './../../../assets/img/comon/detect_1.jpg';
import { PostDataAPI } from '../../../services/APIService';
import { eventType, convertToLocalDateTime } from '../../../common/Extensions';
import { Scrollbars } from "rc-scrollbars";
import { useTranslation } from "react-i18next";  // ✅ Added

function EventDetails({ handleOpen, handleClose, eventId }) {
    const { t } = useTranslation(["common", "eventDetails"]);  // ✅ For multilanguage
    const [eventData, setEventData] = useState(null);

    const loadEventDetails = useCallback(async () => {
        if (eventId) {
            try {
                const { success, data } = await PostDataAPI("events/getEventById", { eventId });
                if (success && data) {
                    data.dateTime = convertToLocalDateTime(data.dateTime);
                    setEventData(data);
                }
            } catch (error) {
                console.error("Error fetching event data:", error);
            }
        }
    }, [eventId]);

    useEffect(() => {
        loadEventDetails();
    }, [eventId, loadEventDetails]);

    if (!eventData) {
        return <div style={{ padding: 20 }}>{t("loading", { ns: "eventDetails" })}</div>;
    }

    const renderDetail = (label, value) => (
        <Box display="flex" justifyContent="space-between" mb={1}>
            <Typography variant="subtitle2" fontWeight={600} color="text.secondary">
                {label}:
            </Typography>
            <Typography variant="body2">{value}</Typography>
        </Box>
    );
    const getImageUrl = (path) => {
        if (!path) return detect_1;

        console.log("DEBUG: Original path:", path);

        // Normalize slashes
        path = path.replace("wwwroot/", "").replace(/\\/g, "/");

        // CASE 1: Direct wwwroot images/
        if (path.startsWith("images/")) {
            const url = `https://localhost:44353/${path}`;
            console.log("DEBUG: Using direct URL:", url);
            return url;
        }

        // CASE 2: Any Documents path (ProcessedImg, Alerts, etc.)
        if (path.includes("Documents")) {
            const url = `https://localhost:44353/api/AlertImage/getImage/${path}`;
            console.log("DEBUG: Using Documents API URL:", url);
            return url;
        }

        // CASE 3: Simple file → assume inside wwwroot/images/
        const url = `https://localhost:44353/images/${path}`;
        console.log("DEBUG: Using simple direct URL:", url);
        return url;
    };

    // Usage remains the same:
    const alertImage = getImageUrl(eventData.alertImgPath || eventData.bkgUrl);
    return (
        <Dialog
            open={handleOpen}
            onClose={handleClose}
            maxWidth="md"
            fullWidth
            PaperProps={{
                style: {
                    borderRadius: 16,
                    padding: 20,
                    backgroundColor: "#fefefe"
                }
            }}
        >
            <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
                <Typography variant="h6" fontWeight="bold">
                    {eventData.isAlert
                        ? t("alertAt", { ns: "eventDetails" })
                        : t("eventAt", { ns: "eventDetails" })}{" "}
                    {eventData.channelName || t("labels.unknownLocation", { ns: "common" })}
                </Typography>
                <IconButton onClick={handleClose}>
                    <CloseIcon />
                </IconButton>
            </Box>

            <Scrollbars autoHeight autoHeightMax={550}>
                <Grid container spacing={3}>
                    {/* Left - Image */}
                    <Grid item xs={12} md={6}>
                        <Card elevation={3}>
                            <img
                                src={alertImage}
                                alt="Detected Event"
                                style={{
                                    width: "100%",
                                    height: "auto",
                                    borderRadius: 8
                                }}
                                onError={(e) => {
                                    console.error("Image failed to load:", e.target.src);
                                    e.target.src = detect_1;
                                }}
                            />
                        </Card>
                    </Grid>

                    {/* Right - Details */}
                    <Grid item xs={12} md={6}>
                        <Card variant="outlined" sx={{ borderRadius: 2 }}>
                            <CardContent>
                                {
                                    renderDetail(t("labels.location", { ns: "common" }),
                                        eventData.channelName || t("labels.unknownLocation", { ns: "common" }))
                                }
                                {
                                    renderDetail(t("labels.dateTime", { ns: "common" }),
                                        eventData.dateTime || t("eventDetails.notAvailable"))
                                }
                                {/*{*/}
                                {/*    renderDetail(*/}
                                {/*        eventData.isAlert ? t("alertType", { ns: "eventDetails" }) :*/}
                                {/*            t("eventType", { ns: "eventDetails" }),*/}
                                {/*        eventType(eventData.eventType) || t("labels.notAvailable", { ns: "common" })*/}
                                {/*)}*/}
                                {
                                    renderDetail(
                                        eventData.isAlert ?
                                            t("alertDescription", { ns: "eventDetails" }) :
                                            t("eventDescription", { ns: "eventDetails" }),
                                        eventData.eventType || // We have added this in for the popup fix.
                                        eventData.eventDescription ||
                                        t("labels.notAvailable", { ns: "common" })
                                    )}
                            </CardContent>
                        </Card>
                    </Grid>

                    {/* Face Detection Block */}
                    {eventData?.alarmResult?.length > 0 &&
                        eventData.alarmResult[0].faces?.length > 0 && (
                            <Grid item xs={12}>
                                <Typography variant="h6" mt={3} mb={1}>
                                    {t("detectedFaces", { ns: "eventDetails" })}
                                </Typography>
                                <Divider sx={{ mb: 2 }} />

                                <Grid container spacing={2}>
                                    {eventData.alarmResult[0].faces.map((face, index) => (
                                        <Grid item xs={12} sm={6} md={4} key={index}>
                                            <Card elevation={2} sx={{ borderRadius: 2 }}>
                                                <CardContent>
                                                    <Avatar
                                                        src={getImageUrl(face.url)}
                                                        alt={`Face ${index + 1}`}
                                                        sx={{ width: "100%", height: 180, mb: 1, borderRadius: 2 }}
                                                        variant="rounded"
                                                    />
                                                    {face.gender?.value && (
                                                        <Typography variant="body2">
                                                            <strong>{t("gender", { ns: "eventDetails" })}:</strong>{" "}
                                                            {face.gender.value.charAt(0).toUpperCase() + face.gender.value.slice(1)}
                                                        </Typography>
                                                    )}
                                                    {face.age?.ageGroup && (
                                                        <Typography variant="body2">
                                                            <strong>{t("ageGroup", { ns: "eventDetails" })}:</strong>{" "}
                                                            {face.age.ageGroup.charAt(0).toUpperCase() + face.age.ageGroup.slice(1)}
                                                        </Typography>
                                                    )}
                                                    {face.faceExpression?.value && (
                                                        <Typography variant="body2">
                                                            <strong>{t("expression", { ns: "eventDetails" })}:</strong>{" "}
                                                            {face.faceExpression.value.charAt(0).toUpperCase() +
                                                                face.faceExpression.value.slice(1)}
                                                        </Typography>
                                                    )}
                                                </CardContent>
                                            </Card>
                                        </Grid>
                                    ))}
                                </Grid>
                            </Grid>
                        )}
                </Grid>
            </Scrollbars>
        </Dialog>
    );
}

export default EventDetails;
