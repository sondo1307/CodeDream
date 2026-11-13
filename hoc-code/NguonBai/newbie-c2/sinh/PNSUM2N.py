import json,random,subprocess,os
random.seed(7*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d\n"%x for x in [1,2,3,7,8,10**9,10**9-1,100,99,R(1,10**9),R(1,10**9),4,5,123456789,2*10**8]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNSUM2N.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNSUM2N.json','w'),indent=1,ensure_ascii=False)
print('PNSUM2N',len(out),[o.strip() for _,o in out])
