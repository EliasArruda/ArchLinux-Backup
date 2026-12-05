window.startScreenShare = async (width, heigth, fps, audio) => {
    const stream = await navigator.mediaDevices.getDisplayMedia({
        video: {
            width: {
                ideal: width,
            },
            height: {
                ideal: heigth,
            },
            frameRate: {
                ideal: fps,
                max: 240,
            },
        },
        audio: audio,
    });
};
