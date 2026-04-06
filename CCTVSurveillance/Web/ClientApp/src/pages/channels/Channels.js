import React, { useState, useEffect } from "react";
import { DataGrid } from "@mui/x-data-grid";
import { ChannelsData } from '../../common/tableGrid/data';
import { Grid} from "@mui/material";
import { GetDataAPI } from '../../services/APIService';
import { GetUserInfo } from '../../services/GetUserInfo';
import { withSnackbar } from '../../common/alert/withSnackbar';

import { useTranslation } from "react-i18next";

const Channels = ({ ...props }) => {
    const { t } = useTranslation(["channels","common"]);
    let loginUser = JSON.parse(GetUserInfo());
    const [isLoading, setIsLoading] = useState(false)
    const [channels, setChannels] = useState([])


    const loadChannels = async () => {
        setIsLoading(true);
        try {
            const { success, data } = await GetDataAPI("dashboard/getNvrChannels");

            setIsLoading(false);

            if (success && data) {
                const nvrChannels = data.inputProxyChannel.map(item => ({
                    id: item.id,
                    ipAddress: item.sourceInputPortDescriptor?.ipAddress,
                    protocol: item.sourceInputPortDescriptor?.proxyProtocol,
                    cameraStatus: item.online === true ?'Online':'Offline',
                    ...item,  // Spread the remaining properties as is
                }));
                setChannels(nvrChannels);
            }
        } catch (error) {
            setIsLoading(false);
            console.error("Error fetching users data:", error);
        }
        finally {
            setIsLoading(false);
        }
    }


    useEffect(() => {
        loadChannels();
    }, []);


    return (
        <>
            <div style={{ height: 400, width: "100%" }}>
                <div className='gridWhiteBox'>

                    <Grid container>
                        <DataGrid
                            rows={channels}
                            columns={ChannelsData(t)}
                            pageSize={5}
                            rowsPerPageOptions={[5, 10]}
                            pagination
                            disableColumnMenu
                            checkboxSelection={false}
                            disableRowSelectionOnClick
                            loading={isLoading}
                            localeText={{
                                noRowsLabel: t("messages.noRecords", { ns: "common" })
                            }}
                        />
                    </Grid>
                </div>

            </div>
        </>
    );
};

export default withSnackbar(Channels);
