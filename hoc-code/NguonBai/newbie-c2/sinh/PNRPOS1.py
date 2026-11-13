import json,random,subprocess,os
random.seed(133)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**6
T=["1 1 1 1 1 1\n","%d %d %d %d %d %d\n"%(M,M,M,M,M,M),"5 5 3 5 5 2\n","5 5 2 5 5 3\n","10 10 5 12 10 3\n","12 10 3 10 10 5\n","10 10 5 13 10 3\n","10 10 5 20 10 3\n","1 1 1 1000000 1000000 1\n","100 100 50 130 140 10\n","100 100 50 100 160 5\n","1 1 1000000 1000000 1000000 1000000\n","500000 500000 400000 600000 500000 300000\n"]
for _ in range(2):T.append(" ".join(str(R(1,1000)) for _ in range(6))+"\n")
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNRPOS1.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNRPOS1.json','w'),indent=1)
print('PNRPOS1',[o.strip().replace(chr(10),'/') for _,o in out])
