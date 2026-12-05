window.startScreenShare = async (width, height, fps, audio) => {
    const stream = await navigator.mediaDevices.getDisplayMedia({
        video: {
            width: {
                ideal: width,
            },
            height: {
                ideal: height,
            },
            frameRate: {
                ideal: fps,
                max: 240,
            },
        },
        audio: audio,
    });

    return stream;
};
