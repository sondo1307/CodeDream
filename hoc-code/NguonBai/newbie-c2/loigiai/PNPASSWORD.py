import sys
t=sys.stdin.read().split()
u=t[0] if t else ""; p=t[1] if len(t)>1 else ""
if u!="blue": print("Username is incorrect")
elif p!="bluegreen": print("Password is incorrect")
else: print("Login successfully")
