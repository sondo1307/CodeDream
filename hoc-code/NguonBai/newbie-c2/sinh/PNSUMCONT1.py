import json,random,subprocess,os
random.seed(125)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
T=["1\n","2\n","6\n","10\n","9\n","1000000\n","999999\n","999000\n","998991\n","500500\n","500501\n","5050\n","5049\n","28\n","%d\n"%R(1,10**6)]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNSUMCONT1.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNSUMCONT1.json','w'),indent=1)
print('PNSUMCONT1',[o.strip().replace(chr(10),'/') for _,o in out])
