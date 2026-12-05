window.startScreenShare = async (width, heigth, fps, audio) => {
    const stream = await navigator.mediaDevices.getDisplayMedia({
        video: {
            width: {
                ideal: width,
            },
            frameRate: {
                exact: fps,
            },
        },
    });
};
