import React, { useState } from "react";

function App() {
  const [message, setMessage] = useState("");
  const [chatResponse, setChatResponse] = useState("");
  const [uploadResponse, setUploadResponse] = useState("");

  // Send chat message to backend
  const sendChat = async () => {
    const res = await fetch("http://localhost:5000/api/chat", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ message })
    });

    if (!res.ok) {
      setChatResponse("Error sending message.");
      return;
    }

    const data = await res.json();
    setChatResponse(data.response);
  };

  // Handle file upload to backend
  const handleFileUpload = async (event) => {
    const file = event.target.files[0];
    if (!file) return;

    const formData = new FormData();
    formData.append("file", file);

    const res = await fetch("http://localhost:5000/api/upload", {
      method: "POST",
      body: formData
    });

    if (!res.ok) {
      setUploadResponse("Error uploading file.");
      return;
    }

    const data = await res.json();
    setUploadResponse(data.response);
  };

  return (
    <div style={{ padding: "2rem", fontFamily: "Arial" }}>
      <h1>AI Agent HelloWorld – UI</h1>

      {/* CHAT SECTION */}
      <section style={{ marginBottom: "2rem" }}>
        <h2>Send Chat Message</h2>

        <input
          type="text"
          placeholder="Type a message..."
          value={message}
          onChange={(e) => setMessage(e.target.value)}
          style={{ width: "300px", padding: "8px" }}
        />

        <button
          onClick={sendChat}
          style={{ marginLeft: "10px", padding: "8px 16px" }}
        >
          Send
        </button>

        <pre>{chatResponse}</pre>
      </section>

      <hr />

      {/* FILE UPLOAD SECTION */}
      <section>
        <h2>Upload HLD File (PDF / Markdown)</h2>

        <input
          type="file"
          onChange={handleFileUpload}
          style={{ marginBottom: "10px" }}
        />

        <pre>{uploadResponse}</pre>
      </section>
    </div>
  );
}

export default App;
