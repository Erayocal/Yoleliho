from fastapi import FastAPI, File, UploadFile
from faster_whisper import WhisperModel

app = FastAPI()

model = WhisperModel("tiny", device="cpu", compute_type="int8")

@app.post("/transcribe")
async def transcribe(file: UploadFile = File(...)):
    file_path = "temp_audio.mp3"

    # Dosyayı kaydet
    with open(file_path, "wb") as f:
        f.write(await file.read())

    # Ses → Yazı
    segments, info = model.transcribe(file_path, language="en")
    text = " ".join([segment.text for segment in segments]).lower()

    return {"text": text}
