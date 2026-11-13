import random,json,subprocess,string,os
random.seed("PNSTR4")
D=os.path.dirname(os.path.abspath(__file__))+"/.."
AL=string.ascii_letters+string.digits+"!@#$%^&*()_-+=[]{};:,.<>/?~"
def s(n,al=AL): return ''.join(random.choice(al) for _ in range(n))
cases=[s(1),"a","z"*255,s(255),s(254),"ab","aaaaaaaaaa",s(2),s(10),s(37),s(100),s(128),s(200),"codedream",s(255,string.ascii_lowercase)]
out=[]
for c in cases:
    inp=c+"\n"
    r=subprocess.run(["python3",D+"/loigiai/PNSTR4.py"],input=inp,capture_output=True,text=True).stdout
    out.append([inp,r])
assert len(out)==15
json.dump(out,open(D+"/test-sinh/PNSTR4.json","w"))
print("PNSTR4",len(out))
