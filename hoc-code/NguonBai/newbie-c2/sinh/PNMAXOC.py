import json,random,subprocess,os
random.seed(126)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
T=["1 1 1 1 1\n","1000 1000 1000 1000 1000\n","1 2 3 4 5\n","5 4 3 2 1\n","7 7 3 3 9\n","3 3 7 7 9\n","9 3 3 7 7\n","1 1 1000 1000 1000\n","1000 1000 1 1 1\n","2 5 2 5 5\n","4 1 4 2 3\n","1000 1 2 3 4\n"]
for _ in range(3):T.append(" ".join(str(R(1,4)) for _ in range(5))+"\n")
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNMAXOC.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNMAXOC.json','w'),indent=1)
print('PNMAXOC',[o.strip().replace(chr(10),'/') for _,o in out])
