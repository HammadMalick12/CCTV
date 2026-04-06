import React, { useState, useEffect, useCallback } from "react";
import { DataGrid } from "@mui/x-data-grid";
import { UserManagement } from '../../common/tableGrid/data';
import {
    TextField,
    Grid,
    Button
} from "@mui/material";
import { PostDataAPI, GetDataAPI } from '../../services/APIService';
import ActionDialog from '../../common/actionDialog/ActionDialog';
import { GetUserInfo } from '../../services/GetUserInfo';
import AddNew from './addNew/AddNew';
import { withSnackbar } from '../../common/alert/withSnackbar';
import { formatPhoneNumber } from '../../common/Extensions';
import { useTranslation } from "react-i18next";

const UserManagementTable = ({ ...props }) => {
    const { t } = useTranslation(["common", "userManagement"]);
    let loginUser = JSON.parse(GetUserInfo());
    const [actiondialogState, setActionDialogState] = useState({
        showHide: false, type: "confirm", message: "",
    });
    const { showMessage } = props;
    const [addNewUser, setAddNewUser] = useState(false);

    const openNewUser = () => {
        setUserId('')
        setAddNewUser(true);
    }

    const closeNewUser = () => {
        setAddNewUser(false);
    }

    const handleSuccessClose = (message) => {
        showMessage(t("labels.success", {ns:"common"}), message, "success", 4000)
        setAddNewUser(false);
        loadUsers()
    }

    const showActionDialog = (message, type, OnOkCallback, OnCancellCallback) => {
        setActionDialogState(prevState => ({
            ...prevState,
            type: type,
            showHide: true,
            message: message,
            onClickOk: OnOkCallback,
            OnClickCancel: OnCancellCallback
        }));
    }

    const [userId, setUserId] = useState(0);
    const [users, setUsers] = useState([]);
    const [searchFilter, setSearchFilter] = useState('');
    const [isLoading, setIsLoading] = useState(false);
    const handleAction = (id, action) => {
        if (action === "Delete") {
            showActionDialog(t("messages.deleteConfirm", {ns:"common"}), "confirm", function () {
                deleteUser(id)
            });
        } else if (action === "Edit") {
            setUserId(id)
            setAddNewUser(true)
        }

    };

    const handleInputChange = (event) => {
        setSearchFilter(event.target.value);
        if (!event.target.value) {

        }
    };

    const deleteUser = async (id) => {
        setIsLoading(true);
        try {
            const params = { userId: id };
            const { success, message } = await PostDataAPI("user/deleteUser", params, true);
            setIsLoading(false);

            if (success) {
                showMessage(
                    t("labels.success", { ns: "common" }),
                    t("messages.userDeletedSuccessfully", { ns: "common", defaultValue: "User deleted successfully." }),
                    "success",
                    4000
                );
                setUsers((prevUsers) => prevUsers.filter((user) => user.id !== id));
            } else {
                showMessage(
                    t("labels.error", { ns: "common" }),
                    t(`messages.${message}`, { ns: "common", defaultValue: message }), // ✅ Dynamic translation
                    "error",
                    4000
                );
            }
        } catch (error) {
            setIsLoading(false);
            console.error("Error deleting user:", error);
            showMessage(
                t("labels.error", { ns: "common" }),
                t("messages.unexpectedError", { ns: "common", defaultValue: "Something went wrong." }),
                "error",
                4000
            );
        }
    };




    const loadUsers = async () => {
        setIsLoading(true);
        try {
            var params = { userId: loginUser.user.userId }
            const { success, data } = await PostDataAPI("user/getUsersGridRecord", params);

            setIsLoading(false);

            if (success && data) {
                const formattedUsers = data.map(item => ({
                    id: item.userId, 
                    fullName: `${item.firstName} ${item.lastName}`,
                    userStatus: item.isActive ? 'Online' : 'Offline',
                    phoneNumber: formatPhoneNumber(item.phone),
                    isDelete: String(loginUser.user.userId) !== String(item.userId), 
                    ...item,  // Spread the remaining properties as is
                }));
                setUsers(formattedUsers);
            }
        } catch (error) {
            setIsLoading(false);
            console.error("Error fetching users data:", error);
        }
        finally {
            setIsLoading(false);
        }
    };


    useEffect(() => {
        loadUsers();
    }, []);


    return (
        <>
            <div style={{ height: 400, width: "100%" }}>
                <div className='gridWhiteBox'>
                    <Grid container>
                        <Grid item lg={6} />
                        <Grid item lg={6}>
                            <div className="action_grid">
                                <div>
                                    <Button onClick={openNewUser} className='comon_blue_button'>{t("buttons.addNew", {ns:"common"})}</Button>
                                </div>

                            </div>


                        </Grid>
                    </Grid>

                    <Grid container>
                        <DataGrid
                            rows={users}
                            columns={UserManagement(handleAction,t)}
                            pageSize={5}
                            rowsPerPageOptions={[5, 10]}
                            pagination
                            checkboxSelection={false}  // Disables checkboxes
                            disableRowSelectionOnClick  // Prevents row selection on click
                            loading={isLoading}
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
            {addNewUser &&
                <AddNew
                    handleOpen={addNewUser}
                    handleClose={closeNewUser}
                    handleSuccessClose={handleSuccessClose}
                    userId={userId}
                >
                </AddNew>
            }


        </>
    );
};

export default withSnackbar(UserManagementTable);
