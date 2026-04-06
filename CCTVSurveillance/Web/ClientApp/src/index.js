import React from 'react';
import ReactDOM from 'react-dom/client';
import './index.css';
import App from './App';
import reportWebVitals from './reportWebVitals';
import { NotificationProvider } from './NotificationContext';
import { StyledEngineProvider } from "@mui/material/styles";
import { BrandingProvider } from "./context/BrandingContext";
import { UserProvider } from './context/UserContext'; // ✅ Import your UserProvider

import "./i18n";

const root = ReactDOM.createRoot(document.getElementById('root'));

root.render(
    <React.StrictMode>
        <StyledEngineProvider>
            <NotificationProvider>
                <BrandingProvider>
                    <UserProvider> {/* ✅ Wrap your App in UserProvider */}
                        <App />
                    </UserProvider>
                </BrandingProvider>
            </NotificationProvider>
        </StyledEngineProvider>
    </React.StrictMode>
);
