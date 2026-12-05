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
                exact: fps,
            },
        },
        audio: audio,
    });
};
