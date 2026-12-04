#!/bin/sh
set -eu
python -m venv .venv
. .venv/bin/activate
pip install -e .
echo installed gta-6-overview
# page-b7cm-1e35fe
