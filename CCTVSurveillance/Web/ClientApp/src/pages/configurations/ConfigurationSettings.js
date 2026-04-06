import React, { useState, useEffect } from "react";
import { GetDataAPI, PostDataAPI } from '../../services/APIService';

const ConfigurationSettings = () => {
    const [configs, setConfigs] = useState([]);
    const [loading, setLoading] = useState(true);

    const fetchConfigurations = async () => {
        try {
            const configurations = await GetDataAPI("configuration/getAllConfigurations", '');
            // Do something with configurations
            console.log("Configurations:", configurations);
        } catch (error) {
            console.error("Error fetching configurations:", error);
        }
    };

    useEffect(() => {
        //fetchConfigurations();
    }, []);

    const handleChange = (index, value) => {
        const updated = [...configs];
        updated[index].value = value;
        setConfigs(updated);
    };

    const handleSave = () => {
    };

    const grouped = configs.reduce((acc, item) => {
        acc[item.group] = acc[item.group] || [];
        acc[item.group].push(item);
        return acc;
    }, {});

    if (loading) return <div>Loading...</div>;

    return (
        <div className="p-5">
            <h2 className="text-xl font-bold mb-4">System Configuration</h2>
            {Object.entries(grouped).map(([group, items]) => (
                <div key={group} className="mb-6">
                    <h3 className="text-lg font-semibold mb-2">{group}</h3>
                    {items.map((item, index) => (
                        <div key={item.key} className="mb-3">
                            <label className="block font-medium">{item.key}</label>
                            <input
                                type="text"
                                value={item.value}
                                className="w-full p-2 border rounded"
                                onChange={(e) => handleChange(index, e.target.value)}
                            />
                        </div>
                    ))}
                </div>
            ))}
            <button className="bg-blue-600 text-white px-4 py-2 rounded" onClick={handleSave}>
                Save Configuration
            </button>
        </div>
    );
};

export default ConfigurationSettings;
