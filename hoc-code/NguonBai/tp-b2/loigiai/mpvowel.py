import sys
ch = sys.stdin.read().split()[0]
print("Vowel" if ch in "aeiou" else "Consonants")
