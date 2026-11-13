import random,json,subprocess,string,os
random.seed(41)
D=os.path.dirname(os.path.abspath(__file__))+"/.."
def s(n): return ''.join(random.choice(string.ascii_lowercase) for _ in range(n))
lens=[(2,2),(2,4),(4,2),(6,6),(10,4),(4,10),(2,100000),(100000,2),(100000,100000),(1000,998),(50,50),(8,20),(30000,70000),(99998,12),(256,2)]
out=[]
for a,b in lens:
    inp=s(a)+" "+s(b)+"\n"
    r=subprocess.run(["python3",D+"/loigiai/PNSTR6.py"],input=inp,capture_output=True,text=True).stdout
    out.append([inp,r])
json.dump(out,open(D+"/test-sinh/PNSTR6.json","w"))
print(len(out))
