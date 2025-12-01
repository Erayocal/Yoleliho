import express from "express";
import multer from "multer";
import fetch from "node-fetch";
import fs from "fs";
import FormData from "form-data";

const app = express();
const upload = multer({ dest: "uploads/" });

app.post("/check-voice", upload.single("file"), async (req, res) => {
    try {
        console.log("Unity'den ses geldi...");

        const textToCheck = req.body.text || "";
        const audioPath = req.file.path;

        
        const formData = new FormData();
        formData.append("file", fs.createReadStream(audioPath));

        
        const whisperResponse = await fetch("http://localhost:5000/transcribe", {
            method: "POST",
            body: formData,
            headers: formData.getHeaders() // Artık burası hata vermeyecek
        });

        
        if (!whisperResponse.ok) {
            throw new Error(`Python Hatası: ${whisperResponse.statusText}`);
        }

        const data = await whisperResponse.json();
        const transcript = data.text ? data.text.toLowerCase() : "";
        
        console.log(`Hedef: ${textToCheck} - Algılanan: ${transcript}`);

        
        const result = transcript.includes(textToCheck.toLowerCase());

        res.json({ success: result, recognizedText: transcript });

        
        if (fs.existsSync(audioPath)) {
            fs.unlinkSync(audioPath);
        }

    } catch (err) {
        console.error("HATA OLUŞTU:", err);
        
        res.status(500).json({ success: false, error: err.message });
        
        
        if (req.file && req.file.path && fs.existsSync(req.file.path)) {
            fs.unlinkSync(req.file.path);
        }
    }
});

app.listen(3000, () => console.log("Node API çalışıyor: http://localhost:3000"));