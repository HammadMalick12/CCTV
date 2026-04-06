import React, { useState, useEffect } from "react";
import { DataGrid } from "@mui/x-data-grid";
import { RolesConfigurationGrid } from '../../common/tableGrid/data';
import { toCamelCase } from '../../common/Extensions';
import { Grid, Button } from "@mui/material";
import { PostDataAPI, GetDataAPI } from '../../services/APIService';
import ActionDialog from '../../common/actionDialog/ActionDialog';
import { GetUserInfo } from '../../services/GetUserInfo';
import { withSnackbar } from '../../common/alert/withSnackbar';
import AddNew from './addNew/AddNew';
import { useTranslation } from "react-i18next";

const RolesConfiguration = ({ ...props }) => {
    const { t } = useTranslation(["common", "roles"]);

    let loginUser = JSON.parse(GetUserInfo());
    const { showMessage } = props;

    const [actiondialogState, setActionDialogState] = useState({
        showHide: false, type: "confirm", message: "",
    });

    const [openNew, setOpenNew] = useState(false);
    const [roleId, setRoleId] = useState(null);
    const [gridData, setGridData] = useState([]);
    const [searchFilter, setSearchFilter] = useState('');
    const [isLoading, setIsLoading] = useState(false);

    const openNewDialog = () => {
        setRoleId(null);
        setOpenNew(true);
    }

    const closeNewDialog = () => {
        setOpenNew(false);
    }

    const handleSuccessClose = (message) => {
        showMessage("Success", message, "success", 4000);
        setOpenNew(false);
        loadRolesGrid();
    }

    const showActionDialog = (message, type, onOk, onCancel) => {
        setActionDialogState({
            showHide: true,
            type,
            message,
            onClickOk: onOk,
            onClickCancel: onCancel
        });
    }

    const handleAction = (id, action) => {
        if (action === "Delete") {
            showActionDialog(t("messages.deleteConfirm", { ns: "common" }), "confirm", function () {
                deleteRecord(id)
            });
        } else if (action === "Edit") {
            setRoleId(id);
            setOpenNew(true);
        }
    };


    const deleteRecord = async (id) => {
        setIsLoading(true);
        try {
            const params = { roleId: id };
            const { success, message } = await PostDataAPI("role/deleteRole", params, true);
            setIsLoading(false);

            if (success) {
                showMessage(t("labels.success", { ns: "common" }), t("messages.roleDeletedSuccessfully", { ns: "common" }), "success", 4000);
                setGridData(prev => prev.filter(item => item.roleId !== id));
            } else {
                // ✅ Check if backend returned a known error key
                const translatedMessage = t(`messages.${message}`, {
                    ns: "common",
                    defaultValue: t("messages.recordDeletedFailed", { ns: "common" })
                });

                showMessage(t("labels.error", { ns: "common" }), translatedMessage, "error", 4000);
            }
        } catch (error) {
            setIsLoading(false);
            console.error("Delete error:", error);

            showMessage(
                t("labels.error", { ns: "common" }),
                t("messages.unexpectedError", { ns: "common" }),
                "error",
                4000
            );
        }
    };


    const loadRolesGrid = async () => {
        setIsLoading(true);
        try {
            const { success, data } = await GetDataAPI("role/loadAllRoles");
            setIsLoading(false);
            if (success && data) {
                console.log(data)
                const formattedUsers = data.map(item => ({
                    id: item.roleId,
                    isDelete: true,
                    ...item,
                }));
                setGridData(formattedUsers);
            }
        } catch (error) {
            setIsLoading(false);
            console.error("Load error:", error);
        }
    };

    useEffect(() => {
        loadRolesGrid();
    }, []);

    return (
        <>
            <div style={{ height: 400, width: "100%" }}>
                <div className='gridWhiteBox'>
                    <Grid container>
                        <Grid item lg={6} />
                        <Grid item lg={6}>
                            <div className="action_grid">
                                <Button onClick={openNewDialog} className='comon_blue_button'>{t("buttons.addNew", { ns: "common" })}</Button>
                            </div>
                        </Grid>
                    </Grid>

                    <Grid container>
                        <DataGrid
                            rows={gridData}
                            columns={RolesConfigurationGrid(handleAction,t)}
                            pageSize={5}
                            rowsPerPageOptions={[5, 10]}
                            pagination
                            checkboxSelection={false}
                            disableRowSelectionOnClick
                            loading={isLoading}
                            getRowHeight={() => 'auto'}
                            getRowId={(row) => row.roleId}
                            localeText={{
                                noRowsLabel: t("messages.noRecords", { ns: "common" })
                            }}
                        />
                    </Grid>
                </div>

                <ActionDialog
                    type={actiondialogState.type}
                    message={actiondialogState.message}
                    actiondialogOpenClose={actiondialogState.showHide}
                    onSubmit={actiondialogState.onClickOk}
                    dialogType={'staff'}
                    onCancel={() =>
                        setActionDialogState(prevState => ({
                            ...prevState, showHide: false
                        }))
                    }
                    onClose={() => setActionDialogState(prevState => ({
                        ...prevState, showHide: false
                    }))

                    }
                />
            </div>

            {openNew &&
                <AddNew
                    handleOpen={openNew}
                    handleClose={closeNewDialog}
                    handleSuccessClose={handleSuccessClose}
                    roleId={roleId}
                />
            }
        </>
    );
};

export default withSnackbar(RolesConfiguration);
