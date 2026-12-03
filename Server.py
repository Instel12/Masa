from flask import Flask, send_from_directory

app = Flask(__name__)

@app.route("/")
def index():
    return "yeah, its open"

@app.route("/<path:file>")
def serve(file):
    return send_from_directory(".", file)

app.run(port=1294)