import React, { useState } from "react";
import VideoPlayer from "./VideoPlayer";
import HLSVideoPlayer from "./HLSVideoPlayer";
import { PostDataAPI } from "../../services/APIService";
//import ReactPlayer from "react-player";

const LiveVideoStreaming = () => {
    const [rtspUrl, setRtspUrl] = useState("rtsp://admin:A1Global@192.168.1.64:80/Streaming/Channels/201");
    const [videoUrl, setVideoUrl] = useState("");
    const [isPlaying, setIsPlaying] = useState(false);
    const streamUrl = 'http://admin:hik%405683@192.168.1.27:80/stream';
    const [hlsUrl, setHlsUrl] = useState("http://appserver:8086/Documents/streams/output.m3u8");

    const cameraIds = [1, 2, 3]; // Add all camera IDs here

    const handleConvert = async () => {
        const params = { rtspUrl };
        const { success, data, message } = await PostDataAPI("stream/convert", params);

        if (success && data) {
            console.log("Stream started:", data);
            // Use the actual stream URL returned from the backend
            setVideoUrl(`http://localhost:5193/hls/output.m3u8`);
        } else {
            alert("Error converting RTSP stream to HLS");
        }
    };

    const handleStopConvert = async () => {
        setIsPlaying(false)
        const params = { rtspUrl };
        const { success, message } = await PostDataAPI("stream/stop", params);

        if (success) {
            console.log("Stream stopped:", message);
            setVideoUrl(""); // Clear the video when stopped
        } else {
            alert("Error stopping RTSP stream");
        }
    };

    const handlePlayClick = () => {
        setIsPlaying(true); // Allow video to start playing after button click
    };

    return (
        //<div className="grid grid-cols-2 gap-4 p-4">
        //    {cameraIds.map((id) => (
        //        <div key={id} className="border rounded shadow p-2">
        //            <h3 className="text-center text-lg font-semibold mb-2">Camera {id}</h3>
        //            <img
        //                src={`https://localhost:44353/api/stream/livestream/${id}`}
        //                alt={`Camera ${id}`}
        //                className="w-full h-auto"
        //            />
        //        </div>
        //    ))}
        //</div>
        <div>
            <h1>RTSP to HLS Conversion</h1>
            <input
                type="text"
                placeholder="Enter RTSP URL"
                value={rtspUrl}
                onChange={(e) => setRtspUrl(e.target.value)}
            />
            <button onClick={handleConvert}>Convert</button>
            <button onClick={handleStopConvert}>Stop</button>
            <button onClick={() => setIsPlaying(true)}>Play Video</button>

            <div>
                <HLSVideoPlayer src={hlsUrl} />
            </div>
        </div>
    );
};

export default LiveVideoStreaming;
