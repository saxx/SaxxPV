#!/bin/zsh
# Uploads Dockerfile and script.py to the SSH server.
# Double-click in Finder or run from a terminal.

set -e

# --- Configuration -----------------------------------------------------------
SSH_USER=""
SSH_HOST=""
SSH_PORT="22"
REMOTE_DIR=""
# -----------------------------------------------------------------------------

cd "$(dirname "$0")"

echo "Uploading Dockerfile and script.py ..."
scp -P "$SSH_PORT" Dockerfile script.py "${SSH_USER}@${SSH_HOST}:${REMOTE_DIR}/"

echo "Done."
read -k 1 "?Press any key to close ..."
