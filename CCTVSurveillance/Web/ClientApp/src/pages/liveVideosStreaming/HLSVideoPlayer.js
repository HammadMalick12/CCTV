import React, { useEffect, useRef } from "react";
//import Hls from "hls.js";

const HLSVideoPlayer = ({ src }) => {
    //const videoRef = useRef(null);

    //useEffect(() => {
    //    if (Hls.isSupported()) {
    //        const hls = new Hls();
    //        hls.loadSource(src);
    //        hls.attachMedia(videoRef.current);
    //    } else {
    //        videoRef.current.src = src; // Fallback for native support
    //    }
    //}, [src]);

    //return <video ref={videoRef} controls autoPlay width="100%" />;
};

export default HLSVideoPlayer;
