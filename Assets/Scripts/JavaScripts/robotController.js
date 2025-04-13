// ✅ Make robot globally available as soon as Unity is ready
window.unityInstance = unityInstance;

const commandQueue = [];
let queueInterval = null;

function enqueueCommand(commandFn) {
    commandQueue.push(commandFn);

    if (!queueInterval) {
        queueInterval = setInterval(processQueue, 300);
    }
}

function processQueue() {
    if (commandQueue.length === 0) {
        clearInterval(queueInterval);
        queueInterval = null;
        return;
    }

    const command = commandQueue.shift();
    command();
}

window.robot = {
    MoveUp: () => enqueueCommand(() => unityInstance.SendMessage("GameLogicManager", "MoveAvatarFromJS", "up")),
    MoveDown: () => enqueueCommand(() => unityInstance.SendMessage("GameLogicManager", "MoveAvatarFromJS", "down")),
    MoveLeft: () => enqueueCommand(() => unityInstance.SendMessage("GameLogicManager", "MoveAvatarFromJS", "left")),
    MoveRight: () => enqueueCommand(() => unityInstance.SendMessage("GameLogicManager", "MoveAvatarFromJS", "right")),
};


function runUserCode(inputCode) {
    try {
        eval(inputCode);
    } catch (e) {
        console.error("Code error:", e);
        alert("Error in your code: " + e.message);
    }
}