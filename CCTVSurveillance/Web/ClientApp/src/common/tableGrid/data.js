import { Box, IconButton, Tooltip, Typography, Chip } from "@mui/material";
import { convertToLocalDateTime, toCamelCase, getFormatedDate, getFormatTime, eventType } from '../Extensions'; // ADD 'eventType' HERE
import VisibilityIcon from '@mui/icons-material/Visibility';
import EditIcon from "@mui/icons-material/Edit";
import DeleteIcon from "@mui/icons-material/Delete";


export const LatestEventsDashboard = (openEventDetails, t) => {

    const fixPath = (p) => {
        if (!p) return "";
        let clean = p.replace(/\\/g, "/");
        clean = clean.replace("wwwroot/", "");
        return clean.startsWith("/") ? clean.substring(1) : clean;
    };
    return [
        {
            field: "action",
            headerName: t("labels.actions", { ns: "common" }),
            flex: 0.5,
            minWidth: 40,  // Narrow column for the action icon
            align: 'left',
            headerAlign: 'left',
            sortable: false,  // Disable sorting
            disableColumnMenu: true,  // Hide column menu
            renderCell: (params) => (
                <div>
                    <Tooltip title={t("tooltips.viewEvent", { ns: "common" })} arrow>
                        <VisibilityIcon
                            style={{
                                cursor: 'pointer',
                                color: '#555'  // Material UI primary blue
                            }}
                            onMouseOver={(e) => e.target.style.color = "#555"} // Darker blue on hover
                            onMouseOut={(e) => e.target.style.color = "#555"} // Reset color on mouse out
                            onClick={() => { openEventDetails(params.row.eventId) }}
                        />
                    </Tooltip>
                </div>
            ),
        },
        {

            field: "bkgUrl",
            headerName: t("columns.image", { ns: "eventHistory" }),
            flex: 0.5,  // Reduced flex to allow the image to take less space
            minWidth: 100,  // Smaller width for images
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,  // Hide column menu
            renderCell: (params) => (
                <div className='grid_image'>
                    <img
                        src={
                            params.row?.bkgUrl
                                ? `https://localhost:44353/${fixPath(params.row?.bkgUrl)}`
                                : "default-image.jpg"
                        }
                        alt={params.row?.bkgUrl ? "Event Image" : t("labels.notAvailable", { ns: "common" })}
                        style={{ width: "100%", height: "100%", objectFit: "cover" }}
                    />
                </div>
            ),
        },
        {
            field: "channelName",
            headerName: t("columns.location", { ns: "eventHistory" }),
            flex: 1,
            minWidth: 170,  // Keeping this wider for the combination of Camera and ID
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,  // Hide column menu
            renderCell: (params) => (
                <Box className='cell_content' sx={{ whiteSpace: "pre-line" }}>
                    <p>{`${params.row?.channelName || t("labels.unknownLocation", { ns: "common" })}`}</p>
                    <p>{convertToLocalDateTime(params.row?.dateTime) || t("labels.noDate", { ns: "common" })}</p>
                </Box>
            ),
        },
        {
            field: "eventDescription",
            headerName: t("columns.eventDescription", { ns: "eventHistory" }),
            flex: 1.5,
            minWidth: 160,
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,
            renderCell: (params) => {
                // Try multiple fields - eventType should be first
                const description =
                    params.row?.eventType ||        // "Weapon Detection", "Crowd Detection", etc.
                    params.row?.eventDescription ||
                    params.row?.alertType ||
                    params.row?.description ||
                    t("labels.noDescription", { ns: "common" });

                return (
                    <div>
                        <p>{description}</p>
                    </div>
                );
            },
        },
    ]
};

export const LatestAlertsDashboard = (t) => {
    return [
        {
            field: 'alertType',
            headerName: t("latestAlertsGrid.alertType", { ns: "dashboard" }),
            flex: 1,
            maxWidth: 120,  // Adjusted width to accommodate alert names
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,  // Hide column menu
        },
        {
            field: 'eventDateTime',
            headerName: t("latestAlertsGrid.date", { ns: "dashboard" }),
            flex: 1,
            maxWidth: 165,
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,
            renderCell: (params) => {
                const date = getFormatedDate(params.row.eventDateTime); // your formatted date
                const time = getFormatTime(params.row.eventDateTime);     // your formatted time

                return (
                    <div style={{ display: "flex", flexDirection: "column", lineHeight: "1.2" }}>
                        <span>{date}</span>
                        <span style={{ fontSize: "0.85em", color: "#666" }}>{time}</span>
                    </div>
                );
            }
        },
        {
            field: 'channelName',
            headerName: t("latestAlertsGrid.location", { ns: "dashboard" }),
            flex: 1.5,  // Slightly wider for potentially longer camera location names
            maxWidth: 150,  // Adjusted to ensure longer camera names fit
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,  // Hide column menu
        }
    ]
};


export const AlertHistoryData = (openEventDetails, t) => {

    const fixPath = (p) => {
        if (!p) return "";
        let clean = p.replace(/\\/g, "/");
        clean = clean.replace("wwwroot/", "");
        return clean.startsWith("/") ? clean.substring(1) : clean;
    };

    return [
        {
            field: "bkgUrl",
            headerName: t("columns.eventImage", { ns: "alertHistory" }),
            flex: 0.5,
            minWidth: 80,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            renderCell: (params) => {
                const path = fixPath(params.row?.bkgUrl);
                console.log("Debug Event Image Path =", params.row?.bkgUrl);
                console.log("Final Image URL = https://localhost:44353/" + path);
                return (
                    <div
                        className="grid_image"
                        onClick={() => openEventDetails(params.row.eventId)}
                    >
                        <img
                            src={
                                params.row?.bkgUrl
                                    ? `https://localhost:44353/${path}`  // ← CHANGE HERE
                                    : "default-image.jpg"
                            }
                            alt="Event Image"
                            style={{
                                width: "100%",
                                height: "100%",
                                objectFit: "cover",
                                cursor: "pointer",
                            }}
                        />
                    </div>
                );
            },
        },

        {
            field: "alertImgPath",
            headerName: t("columns.alertImage", { ns: "alertHistory" }),
            flex: 0.5,
            minWidth: 80,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            renderCell: (params) => {
                const path = fixPath(params.row?.bkgUrl);
                console.log("Debug Event Image Path =", params.row?.bkgUrl);
                console.log("Final Image URL = https://localhost:44353/" + path);
                return (
                    <div
                        className="grid_image"
                        onClick={() => openEventDetails(params.row.eventId)}
                    >
                        <img
                            src={
                                params.row?.bkgUrl
                                    ? `https://localhost:44353/${path}`  // ← CHANGE HERE
                                    : "default-image.jpg"
                            }
                            alt="Alert Image"
                            style={{
                                width: "100%",
                                height: "100%",
                                objectFit: "cover",
                                cursor: "pointer",
                            }}
                        />
                    </div>
                );
            },
        },
        {
            field: "dateTime",
            headerName: t("columns.eventDate", { ns: "alertHistory" }),
            flex: 1,
            minWidth: 160,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
        },

        {
            field: "channelName",
            headerName: t("columns.location", { ns: "alertHistory" }),
            flex: 1,
            minWidth: 170,
            headerAlign: "left",
            align: "left",
            disableColumnMenu: true,
            renderCell: (params) => (
                <Box className="cell_content" sx={{ whiteSpace: "pre-line" }}>
                    {params.row?.channelName || t("columns.unknownCamera")}
                    <p>{params.row?.dateTime || t("columns.noDate")}</p>
                </Box>
            ),
        },

        {
            field: "eventDescription",
            headerName: t("columns.eventDescription", { ns: "eventHistory" }),
            flex: 1.5,
            minWidth: 160,
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,
            renderCell: (params) => {
                // Get event type using the mapping function
                const mappedEventType = eventType(params.row?.eventType);

                // Priority: 1. Mapped eventType, 2. Raw eventType, 3. eventDescription, 4. description, 5. alertType
                const displayText = mappedEventType ||
                    params.row?.eventType ||
                    params.row?.eventDescription ||
                    params.row?.description ||
                    params.row?.alertType ||
                    t("labels.noDescription", { ns: "common" });

                return (
                    <div>
                        <p>{displayText}</p>
                    </div>
                );
            },
        },

        {
            field: "eventNotes",
            headerName: t("columns.eventNotes", { ns: "alertHistory" }),
            flex: 2,
            minWidth: 150,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            renderCell: (params) => {
                const text = params.value
                    ? params.value.trim()
                    : t("labels.notAvailable", {
                        ns: "common",
                        defaultValue: "N/A",
                    });

                const trimmedText =
                    text.length > 100 ? text.substring(0, 100) + "..." : text;

                return (
                    <div
                        style={{
                            whiteSpace: "normal",
                            wordWrap: "break-word",
                            wordBreak: "break-word",
                            padding: "8px 0",
                            display: "block",
                        }}
                        title={text}
                    >
                        {trimmedText}
                    </div>
                );
            },
        },

        {
            field: "action",
            headerName: t("labels.actions", { ns: "common" }),
            flex: 0.5,
            minWidth: 80,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            sortable: false,
            renderCell: (params) => (
                <Tooltip title={t("tooltips.viewAlert", { ns: "common" })} arrow>
                    <VisibilityIcon
                        style={{ cursor: "pointer", color: "#555" }}
                        onClick={() => openEventDetails(params.row.eventId)}
                    />
                </Tooltip>
            ),
        },
    ];
};

export const EventSummaryData = (openEventDetails, t) => {
    const fixPath = (p) => {
        if (!p) return "";
        let clean = p.replace(/\\/g, "/");
        clean = clean.replace("wwwroot/", "");
        return clean.startsWith("/") ? clean.substring(1) : clean;
    };
    return [
        {
            field: "bkgUrl",
            headerName: t("columns.image", { ns: "eventHistory" }),
            flex: 0.5,
            minWidth: 80,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            renderCell: (params) => (
                <div className="grid_image">
                    <img
                        src={
                            params.row?.bkgUrl
                                ? `https://localhost:44353/${fixPath(params.row?.bkgUrl)}`
                                : "default-image.jpg"
                        }
                        alt={params.row?.bkgUrl ? "Event Image" : "N/A"}
                        style={{
                            width: "100%",
                            height: "100%",
                            cursor: "pointer",
                            objectFit: "cover",
                        }}
                    />
                </div>
            ),
        },
        {
            field: "alertImgPath",
            headerName: t("columns.alertImage", { ns: "eventHistory" }),
            flex: 0.5,
            minWidth: 80,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            renderCell: (params) => (
                <div className="grid_image">
                    <img
                        src={
                            params.row?.bkgUrl
                                ? `https://localhost:44353/${fixPath(params.row?.bkgUrl)}`
                                : "default-image.jpg"
                        }
                        alt={params.row?.alertImgPath ? "Alert Image" : "N/A"}
                        style={{
                            width: "100%",
                            height: "100%",
                            cursor: "pointer",
                            objectFit: "cover",
                        }}
                    />
                </div>
            ),
        },
        {
            field: "dateTime",
            headerName: t("columns.eventDate", { ns: "eventHistory" }),
            flex: 1,
            minWidth: 150,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            sortable: true,
        },
        {
            field: "channelName",
            headerName: t("columns.location", { ns: "eventHistory" }),
            flex: 1,
            minWidth: 170,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            renderCell: (params) => (
                <Box className="cell_content" sx={{ whiteSpace: "pre-line" }}>
                    <p>{params.row?.channelName || t("columns.unknownCamera")}</p>
                    <p>{params.row?.dateTime || t("columns.noDate")}</p>
                </Box>
            ),
        },
        //{
        //    field: "eventType",
        //    headerName: t("columns.eventType", { ns: "eventHistory" }),
        //    flex: 0.8,
        //    minWidth: 120,
        //    align: "left",
        //    headerAlign: "left",
        //    disableColumnMenu: true,
        //    renderCell: (params) => <div className="pill_design">{params.value}</div>,
        //},
        {
            field: "eventDescription",
            headerName: t("columns.eventDescription", { ns: "eventHistory" }),
            flex: 2,
            minWidth: 250,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            renderCell: (params) => (
                <div
                    style={{
                        whiteSpace: "normal",
                        wordWrap: "break-word",
                        wordBreak: "break-word",
                        padding: "8px 0",
                        display: "block",
                    }}
                >
                    {params.value}
                </div>
            ),
        },
        {
            field: "action",
            headerName: t("labels.actions", { ns: "common" }),
            flex: 0.5,
            minWidth: 80,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            sortable: false,
            renderCell: (params) => (
                <Tooltip title={t("tooltips.viewEvent", { ns: "common" })} arrow>
                    <VisibilityIcon
                        style={{ cursor: "pointer", color: "#555" }}
                        onClick={() => openEventDetails(params.row.eventId)}
                    />
                </Tooltip>
            ),
        },
    ];
};



export const ActiveSurvillanceStaff = (t) => {
    return [
        {
            field: 'userName',
            headerName: t("userSessionGrid.name", { ns: "dashboard" }),
            flex: .8,
            minWidth: 120,  // Increased to accommodate longer names
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,  // Hide column menu
        },
        {
            field: 'userRole',
            headerName: t("userSessionGrid.role", { ns: "dashboard" }),
            flex: .5,
            minWidth: 80,  // Roles tend to be short text, so this width is enough
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,  // Hide column menu
        },
        {
            field: "emailAddress",
            headerName: t("userSessionGrid.emailAddress", { ns: "dashboard" }),
            flex: 1,
            minWidth: 180,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,  // Hide column menu
            renderCell: (params) => {
                const text = params.value || ""; // Handle undefined/null values
                const trimmedText = text.length > 25 ? text.substring(0, 25) + "..." : text;

                return (
                    <div
                        style={{
                            whiteSpace: "nowrap",
                            overflow: "hidden",
                            textOverflow: "ellipsis",
                        }}
                        title={text} // Show full text on hover
                    >
                        {trimmedText}
                    </div>
                );
            },
        }
    ]
};


export const LoginLogoutHistoryData = (t) => {
    return [
        {
            field: 'userName',
            headerName: t("loginHistoryGrid.name", { ns: "dashboard" }),
            flex: 1,
            minWidth: 130,  // Adjusted to allow for longer names
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,  // Hide column menu
        },
        {
            field: 'loginDateTime',
            headerName: t("loginHistoryGrid.loginTime", { ns: "dashboard" }),
            flex: 1,
            maxWidth: 180,
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,
            renderCell: (params) => {
                const date = getFormatedDate(params.row.loginDateTime); // your formatted date
                const time = getFormatTime(params.row.loginDateTime);     // your formatted time

                return (
                    <div style={{ display: "flex", flexDirection: "column", lineHeight: "1.2" }}>
                        <span>{date || '-'}</span>
                        <span style={{ fontSize: "0.85em", color: "#666" }}>{time}</span>
                    </div>
                );
            }
        },
        {
            field: 'logoutDateTime',
            headerName: t("loginHistoryGrid.lotoutTime", { ns: "dashboard" }),
            flex: 1,
            maxWidth: 180,
            align: 'left',
            headerAlign: 'left',
            disableColumnMenu: true,
            renderCell: (params) => {
                const date = getFormatedDate(params.row.logoutDateTime); // your formatted date
                const time = getFormatTime(params.row.logoutDateTime);     // your formatted time

                return (
                    <div style={{ display: "flex", flexDirection: "column", lineHeight: "1.2" }}>
                        <span>{date || '-'}</span>
                        <span style={{ fontSize: "0.85em", color: "#666" }}>{time}</span>
                    </div>
                );
            }
        }
    ]
};




export const UserManagement = (handleAction, t) => {
    return [
        {
            field: "fullName",
            headerName: t("columns.fullName", { ns: "userManagement" }),
            minWidth: 120,
            flex: 2,
            sortable: true,
            disableColumnMenu: true
        },
        {
            field: "emailAddress",
            headerName: t("columns.emailAddress", { ns: "userManagement" }),
            minWidth: 120,
            flex: 2,
            disableColumnMenu: true
        },
        {
            field: "phoneNumber",
            headerName: t("columns.phoneNumber", { ns: "userManagement" }),
            minWidth: 140,
            flex: 1,
            disableColumnMenu: true,
            renderCell: (params) => (
                <div style={{ direction: 'ltr', textAlign: 'left', width: '100%' }}>
                    {params.value}
                </div>
            ),
        },
        {
            field: "cnic",
            headerName: t("columns.cnic", { ns: "userManagement" }),
            minWidth: 140, flex: 1,
            disableColumnMenu: true
        },
        {
            field: "serviceNumber",
            headerName: t("columns.serviceNumber", { ns: "userManagement" }),
            minWidth: 100,
            flex: 1,
            disableColumnMenu: true
        },
        {
            field: "roleName",
            headerName: t("columns.roleName", { ns: "userManagement" }),
            minWidth: 100,
            flex: 1,
            disableColumnMenu: true
        },
        //{
        //    field: "userStatus",
        //    headerName: t("labels.status", { ns: "common" }),
        //    minWidth: 100,
        //    flex: 0.8,
        //    disableColumnMenu: true,  // Hide column menu
        //    renderCell: (params) => (
        //        <span style={{
        //            color: params.value === 'Online' ? "green" : "red",
        //            fontWeight: "bold"
        //        }}>
        //            {params.value}
        //        </span>
        //    )
        //},
        {
            field: "userStatus",
            headerName: t("labels.status", { ns: "common" }),
            flex: 0.5,
            minWidth: 100,
            align: "center",
            headerAlign: "center",
            disableColumnMenu: true,
            renderCell: (params) => {
                const isOnline = params.value === "Online";
                return (
                    <Chip
                        label={
                            isOnline
                                ? t("labels.online", { ns: "common" })
                                : t("labels.offline", { ns: "common" })
                        }
                        color={isOnline ? "success" : "error"}
                        size="small"
                        sx={{ fontWeight: "bold" }}
                    />
                );
            },
        },
        {
            field: "actions",
            headerName: t("labels.actions", { ns: "common" }),
            minWidth: 100,
            flex: 0.6,
            disableColumnMenu: true,
            sortable: false,
            renderCell: (params) => (
                <>
                    <Tooltip title={t("tooltips.edit", { ns: "common" })} arrow>
                        <IconButton
                            onClick={() => handleAction(params.id, "Edit")}
                            sx={{
                                color: "#1976d2", // Primary color
                                "&:hover": {
                                    backgroundColor: "#e3f2fd", // Light blue on hover
                                },
                            }}
                        >
                            <EditIcon />
                        </IconButton>
                    </Tooltip>

                    {params.row.isDelete && (
                        <Tooltip title={t("tooltips.delete", { ns: "common" })} arrow>
                            <IconButton
                                onClick={() => handleAction(params.id, "Delete")}
                                sx={{
                                    color: "#d32f2f", // Red for delete
                                    "&:hover": {
                                        backgroundColor: "#fdecea", // Light red on hover
                                    },
                                }}
                            >
                                <DeleteIcon />
                            </IconButton>
                        </Tooltip>
                    )}
                </>
            ),
        },
    ];
};
export const NotificationAlertData = [
    {
        field: 'notificationType',
        headerName: 'Notification Type',
        flex: .5, // Notification types might be slightly long
        minWidth: 180,
        align: 'left',
        headerAlign: 'left',
        disableColumnMenu: true
    },
    {
        field: 'email',
        headerName: 'Email',
        flex: .8, // Emails tend to be longer
        minWidth: 200,
        align: 'left',
        headerAlign: 'left',
        disableColumnMenu: true
    },
    {
        field: 'phone',
        headerName: 'Phone',
        flex: .5, // Phone numbers are standard length
        minWidth: 150,
        align: 'left',
        headerAlign: 'left',
        disableColumnMenu: true
    },
    {
        field: "notificationStatus",
        headerName: "Status",
        flex: .5,
        minWidth: 70,
        align: "center", // Ensures cell data is centered
        headerAlign: "center", // Ensures column header is centered
        disableColumnMenu: true,
        renderCell: (params) => (
            <div style={{ width: "100%", textAlign: "center" }}>
                <span style={{
                    color: params.value === 'Sent' ? "green" : "red",
                    fontWeight: "bold"
                }}>
                    {params.value}
                </span>
            </div>
        )
    },
    {
        field: 'sentDate',
        headerName: 'Sent Date',
        flex: .5, // Dates require moderate space
        minWidth: 170,
        align: 'left', // Centering dates for better alignment
        headerAlign: 'left',
        disableColumnMenu: true
    },

    {
        field: "error",
        headerName: "Error",
        flex: 2,
        minWidth: 250,  // Widest column for event descriptions
        align: "left",
        headerAlign: "left",
        disableColumnMenu: true,
        renderCell: (params) => {
            return (
                <div
                    style={{
                        whiteSpace: "normal",
                        wordWrap: "break-word",
                        wordBreak: "break-word",
                        padding: "8px 0",
                        display: "block",  // Ensure it behaves like a block element
                    }}
                >
                    {params.value}
                </div>
            );
        },
    },
];


export const ChannelsData = (openCameraView, t) => {

    return [
        {
            field: "name",
            headerName: t("columns.location", { ns: "channels" }),
            flex: 2,
            minWidth: 200,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true
        },
        {
            field: "ipAddress",
            headerName: t("columns.ipAddress", { ns: "channels" }),
            flex: 1.5,
            minWidth: 180,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            renderCell: (params) => (
                <span
                    style={{
                        color: "#1976d2",
                        cursor: "pointer",
                        textDecoration: "underline"
                    }}
                    onClick={() => openCameraView(params.value)}
                >
                    {params.value}
                </span>
            )
        },
        {
            field: "protocol",
            headerName: t("columns.protocol", { ns: "channels" }),
            flex: 1,
            minWidth: 140,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true
        },
        {
            field: "cameraStatus",
            headerName: t("labels.status", { ns: "common" }),
            flex: 0.5,
            minWidth: 70,
            align: "center",
            headerAlign: "center",
            disableColumnMenu: true,
            renderCell: (params) => (
                <div style={{ width: "100%", textAlign: "center" }}>
                    <span
                        style={{
                            color: params.value === "Online" ? "green" : "red",
                            fontWeight: "bold"
                        }}
                    >
                        {params.value === "Online"
                            ? t("status.online")
                            : t("status.offline")}
                    </span>
                </div>
            )
        },
        {
            field: "action",
            headerName: t("labels.actions", { ns: "common" }),
            flex: 0.5,
            minWidth: 80,
            align: "left",
            headerAlign: "left",
            disableColumnMenu: true,
            sortable: false,
            renderCell: (params) => (
                <Tooltip title={t("tooltips.openLiveView", { ns: "common" })} arrow>
                    <VisibilityIcon
                        style={{ cursor: "pointer", color: "#555" }}
                        onClick={() => openCameraView(params.row.ipAddress)}
                    />
                </Tooltip>
            ),
        },
    ];
};

export const EmailConfigurationGrid = (handleAction, t) => {
    return [
        { field: "emailFrom", headerName: t("columns.emailFrom", { ns: "emailConfiguration" }), minWidth: 150, flex: 2 },
        { field: "smtpHost", headerName: t("columns.smtpHost", { ns: "emailConfiguration" }), minWidth: 200, flex: 2 },
        { field: "smtpPort", headerName: t("columns.smtpPort", { ns: "emailConfiguration" }), minWidth: 120, flex: 1 },
        { field: "smtpUser", headerName: t("columns.smtpUser", { ns: "emailConfiguration" }), minWidth: 140, flex: 1 },
        { field: "adminEmail", headerName: t("columns.adminEmail", { ns: "emailConfiguration" }), minWidth: 150, flex: 1 },
        { field: "configEmail", headerName: t("columns.configEmail", { ns: "emailConfiguration" }), minWidth: 150, flex: 1 },

        {
            field: "sendEmailEnable",
            headerName: t("columns.sendEmailEnable", { ns: "emailConfiguration" }),
            minWidth: 160,
            flex: 1,
            renderCell: (params) => (
                <span style={{ color: params.value ? "green" : "red", fontWeight: "bold" }}>
                    {params.value ? t("labels.yesLabel", { ns: "common" }) : t("labels.noLabel", { ns: "common" })}
                </span>
            )
        },
        {
            field: "isDefault",
            headerName: t("labels.isDefault", { ns: "common" }),
            minWidth: 100,
            flex: 0.8,
            renderCell: (params) => (
                <span style={{ color: params.value ? "green" : "red", fontWeight: "bold" }}>
                    {params.value ? t("labels.yesLabel", { ns: "common" }) : t("labels.noLabel", { ns: "common" })}
                </span>
            )
        },
        {
            field: "isActive",
            headerName: t("labels.isActive", { ns: "common" }),
            minWidth: 100,
            flex: 0.8,
            renderCell: (params) => (
                <span style={{ color: params.value ? "green" : "red", fontWeight: "bold" }}>
                    {params.value ? t("labels.activeLabel", { ns: "common" }) : t("labels.inactiveLabel", { ns: "common" })}
                </span>
            )
        },
        {
            field: "actions",
            headerName: t("labels.actions", { ns: "common" }),
            minWidth: 120,
            flex: 0.6,
            sortable: false,
            renderCell: (params) => (
                <>
                    <Tooltip title={t("tooltips.edit", { ns: "common" })} arrow>
                        <IconButton onClick={() => handleAction(params.id, "Edit")} sx={{ color: "#1976d2" }}>
                            <EditIcon />
                        </IconButton>
                    </Tooltip>

                    {params.row.isDelete && (
                        <Tooltip title={t("tooltips.delete", { ns: "common" })} arrow>
                            <IconButton onClick={() => handleAction(params.id, "Delete")} sx={{ color: "#d32f2f" }}>
                                <DeleteIcon />
                            </IconButton>
                        </Tooltip>
                    )}
                </>
            )
        }
    ];
};

export const SMSConfigurationGrid = (handleAction) => {
    return [
        { field: "accountSid", headerName: "Account SID", minWidth: 150, flex: 2, sortable: true, disableColumnMenu: true },
        { field: "accountPassword", headerName: "Account Password", minWidth: 200, flex: 2, disableColumnMenu: true },
        { field: "fromNo", headerName: "From No #", minWidth: 120, flex: 1, disableColumnMenu: true },
        {
            field: "sendSmsEnable",
            headerName: "Sending SMS Enabled",
            minWidth: 160,
            flex: 1,
            disableColumnMenu: true,
            renderCell: (params) => (
                <span style={{
                    color: params.value ? "green" : "red",
                    fontWeight: "bold"
                }}>
                    {params.value ? "Yes" : "No"}
                </span>
            )
        },
        {
            field: "isDefault",
            headerName: "Default",
            minWidth: 100,
            flex: 0.8,
            disableColumnMenu: true,
            renderCell: (params) => (
                <span style={{
                    color: params.value ? "green" : "red",
                    fontWeight: "bold"
                }}>
                    {params.value ? "Yes" : "No"}
                </span>
            )
        },
        {
            field: "isActive",
            headerName: "Status",
            minWidth: 100,
            flex: 0.8,
            disableColumnMenu: true,
            renderCell: (params) => (
                <span style={{
                    color: params.value ? "green" : "red",
                    fontWeight: "bold"
                }}>
                    {params.value ? "Active" : "Inactive"}
                </span>
            )
        },
        {
            field: "actions",
            headerName: "Actions",
            minWidth: 120,
            flex: 0.6,
            disableColumnMenu: true,
            sortable: false,
            renderCell: (params) => (
                <>
                    <Tooltip title="Edit" arrow>
                        <IconButton
                            onClick={() => handleAction(params.id, "Edit")}
                            sx={{
                                color: "#1976d2", // Primary color
                                "&:hover": {
                                    backgroundColor: "#e3f2fd", // Light blue on hover
                                },
                            }}
                        >
                            <EditIcon />
                        </IconButton>
                    </Tooltip>

                    {params.row.isDelete && (
                        <Tooltip title="Delete" arrow>
                            <IconButton
                                onClick={() => handleAction(params.id, "Delete")}
                                sx={{
                                    color: "#d32f2f", // Red for delete
                                    "&:hover": {
                                        backgroundColor: "#fdecea", // Light red on hover
                                    },
                                }}
                            >
                                <DeleteIcon />
                            </IconButton>
                        </Tooltip>
                    )}
                </>
            ),
        },
    ];
};

export const SMSConfigurationGrid2 = (handleAction, t) => {
    return [
        { field: "ipAddress", headerName: t("labels.ipAddress", { ns: "smsConfiguration" }), minWidth: 150, flex: 2 },
        { field: "port", headerName: t("labels.port", { ns: "smsConfiguration" }), minWidth: 200, flex: 2 },

        {
            field: "sendSmsEnable",
            headerName: t("labels.enableSmsSending", { ns: "smsConfiguration" }),
            minWidth: 160,
            flex: 1,
            renderCell: (params) => (
                <span style={{ color: params.value ? "green" : "red", fontWeight: "bold" }}>
                    {params.value ? t("labels.yesLabel", { ns: "common" }) : t("labels.noLabel", { ns: "common" })}
                </span>
            )
        },
        {
            field: "isDefault",
            headerName: t("labels.isDefault", { ns: "common" }),
            minWidth: 100,
            flex: 0.8,
            renderCell: (params) => (
                <span style={{ color: params.value ? "green" : "red", fontWeight: "bold" }}>
                    {params.value ? t("labels.yesLabel", { ns: "common" }) : t("labels.noLabel", { ns: "common" })}
                </span>
            )
        },
        {
            field: "isActive",
            headerName: t("labels.isActive", { ns: "common" }),
            minWidth: 100,
            flex: 0.8,
            renderCell: (params) => (
                <span style={{ color: params.value ? "green" : "red", fontWeight: "bold" }}>
                    {params.value ? t("labels.activeLabel", { ns: "common" }) : t("labels.inactiveLabel", { ns: "common" })}
                </span>
            )
        },
        {
            field: "actions",
            headerName: t("labels.actions", { ns: "common" }),
            minWidth: 120,
            flex: 0.6,
            sortable: false,
            renderCell: (params) => (
                <>
                    <Tooltip title={t("tooltips.edit", { ns: "common" })} arrow>
                        <IconButton onClick={() => handleAction(params.id, "Edit")} sx={{ color: "#1976d2" }}>
                            <EditIcon />
                        </IconButton>
                    </Tooltip>

                    {params.row.isDelete && (
                        <Tooltip title={t("tooltips.delete", { ns: "common" })} arrow>
                            <IconButton onClick={() => handleAction(params.id, "Delete")} sx={{ color: "#d32f2f" }}>
                                <DeleteIcon />
                            </IconButton>
                        </Tooltip>
                    )}
                </>
            )
        }
    ];
};

export const BrandingConfigurationGrid = (handleAction, t) => {
    return [
        {
            field: "appName",
            headerName: t("columns.appName", { ns: "brandConfiguration" }),
            minWidth: 150,
            flex: 2,
            sortable: true,
            disableColumnMenu: true,
        },
        {
            field: "brandColor",
            headerName: t("columns.brandColor", { ns: "brandConfiguration" }),
            minWidth: 150,
            flex: 1,
            disableColumnMenu: true,
            renderCell: (params) => (
                <div style={{ display: "flex", alignItems: "center", gap: 8 }}>
                    <div
                        style={{
                            width: 20,
                            height: 20,
                            backgroundColor: params.value || "#ccc",
                            border: "1px solid #999",
                            borderRadius: 4,
                        }}
                    />
                    <span>{params.value}</span>
                </div>
            ),
        },
        {
            field: "logoUrl",
            headerName: t("columns.logo", { ns: "brandConfiguration" }),
            minWidth: 120,
            flex: 1,
            disableColumnMenu: true,
            renderCell: (params) =>
                params.value ? (
                    <img
                        src={"." + params.value}
                        alt={t("labels.logoAlt", { ns: "brandConfiguration" })}
                        style={{
                            width: 40,
                            height: 40,
                            objectFit: "contain",
                            border: "1px solid #ddd",
                            borderRadius: 4,
                        }}
                    />
                ) : (
                    <span style={{ color: "#999" }}>{t("labels.notAvailable", { ns: "common" })}</span>
                ),
        },
        {
            field: "isDefault",
            headerName: t("labels.isDefault", { ns: "common" }),
            minWidth: 100,
            flex: 0.8,
            disableColumnMenu: true,
            renderCell: (params) => (
                <span
                    style={{
                        color: params.value ? "green" : "red",
                        fontWeight: "bold",
                    }}
                >
                    {params.value ? t("labels.yesLabel", { ns: "common" }) : t("labels.noLabel", { ns: "common" })}
                </span>
            ),
        },
        {
            field: "isActive",
            headerName: t("labels.isActive", { ns: "common" }),
            minWidth: 100,
            flex: 0.8,
            disableColumnMenu: true,
            renderCell: (params) => (
                <span
                    style={{
                        color: params.value ? "green" : "red",
                        fontWeight: "bold",
                    }}
                >
                    {params.value ? t("labels.activeLabel", { ns: "common" }) : t("labels.inactiveLabel", { ns: "common" })}
                </span>
            ),
        },
        {
            field: "actions",
            headerName: t("labels.actions", { ns: "common" }),
            minWidth: 120,
            flex: 0.6,
            disableColumnMenu: true,
            sortable: false,
            renderCell: (params) => (
                <>
                    <Tooltip title={t("tooltips.edit", { ns: "common" })} arrow>
                        <IconButton
                            onClick={() => handleAction(params.id, "Edit")}
                            sx={{
                                color: "#1976d2",
                                "&:hover": { backgroundColor: "#e3f2fd" },
                            }}
                        >
                            <EditIcon />
                        </IconButton>
                    </Tooltip>

                    {params.row.isDelete && (
                        <Tooltip title={t("tooltips.delete", { ns: "common" })} arrow>
                            <IconButton
                                onClick={() => handleAction(params.id, "Delete")}
                                sx={{
                                    color: "#d32f2f",
                                    "&:hover": { backgroundColor: "#fdecea" },
                                }}
                            >
                                <DeleteIcon />
                            </IconButton>
                        </Tooltip>
                    )}
                </>
            ),
        },
    ];
};


export const RolesConfigurationGrid = (handleAction, t) => {

    return [
        {
            field: "roleName",
            headerName: t("roleName", { ns: "roles" }),
            minWidth: 140,
            flex: 1,
            sortable: true,
            disableColumnMenu: true,
        },
        {
            field: "roleDescription",
            headerName: t("roleDescription", { ns: "roles" }),
            minWidth: 150,
            flex: 1,
            sortable: true,
            disableColumnMenu: true,
        },
        {
            field: "roleRights",
            headerName: t("permissions", { ns: "roles" }),
            flex: 3,
            sortable: false,
            renderCell: (params) => (
                <div style={{ display: "flex", flexWrap: "wrap", gap: "6px" }}>
                    {params.row.roleRights?.map((right, index) => {
                        const isLandingPage = right.rightId === params.row.landingPage;
                        return (
                            <span
                                key={index}
                                style={{
                                    backgroundColor: isLandingPage ? "#4caf50" : "#f0f0f0",
                                    color: isLandingPage ? "#ffffff" : "#333333",
                                    padding: "5px 10px",
                                    borderRadius: "16px",
                                    fontSize: "13px",
                                    whiteSpace: "nowrap",
                                    fontWeight: isLandingPage ? "bold" : "normal",
                                    boxShadow: isLandingPage
                                        ? "0 0 5px rgba(0,0,0,0.2)"
                                        : "none",
                                    border: isLandingPage
                                        ? "1px solid #388e3c"
                                        : "1px solid #ccc",
                                }}
                            >
                                {t("titles." + toCamelCase(right.rightLabel), { ns: "common" })}
                            </span>
                        );
                    })}
                </div>
            ),
        },
        {
            field: "actions",
            headerName: t("labels.actions", { ns: "common" }),
            minWidth: 100,
            flex: 0.5,
            disableColumnMenu: true,
            sortable: false,
            renderCell: (params) => (
                <>
                    <Tooltip title={t("tooltips.edit", { ns: "common" })} arrow>
                        <IconButton
                            onClick={() => handleAction(params.id, "Edit")}
                            sx={{
                                color: "#1976d2",
                                "&:hover": { backgroundColor: "#e3f2fd" },
                            }}
                        >
                            <EditIcon />
                        </IconButton>
                    </Tooltip>

                    {params.row.isDelete && (
                        <Tooltip title={t("tooltips.delete", { ns: "common" })} arrow>
                            <IconButton
                                onClick={() => handleAction(params.id, "Delete")}
                                sx={{
                                    color: "#d32f2f",
                                    "&:hover": { backgroundColor: "#fdecea" },
                                }}
                            >
                                <DeleteIcon />
                            </IconButton>
                        </Tooltip>
                    )}
                </>
            ),
        },
    ];
};

export const UserActivityLogGrid = (t) => {
    return [
        {
            field: "entityName",
            headerName: t("columns.entityName", { ns: "activityHistory" }),
            minWidth: 150,
            flex: 2,
            sortable: true,
            disableColumnMenu: true
        },
        {
            field: "area",
            headerName: t("columns.area", { ns: "activityHistory" }),
            minWidth: 150,
            flex: 2,
            sortable: true,
            disableColumnMenu: true
        },
        {
            field: "activity",
            headerName: t("columns.activity", { ns: "activityHistory" }),
            minWidth: 150,
            flex: 2,
            sortable: true,
            disableColumnMenu: true
        },
        {
            field: "details",
            headerName: t("columns.details", { ns: "activityHistory" }),
            minWidth: 200,
            flex: 3,
            sortable: true,
            disableColumnMenu: true,
            renderCell: (params) => (
                <Tooltip title={params.value || ""} arrow>
                    <Typography noWrap sx={{ maxWidth: "100%", overflow: "hidden", textOverflow: "ellipsis" }}>
                        {params.value}
                    </Typography>
                </Tooltip>
            )
        }
    ];
};











