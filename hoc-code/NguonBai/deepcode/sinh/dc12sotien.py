import json
vals = ["1", "0", "-1", "100000", "  25000  ", "   0", "-50000   ",
        "99999999999999999999", "-9999999999999999999", "12abc", "3.5",
        "muoi nghin", "12 000", "1000d", "x", "   abc   ", "50k", "2026"]
for v in vals:
    assert len(v) <= 20
print(json.dumps([v + "\n" for v in vals]))
