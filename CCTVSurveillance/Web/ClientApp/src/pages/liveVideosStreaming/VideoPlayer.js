import React, { useEffect, useRef } from "react";
//import videojs from "video.js";
//import "video.js/dist/video-js.css";

const VideoPlayer = ({ src }) => {
    const videoRef = useRef(null);
    const playerRef = useRef(null);

    //useEffect(() => {
    //    if (!playerRef.current) {
    //        // Initialize the Video.js player only once
    //        playerRef.current = videojs(videoRef.current, {
    //            controls: true,
    //            autoplay: true,
    //            responsive: true,
    //            fluid: true
    //        });
    //    }

    //    if (src) {
    //        // Ensure the player updates the video source correctly
    //        playerRef.current.src({ src, type: "application/x-mpegURL" });
    //        playerRef.current.play().catch(err => console.error("Playback error:", err));
    //    }

    //    return () => {
    //        if (playerRef.current) {
    //            try {
    //                playerRef.current.dispose(); // Dispose properly
    //            } catch (error) {
    //                console.warn("Video.js dispose error:", error);
    //            }
    //            playerRef.current = null;
    //        }
    //    };
    //}, [src]);

    //return <video ref={videoRef} className="video-js vjs-default-skin" />;
};

export default VideoPlayer;
