import React, { useState, useEffect } from "react";
import { Doughnut } from "react-chartjs-2";
import { Chart as ChartJS, ArcElement, Tooltip, Legend } from "chart.js";
import { PostDataAPI } from "../../../services/APIService";
import { Grid } from "@mui/material";
import { useTranslation } from "react-i18next";

ChartJS.register(ArcElement, Tooltip, Legend);

const EventSummaryChart = () => {
    const { t } = useTranslation("dashboard", "common");
    const [chartData, setChartData] = useState(null);
    const [days, setDays] = useState(7);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");

    const loadGraphRecord = async () => {
        setLoading(true);
        setError("");

        try {
            const eventsResult = await PostDataAPI(
                "dashboard/getEventSummaryRecord",
                days
            );

            const responseData = eventsResult.data;

            const labels = responseData.labels.map((label) =>
                t(`eventLabels.${label}`, { ns: 'common', defaultValue: label })
            );


            const datasetData = responseData.datasets[0].data;
            const backgroundColor = responseData.datasets[0].backgroundColor;

            setChartData({
                labels,
                datasets: [
                    {
                        data: datasetData,
                        backgroundColor,
                        borderWidth: 0,
                    },
                ],
            });
        } catch (error) {
            setError(t("failedToFetchData"));
        } finally {
            setLoading(false);
        }
    };


    useEffect(() => {
        loadGraphRecord();
    }, [days]);

    const options = {
        responsive: true,
        cutout: "70%",
        plugins: {
            legend: {
                display: true,
                position: "bottom",
                padding: 10,
                labels: {
                    usePointStyle: true,
                    pointStyle: "circle",
                },
            },
            tooltip: {
                callbacks: {
                    label: (tooltipItem) => `${tooltipItem.raw}%`,
                },
            },
        },
    };

    return (
        <>
            <Grid container>
                <Grid item lg={8}>
                    <h4 className="whitePaperHeading">{t("eventsHistory", { ns: "dashboard" })}</h4>
                </Grid>
                <Grid item lg={4}>
                    <div className="filter_dropdown">
                        <select
                            value={days}
                            onChange={(e) => setDays(parseInt(e.target.value))}
                        >
                            <option value={7}>{t("daysOption.7", { ns: "dashboard" })}</option>
                            <option value={14}>{t("daysOption.14", { ns: "dashboard" })}</option>
                            <option value={30}>{t("daysOption.30", { ns: "dashboard" })}</option>
                            <option value={60}>{t("daysOption.60", { ns: "dashboard" })}</option>
                        </select>
                    </div>
                </Grid>
            </Grid>

            <div
                style={{
                    position: "relative",
                    display: "flex",
                    justifyContent: "center",
                    alignItems: "center",
                }}
            >
                {loading ? (
                    <p>{t("loadingData", { ns: "dashboard" })}</p>
                ) : error ? (
                    <p>{error}</p>
                ) : chartData ? (
                    <Doughnut data={chartData} options={options} />
                ) : null}
            </div>
        </>
    );
};

export default EventSummaryChart;
