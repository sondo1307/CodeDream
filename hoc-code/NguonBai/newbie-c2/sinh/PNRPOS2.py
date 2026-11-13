import json,random,subprocess,os
random.seed(134)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**6
T=["1 1 1 1 1 1\n","%d %d %d %d %d %d\n"%(M,M,M,M,M,M),"1 1 10 1 1 5\n","3 3 2 1 1 10\n","1 1 10 6 6 5\n","1 1 4 2 2 4\n","2 2 4 1 1 4\n","1 1 2 10 10 3\n","10 1 2 1 10 3\n","1 1 5 3 10 2\n","1 1 1000000 2 2 999999\n","1 1 1000000 2 2 1000000\n","5 5 3 1 6 5\n","5 5 3 6 1 10\n"]
T.append("1 1 3 2 2 1\n")
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNRPOS2.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNRPOS2.json','w'),indent=1)
print('PNRPOS2',[o.strip().replace(chr(10),'/') for _,o in out])
