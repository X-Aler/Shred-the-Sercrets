
function RewardedAdvShow(id) {
    let opened = false;
    let ended = false;

    function finish(failed) {
        if (ended) return;
        ended = true;
        if (failed) YG2Instance('ErrorRewardedAdv');
        if (opened || !failed) {
            YG2Instance('CloseRewardedAdv');
            FocusGame();
        }
    }

    try {
        ysdk.adv.showRewardedVideo(
            {
                callbacks:
                {
                    onOpen: () => {
                        if (ended || opened) return;
                        opened = true;
                        LogStyledMessage('Opened Rewarded Adv');
                        YG2Instance('OpenRewardedAdv');
                    },
                    onClose: (wasShown) => finish(wasShown === false),
                    onRewarded: () => {
                        if (!ended) YG2Instance('RewardAdv', id);
                    },
                    onError: (err) => {
                        console.error('Error Rewarded Adv', err);
                        finish(true);
                    }
                }
            });
    } catch (err) {
        console.error('CRASH Rewarded Adv Show: ', err);
        finish(true);
    }
}
