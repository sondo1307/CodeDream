import sys
r=' '.join(sys.stdin.read().split()).lower()
print(r[:1].upper()+r[1:])
