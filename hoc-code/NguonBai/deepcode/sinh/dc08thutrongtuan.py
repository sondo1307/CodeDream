import json

tests = ["Mon", "TUE", "wed", "  Thu", "fri   ", "   sAt   ", "SUN", "sun",
         "Wed ", " tHU", "Fri", "abc", "monday", "Tues", "mo", "xyz", "  hello  ", "T"]
print(json.dumps([t + "\n" for t in tests]))
