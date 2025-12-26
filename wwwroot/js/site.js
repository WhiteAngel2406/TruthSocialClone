var connection = new signalR.HubConnectionBuilder()
    .withUrl("/postHub") // Phải khớp với route đã map trong Program.cs
    .build();

// 2. BẮT ĐẦU KẾT NỐI (Bắt buộc phải có đoạn này thì mới chat được)
connection.start().then(function () {
    console.log("SignalR Connected!");
}).catch(function (err) {
    return console.error("Lỗi kết nối SignalR: " + err.toString());
});

connection.on("ReceiveNotification", function (message) {
    // 1. Hiển thị thông báo dạng Toast (Góc màn hình) - Tuỳ chọn
    // alert(message); 

    // 2. Tăng số trên cái chuông đỏ
    var badge = document.getElementById("notification-badge");
    var currentCount = parseInt(badge.innerText) || 0;

    badge.innerText = currentCount + 1;
    badge.style.display = "inline-block"; // Hiện badge lên

    // 3. Thêm dòng thông báo mới vào đầu danh sách
    var list = document.getElementById("notification-list");
    var newItem = `
        <li>
            <a class="dropdown-item d-flex align-items-center" href="#">
                <div class="ms-2">
                    <div class="small fw-bold">Thông báo mới</div>
                    <div class="small text-muted">${message}</div>
                </div>
            </a>
        </li>`;

    // Chèn vào sau cái header "Thông báo"
    list.insertAdjacentHTML('afterbegin', newItem);
});
connection.on("ReceivePrivateMessage", async function (senderId, senderName, messageContent) {
    var sId = String(senderId);
    var mId = String(myUserId);
    if (sId === mId) {
       
        return;
    }

    // Logic hiển thị như cũ...
    if (String(currentChatPartnerId) === sId) {
        // Bên TRÁI (Tin người khác)
        let timeNow = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
        appendMessageToUI(messageContent, false, timeNow);
        scrollToBottom();
    } else {
        await openChat(sId, senderName, messageContent);
    }
});
// Biến toàn cục để biết đang chat với ai
let currentChatPartnerId = null;

// ================== 1. HÀM MỞ KHUNG CHAT ==================
async function openChat(partnerId, partnerName) {
    currentChatPartnerId = partnerId;

    // 1. Hiển thị UI
    const chatBox = document.getElementById("chat-container");
    chatBox.classList.remove("d-none"); // Hiện khung chat
    document.getElementById("chat-header-name").innerText = partnerName;

    // 2. Xóa tin cũ và Hiện loading
    const contentDiv = document.getElementById("chat-box-content");
    contentDiv.innerHTML = '<div class="text-center mt-4"><div class="spinner-border text-primary" role="status"></div></div>';

    try {
        // 3. Gọi API lấy lịch sử tin nhắn (Code Controller nãy bạn tạo)
        const response = await fetch(`/api/Message/history/${partnerId}`);
        const messages = await response.json();

        contentDiv.innerHTML = ""; // Xóa loading

        // 4. Vẽ tin nhắn cũ ra màn hình
        messages.forEach(msg => {
            appendMessageToUI(msg.content, msg.isMe, msg.time);
        });

        scrollToBottom();
    } catch (err) {
        console.error("Lỗi tải tin nhắn:", err);
    }
}

function closeChat() {
    document.getElementById("chat-container").classList.add("d-none");
    currentChatPartnerId = null;
}

// ================== HÀM GỬI TIN NHẮN ==================
async function sendMessage() {
    const input = document.getElementById("chat-input");
    const message = input.value.trim();

    // Nếu không có tin nhắn hoặc chưa chọn người chat thì dừng
    if (!message || !currentChatPartnerId) return;

    try {
        // 1. Gửi lên Server
        await connection.invoke("SendPrivateMessage", currentChatPartnerId, message);

        // 2. Xóa ô nhập liệu ngay lập tức
        input.value = "";
        input.focus();

        // 3. VẼ NGAY TIN NHẮN CỦA MÌNH LÊN MÀN HÌNH (Đây là đoạn bạn đang thiếu)
        // ------------------------------------------------------------------
        let timeNow = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

        // Gọi hàm vẽ tin nhắn: content, isMe = true (tin mình), thời gian
        appendMessageToUI(message, true, timeNow);

        // Cuộn xuống dưới cùng
        scrollToBottom();
        // ------------------------------------------------------------------

    } catch (err) {
        console.error("Lỗi gửi tin:", err);
        alert("Không gửi được tin nhắn. Kiểm tra kết nối!");
    }
}

// Hỗ trợ bấm Enter để gửi
document.getElementById("chat-input").addEventListener("keypress", function (e) {
    if (e.key === "Enter") sendMessage();
});



// ================== HÀM PHỤ TRỢ (VẼ UI) ==================
function appendMessageToUI(content, isMe, time) {
    const contentDiv = document.getElementById("chat-box-content");

    // CSS cho tin nhắn của mình (phải) và người khác (trái)
    const alignClass = isMe ? "align-self-end text-end" : "align-self-start text-start";
    const bgClass = isMe ? "bg-primary text-white" : "bg-white text-dark border";

    const html = `
        <div class="d-flex flex-column mb-2 ${alignClass}" style="max-width: 75%;">
            <div class="p-2 rounded-3 ${bgClass}" style="word-wrap: break-word;">
                ${content}
            </div>
            <small class="text-muted" style="font-size: 0.7rem;">${time}</small>
        </div>
    `;

    contentDiv.insertAdjacentHTML('beforeend', html);
}

function scrollToBottom() {
    const contentDiv = document.getElementById("chat-box-content");
    contentDiv.scrollTop = contentDiv.scrollHeight;
}