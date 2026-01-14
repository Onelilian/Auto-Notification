<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Chat.aspx.cs" Inherits="Chat" %>
<!DOCTYPE html>
<html>
<head>
    <title>Chat Box</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f0f0f0;
        }
        #chatContainer {
            max-width: 600px;
            margin: 50px auto;
            border: 1px solid #ccc;
            border-radius: 8px;
            background-color: #ffffff;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            display: flex;
            flex-direction: column;
            height: 80vh;
        }
        #chatWindow {
            flex: 1;
            padding: 10px;
            overflow-y: scroll;
            border-bottom: 1px solid #ddd;
        }
        .message {
            margin-bottom: 10px;
            padding: 10px;
            border-radius: 8px;
            max-width: 70%;
        }
        .sent {
            background-color: #dcf8c6;
            align-self: flex-end;
        }
        .received {
            background-color: #fff;
            border: 1px solid #ccc;
            align-self: flex-start;
        }
        #chatInput {
            display: flex;
            padding: 10px;
            background-color: #f7f7f7;
        }
        #messageInput {
            flex: 1;
            padding: 10px;
            border: 1px solid #ccc;
            border-radius: 20px;
            outline: none;
        }
        #sendButton {
            margin-left: 10px;
            padding: 10px 20px;
            border: none;
            border-radius: 50%;
            background-color: #25d366;
            color: #fff;
            cursor: pointer;
            font-size: 16px;
        }
        #sendButton:hover {
            background-color: #1ebe5d;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div id="chatContainer">
            <div id="chatWindow" runat="server">
                <!-- Chat messages dynamically added here -->
            </div>
            <div id="chatInput">
                <input type="text" id="messageInput" placeholder="Type a message..." />
                <button type="button" id="sendButton" onclick="sendMessage()">➤</button>
            </div>
        </div>
    </form>

    <script>
        function sendMessage() {
            const input = document.getElementById('messageInput').value;
            if (input.trim() !== '') {
                // Simulate message sending
                const chatWindow = document.getElementById('chatWindow');

                // Create sent message bubble
                const sentMessage = document.createElement('div');
                sentMessage.className = 'message sent';
                sentMessage.textContent = input;

                // Append to chat window
                chatWindow.appendChild(sentMessage);
                chatWindow.scrollTop = chatWindow.scrollHeight;

                // Simulate server interaction
                setTimeout(() => {
                    const receivedMessage = document.createElement('div');
                    receivedMessage.className = 'message received';
                    receivedMessage.textContent = 'Reply: ' + input;
                    chatWindow.appendChild(receivedMessage);
                    chatWindow.scrollTop = chatWindow.scrollHeight;
                }, 1000);

                document.getElementById('messageInput').value = '';
            }
        }
    </script>
</body>
</html>
