import React, { useState, useEffect, useCallback } from "react";
import {
    TextField, Grid, Box, Pagination, Button, InputAdornment, Paper, Typography
} from "@mui/material";
import { DataGrid } from '@mui/x-data-grid';

import SearchIcon from "@mui/icons-material/Search";
import FileDownloadIcon from "@mui/icons-material/FileDownload";
import VisibilityIcon from "@mui/icons-material/Visibility";

import { UserActivityLogGrid } from '../../common/tableGrid/data';
import { PostDataAPI } from '../../services/APIService';
import { withSnackbar } from '../../common/alert/withSnackbar';

import { useTranslation } from "react-i18next";

const AlertHistory = ({ showMessage }) => {
    const { t } = useTranslation(["common","activityHistory"]);
    const [activityLogs, setActivityLogs] = useState([]);
    const [searchFilter, setSearchFilter] = useState('');
    const [currentPage, setCurrentPage] = useState(1);
    const [pageSize] = useState(10);
    const [sortColumn, setSortColumn] = useState('');
    const [sortOrder, setSortOrder] = useState('desc');
    const [totalRows, setTotalRows] = useState(0);
    const [loading, setLoading] = useState(false);

    const handleInputChange = (event) => {
        const value = event.target.value;
        setSearchFilter(value);
        if (!value) loadActivityLogs(1);
    };

    const loadActivityLogs = useCallback(async (page = 1, searchValue = searchFilter) => {
        setLoading(true);
        try {
            const param = {
                extraParams: [searchValue],
                pageSize,
                pageNumber: page,
                sortColumn: sortColumn || '',
                sortOrder: sortOrder || ''
            };

            const response = await PostDataAPI("user/loadActivityHistory", param);
            if (response.success && response.data) {
                setTotalRows(response.data.totalCount);
                setCurrentPage(response.data.pageNumber);
                const formatted = response.data.activityLogs.map(item => ({
                    ...item,
                    id: item.activityLogId,
                    action: <VisibilityIcon />
                }));
                setActivityLogs(formatted);
            }
        } catch (error) {
            console.error("Fetch Alerts Error:", error);
        } finally {
            setLoading(false);
        }
    }, [searchFilter, sortColumn, sortOrder, pageSize]);

    const handleExport = async () => {
        setLoading(true);
        try {
            const param = {
                extraParams: [searchFilter],
                pageSize,
                pageNumber: currentPage,
                sortColumn,
                sortOrder
            };

            const response = await PostDataAPI("user/exportActivityLogs", param);

            if (response.success && response.data) {
                // Create an anchor tag and click it programmatically to download the file
                const link = document.createElement("a");
                link.href = response.data;
                link.download = ""; // Let browser use filename from headers
                document.body.appendChild(link);
                link.click();
                document.body.removeChild(link);
            } else {
                showMessage("Error", t("messages.exportError", { ns: "common" }), "error", 4000);
            }
        } catch (error) {
            showMessage("Error", t("messages.exportError", { ns: "common" }), "error", 4000);
        } finally {
            setLoading(false);
        }
    };

    const handlePageChange = (event, newPage) => {
        setCurrentPage(newPage);
        loadActivityLogs(newPage);
    };

    useEffect(() => {
        loadActivityLogs();
    }, [loadActivityLogs]);

    return (
        <>
            <Paper elevation={2} sx={{ p: 3, borderRadius: 2 }}>
                {/*<Typography variant="h6" fontWeight="bold" gutterBottom>*/}
                {/*    {t("titles.userActivityHistory", {ns:"common"})}*/}
                {/*</Typography>*/}

                <Grid container spacing={2} alignItems="center" justifyContent="space-between" sx={{ mb: 2 }}>
                    <Grid item xs={12} sm={8} md={6}>
                        <TextField
                            fullWidth
                            size="small"
                            variant="outlined"
                            placeholder={t("searchPlaceholder", { ns: "activityHistory" })}
                            value={searchFilter}
                            onChange={handleInputChange}
                            InputProps={{
                                startAdornment: (
                                    <InputAdornment position="start">
                                        <SearchIcon color="action" />
                                    </InputAdornment>
                                )
                            }}
                        />
                    </Grid>
                    <Grid item xs={12} sm={4} md="auto" display="flex" justifyContent="flex-end">
                        <Button
                            variant="contained"
                            color="primary"
                            size="small"
                            startIcon={<FileDownloadIcon />}
                            onClick={handleExport}
                        >
                            {t("buttons.export", { ns: "common" })}
                        </Button>
                    </Grid>
                </Grid>

                <DataGrid
                    rows={activityLogs}
                    columns={UserActivityLogGrid(t)}
                    autoHeight
                    disableRowSelectionOnClick
                    hideFooterPagination
                    loading={loading}
                    className="customDataGrid"
                    localeText={{
                        noRowsLabel: t("messages.noRecords", {ns:"common"})
                    }}
                />

                <Box display="flex" justifyContent="center" mt={3}>
                    <Pagination
                        count={Math.ceil(totalRows / pageSize)}
                        page={currentPage}
                        onChange={handlePageChange}
                        color="primary"
                        shape="rounded"
                        siblingCount={1}
                    />
                </Box>
            </Paper>
        </>
    );
};

export default withSnackbar(AlertHistory);
