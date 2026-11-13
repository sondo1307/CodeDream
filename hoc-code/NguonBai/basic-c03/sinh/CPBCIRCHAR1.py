import sys,random
t=int(sys.argv[1]);random.seed(5400+t)
if t==0: s="A"
elif t==1: s="AAAA"
elif t==2: s="ABAB"
elif t==3: s="ZYXWV"
elif t==4: s="BA"
elif t<12: s="".join(random.choice("ABCDEFGHIJKLMNOPQRSTUVWXYZ"[:random.choice([2,3,26])]) for _ in range(random.randint(1,40)))
elif t==12: s="AB"*500
else: s="".join(random.choice("ABCDEFGHIJKLMNOPQRSTUVWXYZ") for _ in range(1000))
print(len(s));print(s)
