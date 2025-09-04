// retry intervals: immediate, 2s, 10s, 30s; after that the client stops trying automatically
const reconnectDelays = [0, 2000, 10000, 30000];

let connection = new signalR.HubConnectionBuilder()
    .withUrl("/chat")
    .withAutomaticReconnect(reconnectDelays)
    .build();

connection.on("ReceivePrivateMessage", function (sender, message) {
    appendMessage(sender, message, "received");
});

connection.on("ReceiveBroadcast", function (message) {
    showBroadcastToast(message);
});

connection.start().then(function () {
    document.getElementById("sendPrivateMessage")?.removeAttribute("disabled");
}).catch(function (err) {
    return console.error(err.toString());
});

function sendPrivateMessage() {
    const user = document.getElementById("userInput").value.trim();
    const receiver = document.getElementById("receiverInput").value.trim();
    const message = document.getElementById("messageInput").value.trim();

    if (!user || !receiver || !message) {
        alert("Please fill all fields.");
        return;
    }

    connection.invoke("RegisterUser", user);
    connection.invoke("SendPrivateMessage", user, receiver, message);

    appendMessage("You", message, "sent");

    document.getElementById("messageInput").value = "";
    document.getElementById("messageInput").focus();
}

function sendBroadcast() {
    const message = document.getElementById("broadcastInput").value.trim();
    if (!message) {
        alert("Please enter a broadcast message.");
        return;
    }
    connection.invoke("BroadcastMessage", message);
    document.getElementById("broadcastInput").value = "";
}

function showBroadcastToast(message) {
    const toastBody = document.getElementById("broadcastToastBody");
    toastBody.textContent = message;
    const toastEl = document.getElementById("broadcastToast");
    const toast = new bootstrap.Toast(toastEl, { delay: 4000 });
    toast.show();
}

function appendMessage(sender, message, type) {
    const li = document.createElement("li");
    li.className = "list-group-item border-0 p-1";

    const div = document.createElement("div");
    const span = document.createElement("span");

    if (type === "sent") {
        div.className = "d-flex justify-content-end";
        span.className = "bg-success text-white rounded-pill px-3 py-2";
        span.textContent = `${sender}: ${message}`;
    } else {
        div.className = "d-flex justify-content-start";
        span.className = "bg-light text-dark rounded-pill px-3 py-2";
        span.textContent = `${sender}: ${message}`;
    }

    div.appendChild(span);
    li.appendChild(div);
    const messagesList = document.getElementById("messagesList");
    messagesList.appendChild(li);

    // Auto-scroll to bottom
    messagesList.scrollTop = messagesList.scrollHeight;
}

// Press Enter to send message (Shift+Enter for newline)
document.getElementById("messageInput").addEventListener("keydown", function (e) {
    if (e.key === "Enter" && !e.shiftKey) {
        e.preventDefault();
        sendPrivateMessage();
    }
});