import React, { createContext, useEffect, useState } from "react";
import { PostDataAPI, GetDataAPI } from '../services/APIService';

export const BrandingContext = createContext();

export const BrandingProvider = ({ children }) => {
    const [branding, setBranding] = useState(null);
    const [loading, setLoading] = useState(false);

    const fetchBranding = async () => {
        setLoading(true)
        try {
            const { success, message, data } = await GetDataAPI("configurations/getActiveBrandingConfig");
            if (success && data) {
                setBranding(data);
            }
        } catch (err) {
            console.error("Branding fetch failed", err);
            setLoading(false)
        } finally {
            setLoading(false)
        }
        
    };

    useEffect(() => {
        fetchBranding();
    }, []);

    return (
        <BrandingContext.Provider value={{ branding, loading, refetchBranding: fetchBranding }}>
            {children}
        </BrandingContext.Provider>
    );
};
