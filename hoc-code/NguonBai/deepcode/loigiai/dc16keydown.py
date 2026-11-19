s = input()
every_frame = s.count("1")
keydown = 0
previous = "0"
for c in s:
    if c == "1" and previous == "0":
        keydown += 1
    previous = c
print("Moi frame:", every_frame)
print("KEYDOWN:", keydown)
