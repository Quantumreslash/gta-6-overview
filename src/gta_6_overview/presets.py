"""Named sample presets. Values are examples for the write-up."""

PRESETS = {
    'Money Notes': 'Preset Money Notes on the GTA 6 page.',
    'Map Checklist': 'GTA 6 entry called Map Checklist.',
    'Vehicle List': 'Preset Vehicle List on the GTA 6 page.',
}


def names():
    return list(PRESETS)


def get(name):
    return PRESETS[name]
# page-b7cm-1e35fe
