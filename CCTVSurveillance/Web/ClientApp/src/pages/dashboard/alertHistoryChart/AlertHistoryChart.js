import React, { useState, useEffect, useCallback } from "react";
import { Bar } from "react-chartjs-2";
import {
    Chart as ChartJS,
    CategoryScale,
    LinearScale,
    BarElement,
    Title,
    Tooltip,
    Legend
} from "chart.js";
import { GetDataAPI } from "../../../services/APIService";
import { useTranslation } from "react-i18next";

// Register Chart.js components
ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

const AlertBarChart = () => {
    const [chartData, setChartData] = useState(null);
    const { t, i18n } = useTranslation(["common", "dashboard"]);


    const loadGraphRecord = useCallback(async () => {
        try {
            const response = await GetDataAPI("dashboard/getEventsGraphRecord", '');
            const { labels, datasets } = response.data;

            const localizedDays = t("daysLabels", { returnObjects: true });
            const localizedDatasets = datasets.map(ds => ({
                ...ds,
                label: t(`eventLabels.${ds.label}`)
            }));

            setChartData({
                labels: localizedDays,
                datasets: localizedDatasets
            });
        } catch (error) {
            console.error("Error fetching dashboard data:", error);
        }
    }, []);

    useEffect(() => {
        loadGraphRecord();
    }, [loadGraphRecord]);

    if (!chartData) {
        return <div>{t("loading", { ns: "common" }) || "Loading..."}</div>;
    }

    const options = {
        responsive: true,
        plugins: {
            legend: {
                position: "bottom",
                labels: {
                    usePointStyle: true,
                    pointStyle: "circle",
                    borderWidth: 1,
                    borderColor: "#000"
                }
            },
            title: { display: false },
        },
        scales: {
            x: {
                title: {
                    display: true,
                    text: t("labels.days", { ns: "common" })
                }
            },
            y: {
                title: {
                    display: true,
                    text: t("labels.alertCount", { ns: "common" })
                },
                beginAtZero: true
            },
        },
    };

    return <Bar data={chartData} options={options} />;
};

export default AlertBarChart;
